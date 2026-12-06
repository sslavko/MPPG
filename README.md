# MPPG

## Overview

MPPG is a Windows desktop tool for comparing measured beam dose profiles with calculated dose distributions from external-beam treatment planning systems. It is intended for commissioning and quality assurance, and provides profile and gamma-analysis plots with PDF report export.

## Origin and Acknowledgments

This C#/.NET application is based on the original MATLAB MPPG project by Dustin Jacqmin and Jeremy Bredfeldt. The original source is available in the [Open-Source-Medical-Devices/MPPG repository](https://github.com/Open-Source-Medical-Devices/MPPG).

## Features

- Compare measured and calculated crossline, inline, and depth-dose profiles.
- Normalize profiles at their maximum dose or at a specified position.
- Perform 1D profile gamma analysis using configurable dose-difference and distance-to-agreement criteria.
- Select global or local gamma analysis and an optional low-dose threshold.
- View gamma pass rates and export analysis settings and profile plots to PDF.

## Requirements

MPPG is a Windows Forms application targeting .NET 8 for Windows. It is not a cross-platform desktop application.

## Input Files

### Measured profiles

Measured profiles are loaded from `.asc` files in the structure supported by the reader, not arbitrary ASCII text files. The expected format includes:

- A `:MSR` header declaring the number of measurements.
- A `:SYS` header identifying the scanner system.
- Measurement metadata such as `%PTS`, `%STS`, and `%EDS`.
- Tab-separated measurement rows beginning with `=`.
- An `:EOM` marker ending each measurement.

The reader converts measurement coordinates from millimeters to centimeters and applies a fixed axis mapping and sign convention. Verify that your scanner export matches these conventions.

### Calculated dose

Calculated dose is loaded from `.dcm` files with DICOM modality `RTDOSE`. The measured `.asc` file and RTDOSE file may be stored in different folders.

For automatic offset discovery, MPPG searches the RTDOSE file's folder for the referenced RTPLAN and RTSTRUCT files. The structure set must contain an ROI named `ORIGIN`. Offset discovery is incomplete: extraction from the plan's dose-reference sequence and manual offset entry are not implemented. An unresolved offset can prevent the dose file from loading.

## Coordinate Systems

### DICOM patient coordinates

DICOM patient-space positions are expressed in millimeters. For the usual biped patient coordinate system, +X points toward the patient's left, +Y toward the posterior (back), and +Z toward the head (superior). Pixel and frame indices are not themselves patient coordinates: `ImagePositionPatient`, `ImageOrientationPatient`, `PixelSpacing`, and, for RTDOSE, `GridFrameOffsetVector` define their mapping into patient space.

MPPG converts dose-grid coordinates to centimeters and subtracts its detected `ORIGIN` offset. Its current reader assumes an axis-aligned dose grid and does not apply `ImageOrientationPatient`; it does not support general rotated or oblique grids.

### Measured profile coordinates

Measured ASC profiles are interpreted using the tool's IEC 61217 beam-coordinate convention: X is crossline, Y is inline, and Z is depth. The ASC reader converts positions from millimeters to centimeters and negates the imported Y coordinate to apply MPPG's sign convention. The input must use this axis orientation; verify the scanner export's sign convention before comparing profiles.

In the current comparison logic, measured X (crossline) maps to dose-grid X, measured Y (inline) maps to dose-grid Z, and measured Z (depth) maps to dose-grid Y. This mapping assumes axis-aligned dose-grid coordinates.

## Usage

1. Select **File > Open Calculated Dose File** and choose the RTDOSE file.
2. Select **File > Open Measured Dose File** and choose the ASC file.
3. Open **Options** to review normalization and gamma-analysis settings.
4. Select **Run**, then use the page controls to navigate between profiles.
5. Select **File > Export PDF** to save analysis settings and profile plots for the loaded measurements.

### Launching with command-line parameters

Pass the calculated DICOM file first and the measured ASC file second:
MPPG.exe "C:\Data\calculated.dcm" "C:\Measurements\measured.asc"

## Analysis Settings

| Setting | Default |
| --- | --- |
| Depth-dose normalization | Maximum dose (Dmax) |
| Inline and crossline normalization | Maximum dose (Dmax) |
| Dose difference | 2% |
| Distance-to-agreement (DTA) | 2 mm |
| Dose analysis | Global |
| Low-dose threshold | Disabled; configured value is 5% |

Manual normalization positions are specified in centimeters. Profile positions are displayed in centimeters, DTA is specified in millimeters, and the TPS dose at the normalization point is displayed in Gy.

A gamma value of 1 or less passes. The reported pass rate includes points whose measured relative dose is strictly above the configured threshold and whose calculated dose is positive. When the threshold is disabled, its effective value is zero.

Settings are saved per user. Dashed calculated-dose graphs can also be enabled in **Options**.

## Limitations and Validation

- Gamma analysis compares individual 1D profiles; it is not full-volume 3D gamma analysis.
- The DICOM reader assumes 16-bit, little-endian unsigned dose samples and axis-aligned dose-grid coordinates. General DICOM orientation handling is not implemented.
- ASC parsing relies on the expected file structure and the current numeric culture. Malformed files or incompatible numeric formatting may fail to load.
- Offset discovery has the limitations described under **Input Files**.
- No automated test suite is included in this repository.

The stated commissioning and QA purpose does not establish clinical validation or regulatory approval. Independently validate input conventions, coordinate alignment, normalization, and analysis results before clinical use.

## Project Structure

| File | Responsibility |
| --- | --- |
| [Program.cs](Program.cs) | Application entry point |
| [MainForm.cs](MainForm.cs) | File loading, profile preparation, gamma analysis, plotting, and PDF export |
| [AscReader.cs](AscReader.cs) | Measured-profile ASC parsing |
| [DcmReader.cs](DcmReader.cs) | DICOM dose loading and coordinate-offset discovery |
| [Options.cs](Options.cs) | Analysis preferences |
| [Properties/Settings.settings](Properties/Settings.settings) | User-setting definitions and defaults |
| [MPPG.csproj](MPPG.csproj) | Target framework and NuGet dependencies |

The application uses EvilDICOM for DICOM access, Math.NET Numerics for interpolation, ScottPlot for plotting, and PDFsharp/MigraDoc for PDF reports.

## License

MPPG is distributed under the [MIT License](LICENSE).
