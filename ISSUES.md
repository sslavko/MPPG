# Interpolation and Calculation Findings

## Table of Contents

- [Scope and Verification](#scope-and-verification)
- [1. Incorrect Manual Normalization](#1-incorrect-manual-normalization)
- [2. Nearest-Grid-Line Extraction Instead of Spatial Interpolation](#2-nearest-grid-line-extraction-instead-of-spatial-interpolation)
- [3. Incorrect Diagonal Profile Handling](#3-incorrect-diagonal-profile-handling)
- [4. Broken Out-of-Grid Validation and Trimming](#4-broken-out-of-grid-validation-and-trimming)
- [5. Coordinate Replacement Does Not Resample Dose](#5-coordinate-replacement-does-not-resample-dose)
- [6. Natural Cubic Splines Can Introduce Nonphysical Dose Values](#6-natural-cubic-splines-can-introduce-nonphysical-dose-values)
- [7. Missing Numerical Guards and Input Validation](#7-missing-numerical-guards-and-input-validation)
- [8. Fixed Plot Limits Hide Large Gamma Failures](#8-fixed-plot-limits-hide-large-gamma-failures)
- [9. Gamma Display Does Not Identify Excluded Points](#9-gamma-display-does-not-identify-excluded-points)
- [10. Ambiguous Gamma-Component Labels and Incorrect Gamma Series Label](#10-ambiguous-gamma-component-labels-and-incorrect-gamma-series-label)
- [11. Independent Plot Navigation Can Break Horizontal Correspondence](#11-independent-plot-navigation-can-break-horizontal-correspondence)
- [12. Overlay Placement and PDF Readability Require Visual Verification](#12-overlay-placement-and-pdf-readability-require-visual-verification)
- [13. Removed Plot Controls and Temporary Bitmaps Are Not Disposed](#13-removed-plot-controls-and-temporary-bitmaps-are-not-disposed)
- [14. Failed ASC Loading Can Retain Old Data Under a New Filename](#14-failed-asc-loading-can-retain-old-data-under-a-new-filename)
- [15. Offset Discovery Skips the Structure-Set Fallback](#15-offset-discovery-skips-the-structure-set-fallback)
- [16. DICOM Pixel Representation and Dose Units Are Not Validated](#16-dicom-pixel-representation-and-dose-units-are-not-validated)
- [17. Incomplete ASC Measurements and Count Mismatches Are Accepted](#17-incomplete-asc-measurements-and-count-mismatches-are-accepted)
- [18. ASC Parsing Is Fragile and Locale-Dependent](#18-asc-parsing-is-fragile-and-locale-dependent)
- [19. Navigation Remains Active After a Failed Calculated-File Load](#19-navigation-remains-active-after-a-failed-calculated-file-load)
- [20. Negative Normalization Positions Cannot Be Entered](#20-negative-normalization-positions-cannot-be-entered)
- [21. ~~PDF Export Leaks Temporary Files and Lacks Failure Cleanup~~](#21-pdf-export-leaks-temporary-files-and-lacks-failure-cleanup)
- [Additional Review Verification Scope](#additional-review-verification-scope)
- [Plot Review Verification Scope](#plot-review-verification-scope)
- [Reasonable Parts of the Current Approach](#reasonable-parts-of-the-current-approach)
- [Recommended Remediation Order](#recommended-remediation-order)

## Scope and Verification

This document records findings from a source review of profile preparation,
interpolation, normalization, and gamma calculations. Small numerical examples
were checked independently to demonstrate the problems. The Windows application
and Math.NET implementation were not executed as part of this review, and no
clinical reference dataset was used.

The findings describe the implementation at the time of review. No calculation
fixes have been applied.

## 1. Incorrect Manual Normalization

**Priority: High**

Location: [MainForm.cs, manual normalization](MainForm.cs#L845).

Measured values are first normalized to their maximum. At the selected
normalization position, let:

- `m` be the normalized measured dose.
- `Cref` be the calculated dose.

The current implementation divides the calculated profile by `Cref * m`.
At the selected position, this produces `1 / m`, rather than matching `m`.

For example, with `m = 0.8` and `Cref = 2 Gy`, the calculated value becomes
`2 / (2 * 0.8) = 1.25`, instead of `0.8`.

### Recommended correction

Choose and document the intended normalization convention:

- To retain maximum-normalized measured values and match the calculated curve
  at the selected point, multiply calculated values by `m / Cref`.
- To make both profiles equal to one at the selected point, divide each profile
  by its own value at that point.

Validate that the selected position is in range and that both reference values
are finite and positive before normalization.

### Focused verification

Use proportional measured and calculated profiles with a selected normalization
point away from the maximum. After normalization, the curves should agree at
that point and remain proportional throughout.

## 2. Nearest-Grid-Line Extraction Instead of Spatial Interpolation

**Priority: High**

Location: [MainForm.cs, calculated profile extraction](MainForm.cs#L705).

For axis-aligned profiles, the two stationary coordinates are mapped to their
nearest dose-grid indices. Interpolation is then performed only along the moving
axis. A measurement between grid planes is therefore compared with a spatially
displaced calculated profile.

For example, consider a dose field on a unit-spaced grid:

```text
D(x, y, z) = 10 + x + 2y + 3z
```

At `(0, 0.4, 0.4)`, the correct dose is `12`. Selecting the nearest grid nodes
in the stationary directions evaluates `(0, 0, 0)`, giving `10`.

Nearest-grid-line extraction is exact only when the stationary coordinates
coincide with grid nodes or dose does not vary in those directions.

### Recommended correction

Evaluate the dose grid at the physical coordinates of the measurement path using
trilinear interpolation, with explicit domain checks. Use the actual dose-grid
coordinates when computing interpolation weights.

### Focused verification

Use a synthetic linear 3D dose field and sample profiles between grid planes.
Trilinear interpolation should reproduce the analytical field to numerical
precision.

## 3. Incorrect Diagonal Profile Handling

**Priority: High**

### 3.1 Incorrect dose-grid traversal

Location: [MainForm.cs, diagonal extraction](MainForm.cs#L740).

The diagonal extraction increments both grid indices by one:

```csharp
xIndex = startX + i;
zIndex = startZ + i;
```

This assumes equal index increments along both directions. The computed `endZ`
is not used to define the path. Different slopes, unequal grid spacing, or
decreasing Z coordinates can produce the wrong profile or an out-of-range index.

**Recommendation:** parameterize the physical measurement path and interpolate
the 3D dose grid at points along that path.

### 3.2 Underestimated spatial distance in gamma

Location: [MainForm.cs, gamma distance calculation](MainForm.cs#L924).

Diagonal profiles use their X coordinate as the independent position. Gamma
therefore uses only the X displacement rather than physical distance along the
diagonal.

For a 45-degree diagonal, a displacement of `1 mm` in each of two directions is
`sqrt(2) mm`, approximately `1.414 mm`. The current calculation uses `1 mm`.

**Recommendation:** parameterize both profiles by physical distance along the
same scan path and use that distance in gamma calculations.

### 3.3 Coordinate and dose samples can become mismatched

Location: [AscReader.cs, scan-order handling](AscReader.cs#L175).

The reader reverses individual coordinate arrays and the dose array separately.
For a diagonal scan with increasing X and decreasing Y, reversing Y and dose
without reversing X breaks the original coordinate-dose associations.

For example, the original samples:

```text
X:    -1,  0,  1
Y:     1,  0, -1
Dose: 10, 20, 30
```

become:

```text
X:    -1,  0,  1
Y:    -1,  0,  1
Dose: 30, 20, 10
```

The resulting path and sample associations no longer match the original scan.

**Recommendation:** reverse or reorder complete `(x, y, z, dose)` samples
together, using one consistent scan-path ordering.

### Focused verification

Test diagonals with unequal grid spacing, non-45-degree slopes, and opposing
coordinate directions. Reversing the input sample order should not change the
physical profile or gamma results.

## 4. Broken Out-of-Grid Validation and Trimming

**Priority: High**

Locations:

- [MainForm.cs, validation loop](MainForm.cs#L239).
- [MainForm.cs, CheckData](MainForm.cs#L465).

The validation loop checks `measurements.Data[0]` on every iteration instead of
checking the corresponding measurement.

The trimming implementation also has several defects:

- Upper-bound searches start at the last element and increment the index while
  it remains outside the grid, leading to an out-of-range access.
- The lower-trimming condition tests `maxz` instead of `minz`.
- Upper trimming mixes array indices with removal counts, and unaffected axes
  contribute zero to `maxIndex.Min()`.
- Replacement arrays are assigned only to local struct copies. The original
  measurement is not updated.
- Bounds checks assume ascending coordinates and use first/last positions as
  extrema, which is not sufficient for every supported scan direction.

The warning that a profile "has been truncated" is therefore unreliable.
Out-of-grid data can still reach interpolation.

### Recommended correction

Validate every profile and explicitly reject or correctly clip unsupported
points before interpolation. If clipping is supported, preserve complete sample
associations and persist the updated measurement and point count. Report which
points were excluded.

### Focused verification

Test lower and upper boundary crossings, profiles entirely outside the grid,
out-of-grid stationary coordinates, and a multi-profile file whose first profile
is valid but a later profile is not.

## 5. Coordinate Replacement Does Not Resample Dose

**Priority: High for genuinely nonuniform grids**

Location: [MainForm.cs, dose-grid spacing adjustment](MainForm.cs#L625).

Nonuniform dose-grid coordinates are replaced with uniformly spaced values,
while the corresponding dose samples remain unchanged.

For example:

```text
Original coordinates:    0, 1,   3
Replacement coordinates: 0, 1.5, 3
```

The dose originally located at `1` is silently moved to `1.5`.

This may be acceptable only as a tightly bounded correction for verified export
rounding noise. It is not a general resampling procedure.

### Recommended correction

Preserve valid original coordinates and interpolate using their actual spacing.
If a uniform grid is required, resample dose values onto that grid rather than
only replacing coordinate labels.

### Focused verification

Sample an analytical field on a nonuniform grid. Interpolation should reproduce
the field without moving its features.

## 6. Natural Cubic Splines Can Introduce Nonphysical Dose Values

**Priority: Medium; potentially high near steep gradients or low-dose regions**

Location: [MainForm.cs, calculated-dose spline](MainForm.cs#L764).

Natural cubic interpolation is mathematically valid, but it does not preserve
positivity or monotonicity.

For example, a natural cubic spline through:

```text
Position: 0, 1, 2
Dose:     0, 0, 1
```

evaluates to `-0.09375` at position `0.5`, despite all input doses being
nonnegative.

Overshoot or undershoot can affect normalization, gamma results, and eligibility
for the reported pass rate.

### Recommended correction

Use linear interpolation as a conservative baseline for grid-dose sampling.
PCHIP is another option for suitable 1D data, but its effect on results should
be validated. Do not silently clamp negative spline artifacts as a substitute
for selecting an appropriate interpolation method.

### Focused verification

Test nonnegative profiles with steep gradients, plateaus, and zero-dose regions.
Check interpolated extrema and compare gamma results with a reference method.

## 7. Missing Numerical Guards and Input Validation

**Priority: High**

Locations:

- [MainForm.cs, duplicate positions](MainForm.cs#L610).
- [MainForm.cs, resampling positions](MainForm.cs#L669).
- [MainForm.cs, normalization](MainForm.cs#L774).
- [MainForm.cs, gamma calculation](MainForm.cs#L894).
- [Options.Designer.cs, gamma criteria controls](Options.Designer.cs#L341).

The calculation path does not adequately guard against:

- Duplicate measured positions, which are logged but not resolved before spline
  construction.
- Insufficient, nonfinite, or invalidly ordered interpolation samples.
  Descending positions must be reversed together with their corresponding dose
  values before interpolation; reversing coordinate and dose arrays separately
  can break their associations.
- Too few resampling positions: the sample-count formula has no minimum of two.
  It also uses the interval count as the point count. Since both endpoints are
  included, this makes the resulting spacing slightly coarser than the requested
  samples per centimeter.
- Zero or nonfinite measured maxima and calculated normalization doses.
- Normalization positions outside the supported profile interval.
- Zero dose-difference or DTA criteria, which can be selected in the UI.
- Zero measured dose in local gamma, causing division by zero.
- No eligible points in the pass-rate calculation, producing `0 / 0`, or `NaN`.

### Recommended correction

Validate samples, interpolation domains, normalization denominators, and gamma
criteria before calculation. Resolve duplicate positions using an explicit,
documented policy or reject them with a clear error. For descending input,
reverse complete position-dose pairs together. Calculate the resampling interval
count from the target density, then add one point for the included endpoint and
enforce a minimum of two points.

Define how zero-dose points are treated in local gamma. When no points are
eligible, report that the pass rate is unavailable rather than displaying a
numerical success result.

### Focused verification

Test ascending and descending scans, verifying that reversing the input order
preserves position-dose associations. Check resampling spacing against the
requested density, including short ranges and ranges affected by the point cap.
Also test duplicate coordinates, zero-dose profiles, zero-valued criteria,
normalization outside the profile, and thresholds that exclude every point.
Invalid inputs should produce explicit errors or clearly unavailable results,
not silent extrapolation, infinities, or misleading pass rates.

## 8. Fixed Plot Limits Hide Large Gamma Failures

**Priority: Medium**

Locations:

- [MainForm.cs, gamma plot limits](MainForm.cs#L338).
- [MainForm.cs, gamma-component plot limits](MainForm.cs#L377).

Both plots use a fixed Y-axis range of `0` to `1.5`. Larger values are outside
the initial visible range, hiding the magnitude of significant failures.
For example, gamma `2.5` and a distance contribution of `2` are both clipped.

The gamma plot also lacks an explicit horizontal pass/fail reference at
`gamma = 1`.

### Recommended correction

Scale the plots to include finite observed maxima, or explicitly indicate
clipped values when a fixed range is intentional. Add a clearly labeled
`gamma = 1` reference line.

### Focused verification

Plot a profile with gamma values above `1.5`. Confirm that failures remain
identifiable and their magnitude is visible or explicitly marked as clipped,
both on screen and in the PDF.

## 9. Gamma Display Does Not Identify Excluded Points

**Priority: Medium**

Locations:

- [MainForm.cs, gamma series](MainForm.cs#L330).
- [MainForm.cs, pass-rate eligibility](MainForm.cs#L949).

All gamma values are plotted, but the reported pass rate includes only points
whose measured relative dose is strictly above the threshold and whose
calculated dose is positive.

The graph can therefore display failing gamma values alongside a `100%` pass
rate. This can be mathematically consistent, but excluded points are not visually
distinguished from evaluated points.

### Recommended correction

Use gaps, gray markers, or another clear visual distinction for excluded points.
Display the number of eligible points and explain the exclusion criteria.

### Focused verification

Use a profile with a failing low-dose point below the threshold and passing
eligible points. Confirm that the reported rate is correct and that the excluded
failure cannot be mistaken for an evaluated point.

## 10. Ambiguous Gamma-Component Labels and Incorrect Gamma Series Label

**Priority: Medium for interpretation; low for the currently hidden label**

Locations:

- [MainForm.cs, gamma series label](MainForm.cs#L331).
- [MainForm.cs, component plot](MainForm.cs#L353).
- [MainForm.cs, component calculation](MainForm.cs#L935).

The bottom plot uses the labels `distMinGam`, `doseMinGam`, and `AU`.
Its quantities are dimensionless distance and dose-difference contributions
at the same gamma-minimizing match. They are not independently minimized
distance and dose errors.

For finite, valid results:

```text
gamma^2 = distanceContribution^2 + doseContribution^2
```

The gamma curve itself is labeled `Threshold` instead of `Gamma`. Its legend
is not currently displayed, so this is a latent labeling defect rather than an
incorrect visible legend.

### Recommended correction

Use `Normalized gamma contribution` as the component Y-axis label and
`Distance contribution` and `Dose contribution` as legend entries. Explain that
both refer to the same minimizing match. Rename the gamma series to `Gamma`.

### Focused verification

Check the labels and verify the component identity for finite gamma values.
Ensure the documentation does not describe the components as independent
minima.

## 11. Independent Plot Navigation Can Break Horizontal Correspondence

**Priority: Medium**

Location: [MainForm.cs, plot creation](MainForm.cs#L268).

The relative-dose, gamma, and component graphs are independent plotting
controls. They start with matching X limits, but horizontal zoom and pan are
not synchronized.

After interacting with one graph, vertically corresponding locations can
represent different profile positions. Independently calculated plot margins
can also prevent exact data-area alignment.

### Recommended correction

Synchronize horizontal limits across the three plots, avoiding recursive
axis-change notifications. Align data-area margins so equal physical positions
line up visually.

### Focused verification

Pan and zoom each graph in turn. Confirm that all three retain matching X ranges
and that a feature at a known position remains vertically aligned.

## 12. Overlay Placement and PDF Readability Require Visual Verification

**Priority: Medium; rendering risks, not confirmed visual defects**

Locations:

- [MainForm.cs, reference-dose overlay](MainForm.cs#L311).
- [MainForm.cs, pass-rate overlay](MainForm.cs#L342).
- [MainForm.cs, PDF bitmap capture](MainForm.cs#L1054).

The reference-dose and pass-rate labels are child controls positioned at fixed
pixel coordinates. They are not anchored to the plotting data rectangle.
Resizing, font scaling, or display-DPI changes can cause overlap with plot
content or axes.

PDF export captures plotting controls into a bitmap tagged as 300 DPI. Changing
bitmap resolution metadata does not itself enlarge fonts or line widths.
Labels may therefore be too small at the intended printed size unless export
styling is scaled appropriately.

These are source-identified risks. Actual overlap, PDF readability, and
high-DPI rendering were not verified in the Windows application.

### Recommended correction

Prefer plot-native annotations positioned relative to the data area. Set
explicit export font sizes, line widths, and physical image dimensions.

### Focused verification

On Windows, inspect the smallest supported window size and multiple display
scaling settings. Export a PDF and inspect it at actual print size, checking
labels, legends, line widths, and annotation placement.

## 13. Removed Plot Controls and Temporary Bitmaps Are Not Disposed

**Priority: Medium**

Locations:

- [MainForm.cs, clearing on-screen plots](MainForm.cs#L36).
- [MainForm.cs, PDF bitmap and plot lifecycle](MainForm.cs#L1055).

`Controls.Clear()` removes plotting controls from their parent but does not
dispose them. Profile navigation repeatedly creates new plot controls, and
PDF export does the same for each measurement.

Temporary `Bitmap` instances in the PDF loop are also not explicitly disposed.
Repeated use can accumulate graphics resources and cause memory pressure or
rendering failures.

### Recommended correction

Dispose removed plot controls and temporary bitmaps when they are no longer
needed. Ensure export-only controls are disposed after export, including on
failure.

### Focused verification

Repeatedly navigate through profiles and export multi-profile reports on
Windows. Check that memory and graphics-resource usage do not grow continuously.

## 14. Failed ASC Loading Can Retain Old Data Under a New Filename

**Priority: High**

Location: [MainForm.cs, measured-file loading](MainForm.cs#L131).

The displayed filename is updated before `AscReader.Read` completes. If parsing
throws, assignment to `asc` never completes, so a previously loaded measurement
remains in memory. The method also does not disable **Run** before parsing.

If execution continues after the UI exception, the user can run analysis using
the previous measurement while the displayed filename identifies the new file.
The same incorrect filename can appear in exported results.

### Recommended correction

Invalidate the previous measurement and disable analysis before attempting a
replacement load. Handle parsing and file-access failures explicitly, leave the
input in a clearly failed state, and enable analysis only when both inputs are
valid. Keep displayed filenames consistent with the accepted data.

### Focused verification

Load valid inputs, then attempt to load a malformed or unreadable ASC file.
Confirm that the previous measurement cannot be analyzed under the new filename
and that analysis and export remain disabled until valid inputs are restored.

## 15. Offset Discovery Skips the Structure-Set Fallback

**Priority: High**

Locations:

- [DcmReader.cs, plan dose-reference branch](DcmReader.cs#L80).
- [DcmReader.cs, offset dereference](DcmReader.cs#L163).

RTSTRUCT searching occurs only in the `else` branch for an absent plan
`DoseReferenceSequence`. When that sequence exists, its processing is unfinished
and the structure-set fallback is skipped, even if a referenced RTSTRUCT contains
a usable `ORIGIN` point.

An unresolved offset is subsequently accessed through `.Value`, causing loading
to fail. The UI reports only a generic DICOM loading failure.

### Recommended correction

Attempt structure-set discovery whenever plan-based discovery does not produce
an offset, not just when the sequence is absent. Reject an unresolved offset
with a specific error before reading coordinate-dependent data.

### Focused verification

Load a dose/plan/structure-set combination where the plan has a
`DoseReferenceSequence` but the usable origin is in the structure set. Also test
missing origins and confirm that the error identifies the unresolved offset.

## 16. DICOM Pixel Representation and Dose Units Are Not Validated

**Priority: High**

Location: [DcmReader.cs, dose decoding](DcmReader.cs#L181).

The reader always interprets the pixel buffer as two-byte, little-endian,
unsigned samples without checking whether the input representation matches.
Unsupported inputs can therefore produce incorrect dose values rather than an
explicit compatibility error.

For example, the bytes for little-endian 32-bit samples `[65536, 131072]` are
decoded by the current two-byte indexing as the first two values `[0, 1]`.

The dose-unit handling divides by 100 for `CGY` but otherwise assumes values
can be reported as Gy. Relative or unsupported units are not explicitly rejected.

### Recommended correction

Validate the DICOM pixel representation, sample width, decoded buffer length,
and dose units. Correctly support the accepted representations or reject them
with a clear compatibility error. Do not label relative or unknown dose units
as Gy.

### Focused verification

Use known-value 16-bit and 32-bit dose samples and supported transfer syntaxes.
Verify correct decoding or explicit rejection. Test relative and unsupported
dose units and malformed buffer lengths.

## 17. Incomplete ASC Measurements and Count Mismatches Are Accepted

**Priority: High**

Locations:

- [AscReader.cs, measurement count](AscReader.cs#L62).
- [AscReader.cs, sample allocation](AscReader.cs#L123).
- [AscReader.cs, sample storage](AscReader.cs#L165).
- [AscReader.cs, accepting measurements](AscReader.cs#L209).
- [MainForm.cs, accessing the first measurement](MainForm.cs#L242).

The reader allocates arrays using `%PTS` but does not verify that exactly that
many samples were read:

- Too few samples leave zero-filled entries that are not real measurements.
- Too many samples cause an indexing exception.
- Missing measurements, premature end-of-file, or missing end markers can leave
  incomplete records that are still added to the result.
- Zero declared measurements can reach analysis, which accesses measurement zero.

### Recommended correction

Validate positive measurement and sample counts, required metadata, actual
sample counts, and record termination before accepting the input. Reject
incomplete data rather than treating unfilled arrays as valid samples.

### Focused verification

Test too few and too many sample rows, missing `%PTS`, missing `:EOM`, premature
end-of-file, missing declared measurements, and zero declared measurements.
Each invalid input should produce an explicit parsing error.

## 18. ASC Parsing Is Fragile and Locale-Dependent

**Priority: High for incorrect numeric interpretation**

Locations:

- [AscReader.cs, record dispatch](AscReader.cs#L100).
- [AscReader.cs, metadata parsing](AscReader.cs#L111).
- [AscReader.cs, measurement-row parsing](AscReader.cs#L149).

Record dispatch slices the first four characters without checking line length.
Blank or short lines can therefore cause an exception. Tab-separated fields
are also accessed without first validating the column count.

Numeric parsing uses the current operating-system culture. Files containing
decimal-point values can fail to parse or be interpreted differently on a system
whose decimal or thousands separators differ.

### Recommended correction

Validate record length and field counts before indexing. Define how permitted
blank lines and comments are handled. Parse numeric values using the culture
specified by the file format, and report errors with line and field context.

### Focused verification

Read the same valid file under different numeric cultures and confirm identical
values. Test blank lines, short records, missing columns, and malformed numeric
fields, checking that failures identify the offending input.

## 19. Navigation Remains Active After a Failed Calculated-File Load

**Priority: Medium**

Locations:

- [MainForm.cs, calculated-file replacement](MainForm.cs#L63).
- [MainForm.cs, page-change handler](MainForm.cs#L209).

Replacing calculated data clears `dcm` but does not reset the existing profile
navigation controls. If the replacement fails, navigation can remain enabled.

The page-change handler does not check whether both inputs are available before
preparing data. Changing pages can therefore reach `dcm.Value` when calculated
data is absent.

### Recommended correction

Disable or reset navigation whenever an input is invalidated. Guard page
rendering against missing data, including programmatic page changes, and restore
navigation only after successful analysis.

### Focused verification

Analyze a multi-profile input, then attempt to load an invalid calculated file.
Confirm that navigation cannot trigger analysis with missing calculated data.
Repeat with subsequent measured-file replacement and option changes.

## 20. Negative Normalization Positions Cannot Be Entered

**Priority: Medium**

Locations:

- [Options.Designer.cs, inline normalization control](Options.Designer.cs#L177).
- [Options.Designer.cs, crossline normalization control](Options.Designer.cs#L206).

The inline and crossline normalization controls retain `NumericUpDown`'s default
minimum of zero. Profiles can contain negative coordinates, but those positions
cannot be selected for manual normalization through the UI.

### Recommended correction

Allow signed normalization positions, preferably constrained to the applicable
loaded profile domain. Validate the selected position again before analysis.

### Focused verification

Load profiles spanning negative and positive coordinates. Confirm that valid
negative positions can be selected and that out-of-domain positions are
explicitly rejected.

## 21. PDF Export Leaks Temporary Files and Lacks Failure Cleanup

**Priority: Medium**

Location: [MainForm.cs, PDF export](MainForm.cs#L962).

The expression `Path.GetTempFileName() + ".png"` creates two distinct paths.
`GetTempFileName()` already creates an empty file, but only the appended `.png`
path is tracked for deletion. The original empty file is left behind even after
a successful export.

Export also lacks `finally` cleanup. A rendering or saving exception can leave
temporary images behind and prevent the wait cursor from being restored.
Export failures are not handled with a specific user-facing error.

This is separate from the control and bitmap disposal issue in finding 13.

### Recommended correction

Track and clean up every actual temporary file. Ensure cleanup and cursor
restoration occur on success and failure, while preserving and reporting the
original export error. Dispose export resources as described in finding 13.

### Focused verification

Check temporary files before and after repeated successful exports. Trigger a
controlled save failure, such as an unavailable output directory, and confirm
that temporary files are removed, the cursor is restored, and an error is shown.

## Additional Review Verification Scope

Findings 14 through 21 are based on source inspection. Focused independent
counterexamples confirmed the two-byte decoding of 32-bit sample bytes and the
preservation of an old measurement when replacement parsing throws before
assignment.

These checks did not execute the C# application. Windows event handling,
file-dialog workflows, actual DICOM decoding, locale behavior, and export
failure cleanup still require application-level regression tests.

## Plot Review Verification Scope

The plot review was static and included inspection of ScottPlot 5.0.25's
[axis management](https://github.com/ScottPlot/ScottPlot/blob/5.0.25/src/ScottPlot5/ScottPlot5/AxisManager.cs)
and
[autoscaling behavior](https://github.com/ScottPlot/ScottPlot/blob/5.0.25/src/ScottPlot5/ScottPlot5/Rendering/RenderActions/AutoScaleUnsetAxes.cs).
Small numerical checks confirmed the fixed-range clipping example and the
possibility of a displayed failing point coexisting with a `100%` eligible-point
pass rate.

No Windows UI, zoom/pan interaction, high-DPI display, or PDF output was visually
tested. Calculation defects described earlier propagate into the plotted data;
correct rendering alone does not validate those results.

## Reasonable Parts of the Current Approach

- Converting profile-coordinate differences from centimeters to millimeters
  before applying a DTA criterion expressed in millimeters.
- The basic gamma expression for straight axis-aligned profiles, provided the
  input samples, normalization, and positive criteria are valid.
- PCHIP for measured profiles with distinct, ordered positions.
- Maximum normalization when intentionally comparing relative profile shapes,
  rather than absolute dose.
- Assigning measured and calculated arrays to their corresponding plot series,
  with consistent blue and red colors.
- Plotting relative-dose fractions with a relative-dose axis label.
- Using axis-aligned profile labels consistent with the coordinate mapping in
  profile preparation.
- Leaving the relative-dose Y-axis unset so ScottPlot can autoscale it.

These observations do not constitute validation of the complete calculation
pipeline.

## Recommended Remediation Order

1. Correct manual normalization.
2. Prevent stale input reuse and validate DICOM decoding, units, and offset
   discovery.
3. Implement physical-coordinate dose-grid sampling and diagonal path handling.
4. Repair per-profile bounds validation and remove unreliable trimming behavior.
5. Preserve coordinate-dose associations and valid nonuniform grid coordinates.
6. Validate ASC records and counts, use the format's numeric culture, and make
   input-replacement and navigation state consistent.
7. Add numerical guards, support valid signed normalization positions, and
   validate interpolation-method choices.
8. Make clipped gamma failures and excluded points explicit, clarify labels,
   synchronize plots, and correct graphics-resource disposal.
9. Correct export temporary-file handling and failure cleanup, then verify
   Windows rendering and exported reports at supported sizes and DPI settings.
10. Compare against analytical cases and independently validated reference
   datasets before relying on reported pass rates for clinical work.

## Current Status Review

Compared the findings above with the current source code. This is a static review; the application was not run, and no clinical validation was performed.

| # | Finding | Status | Current source evidence |
|---|---|---|---|
| 1 | Incorrect manual normalization | Not fixed | `MainForm.cs` still divides calculated values by `cdRef * m` (lines 755–759). |
| 2 | Nearest-grid-line extraction | Not fixed | Axis-aligned profiles still select nearest stationary grid indices (lines 604–635). |
| 3 | Incorrect diagonal profile handling | Not fixed | Diagonal traversal increments X and Z indices together (lines 637–657). `AscReader.cs` also reverses individual coordinate arrays and dose separately (lines 199–229). |
| 4 | Out-of-grid validation and trimming | Not fixed | `OnRun` checks `measurements.Data[0]` on each iteration (line 292). Trimming still has the documented boundary, index, and local-copy issues (lines 438–547). |
| 5 | Coordinate replacement does not resample dose | Not fixed | `CheckSpacing` replaces coordinates with linearly spaced values without resampling `V` (lines 129–168). |
| 6 | Natural cubic spline can introduce nonphysical values | Not fixed | Calculated data still uses `InterpolateNatural` (lines 662–664). |
| 7 | Missing numerical guards and input validation | Not fixed | Several listed cases remain unguarded, including too-small resampling counts, invalid normalization values, zero gamma criteria, and no eligible pass-rate points (lines 569–572, 745–768, 797–856). |
| 8 | Fixed plot limits hide large gamma failures | Not fixed | Gamma and component plots still use Y limits of `0` to `1.5`; no gamma = 1 reference line is present (lines 387–390, 426–429). |
| 9 | Gamma display does not identify excluded points | Not fixed | All gamma values are plotted, while pass-rate eligibility is filtered separately (lines 382–385, 844–856). |
| 10 | Ambiguous gamma-component labels | Not fixed | The gamma series is labeled `Threshold`; component labels remain `distMinGam`, `doseMinGam`, and `AU` (lines 382–384, 413–429). |
| 11 | Independent plot navigation | Not fixed | The three plot controls are created independently, with no axis-synchronization logic in `Plot` (lines 328–432). |
| 12 | Overlay placement and PDF readability | Unverified; source risk remains | Labels use fixed pixel positions, and PDF plots are captured into fixed-size bitmaps (lines 364–373, 394–403, 869–958). Visual verification requires running the Windows application. |
| 13 | Plot controls and temporary bitmaps are not disposed | Not fixed | `ClearGraphs` and the export loop use `Controls.Clear()` without disposing controls; exported `Bitmap` instances are not disposed (lines 32–35, 955–965). |
| 14 | Failed ASC loading can retain old data | Not fixed | `asc` is assigned directly from `AscReader.Read` without first clearing the old value or catching parsing exceptions (lines 183–225). |
| 15 | Offset discovery skips the structure-set fallback | Not fixed | RTSTRUCT discovery remains in the `else` branch for a missing `DoseReferenceSequence` (`DcmReader.cs`, lines 74–145). |
| 16 | DICOM pixel representation and dose units are not validated | Not fixed | Pixel data is decoded as two-byte unsigned samples, and units other than `CGY` are not rejected (`DcmReader.cs`, lines 186–201). |
| 17 | Incomplete ASC measurements and count mismatches are accepted | Not fixed | The reader does not verify the number of rows read or require a valid end marker before adding a measurement (`AscReader.cs`, lines 143–165, 185–189, 259). |
| 18 | ASC parsing is fragile and locale-dependent | Not fixed | Parsing slices `line[..4]` without checking line length and uses culture-dependent numeric parsing (`AscReader.cs`, lines 120–175). |
| 19 | Navigation remains active after a failed calculated-file load | Not fixed | Loading a replacement clears `dcm` but does not reset page navigation; page handlers access `asc.Value` without checking that the data exists (`MainForm.cs`, lines 59–65, 237–275). |
| 20 | Negative normalization positions cannot be entered | Not fixed | `crosslineX` and `inlineZ` do not set a negative `Minimum`, leaving `NumericUpDown`’s default minimum of zero (`Options.Designer.cs`, lines 178–215). |
| 21 | PDF export leaks temporary files and lacks failure cleanup | Partially fixed | Export now uses a random `.png` path and `finally` cleanup, addressing the original extra-file leak (lines 960–984). A failure before `tempFiles.Add` can still leave a file behind, and a deletion failure can prevent cursor restoration. Bitmap disposal remains covered by finding 13. |

### Summary

Findings 1–20 still appear present in the current source. Finding 21’s original temporary-file leak appears addressed, but failure cleanup still has edge cases. These conclusions are based on source inspection and do not replace application-level testing.