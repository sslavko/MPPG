using EvilDICOM.Core;
using EvilDICOM.Core.Extensions;
using ScottPlot;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using static MPPG.ArrayUtils;

namespace MPPG
{
    public partial class MainForm : Form
    {
        private AscReader.Measurements? asc;
        private DcmReader.CalculatedData? dcm;
        private int pageNum = 1;

        public MainForm()
        {
            InitializeComponent();

            Shown += OnMainFormShown;
        }

        private async void OnMainFormShown(object? sender, EventArgs e)
        {
            Shown -= OnMainFormShown;

            var args = Environment.GetCommandLineArgs();
            if (args.Length == 3)
            {
                await OpenCalculatedFileAsync(args[1]);
                OpenMeasuredFile(args[2]);
            }
        }

        private void OnExit(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ClearGraphs()
        {
            drawingPanel.Controls.Clear();
            txtTitle.Text = "";
        }

        private void ClearPages()
        {
            pageNum = 1;
            txtPageNum.Text = pageNum.ToString();
            txtPageNum.Enabled = false;
            btnLeftPageNo.Enabled = false;
            btnRightPageNo.Enabled = false;
        }

        private async void OnOpenCalculatedFile(object sender, EventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Calculated DICOM Files (*.dcm)|*.dcm"
            };

            if (dlg.ShowDialog() == DialogResult.OK)
                await OpenCalculatedFileAsync(dlg.FileName);
        }

        private async Task OpenCalculatedFileAsync(string filePath)
        {
            ClearGraphs();
            exportPDFToolStripMenuItem.Enabled = false;
            setOffsetToolStripMenuItem.Enabled = false;
            Cursor = Cursors.WaitCursor;
            txtDCMFile.Text = Path.GetFileName(filePath);
            dcm = null;

            try
            {
                if (!File.Exists(filePath))
                {
                    txtDCMStatus.Text = "File not found";
                    txtDCMOffset.Text = "";
                    return;
                }

                var loadResult = await LoadingForm.RunAsync(this, () =>
                {
                    var dcmFile = DICOMObject.Read(filePath);
                    var dcmSel = dcmFile.GetSelector();

                    if (dcmSel.Modality?.Data != "RTDOSE")
                        return (IsDose: false, Data: (DcmReader.CalculatedData?)null);

                    var pixelStream = dcmFile.GetPixelStream();
                    return (
                        IsDose: true,
                        Data: (DcmReader.CalculatedData?)DcmReader.Read(dcmSel, pixelStream, filePath));
                });

                if (!loadResult.IsDose)
                {
                    txtDCMStatus.Text = "Not a DICOM-RT DOSE file";
                    txtDCMOffset.Text = "";
                    return;
                }

                if (loadResult.Data is not DcmReader.CalculatedData loadedData)
                {
                    txtDCMStatus.Text = "Failed to load DICOM file";
                    txtDCMOffset.Text = "";
                    return;
                }

                dcm = loadedData;
                CheckSpacing(loadedData);

                if (dcm.Value.Offset == null)
                {
                    var temp = dcm.Value;
                    temp.Offset = new Float3Struct();
                    dcm = temp;
                }

                UpdateOffset();
                txtDCMStatus.Text = "Ready";
            }
            catch (Exception)
            {
                txtDCMStatus.Text = "Failed to load DICOM file";
                txtDCMOffset.Text = "";
                dcm = null;
            }
            finally
            {
                Cursor = Cursors.Default;
                runToolStripMenuItem.Enabled = dcm != null && asc != null;
                setOffsetToolStripMenuItem.Enabled = dcm != null;
            }
        }

        private void UpdateOffset()
        {
            var offset = dcm.Value.Offset.Value;
            txtDCMOffset.Text = string.Format(
                "x: {0:F3}, y: {1:F3}, z: {2:F3}",
                offset.X,
                offset.Y,
                offset.Z);
        }

        /*
         * Check for non-uniform dose grid axes. Some TPS(e.g. ViewRay) exports DICOM - RT dose files
         * that have rounding errors in the (X, Y, Z) positions, resulting in a non-uniform dose grid.
         * The following code checks for this condition, determines how large it is and resamples to a uniform spacing.
         */
        private static void CheckSpacing(DcmReader.CalculatedData calcData)
        {
            var spacingTolerance = 0.00001;

            // X
            var space = FindSpacing(calcData.X);
            if (space > spacingTolerance)
            {
                // Apply new linearly spaced values for positions
                if (space > 0.001) // Warn user if maximum spacing is larger than 1 / 100 mm
                {
                    MessageBox.Show(string.Format("WARNING: The calculated x-axis values are not uniformly spaced. The maximum discrepancy is {0} cm.", space),
                                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                FillLinearlySpaced(calcData.X);
            }

            // Y
            space = FindSpacing(calcData.Y);
            if (space > spacingTolerance)
            {
                if (space > 0.001) // Warn user if maximum spacing is larger than 1 / 100 mm
                {
                    MessageBox.Show(string.Format("WARNING: The calculated y-axis values are not uniformly spaced. The maximum discrepancy is {0} cm.", space),
                                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                FillLinearlySpaced(calcData.Y);
            }

            // Z
            space = FindSpacing(calcData.Z);
            if (space > spacingTolerance)
            {
                if (space > 0.001) // Warn user if maximum spacing is larger than 1 / 100 mm
                {
                    MessageBox.Show(string.Format("WARNING: The calculated z-axis values are not uniformly spaced. The maximum discrepancy is {0} cm.", space),
                                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                FillLinearlySpaced(calcData.Z);
            }
        }

        private void OnOpenMeasuredFile(object sender, EventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Measured Files (*.asc)|*.asc"
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                OpenMeasuredFile(dlg.FileName);
            }
        }

        private void OpenMeasuredFile(string filePath)
        {
            ClearPages();
            ClearGraphs();
            exportPDFToolStripMenuItem.Enabled = false;
            txtASCFile.Text = Path.GetFileName(filePath);
            asc = AscReader.Read(filePath);
            if (asc != null)
            {
                var numI = 0; // inline
                var numC = 0; // crossline
                var numP = 0; // pdd
                var numO = 0; // other
                foreach (var measurement in asc.Value.Data)
                {
                    switch (measurement.AxisType)
                    {
                        case 'X':
                            numC++;
                            break;
                        case 'Y':
                            numI++;
                            break;
                        case 'Z':
                            numP++;
                            break;
                        default:
                            numO++;
                            break;
                    }
                }
                txtASCStatus.Text = string.Format("{0} inline, {1} crossline, {2} depth-dose, and {3} other profiles", numI, numC, numP, numO);
                txtASCMeasurements.Text = asc.Value.NumberOfMeasurements.ToString();
            }
            else
            {
                txtASCStatus.Text = "Failed to load";
                txtASCMeasurements.Text = "";
                asc = null;
            }
            ;

            runToolStripMenuItem.Enabled = dcm != null && asc != null;
        }

        private void OnOptions(object sender, EventArgs e)
        {
            var opts = new Options();
            if (opts.ShowDialog(this) == DialogResult.OK)
            {
                ClearPages();
                ClearGraphs();
            }
        }

        private void OnSetOffset(object sender, EventArgs e)
        {
            if (dcm == null)
                return;

            var offsetForm = new Offset(dcm.Value.Offset ?? new Float3Struct());
            if (offsetForm.ShowDialog(this) != DialogResult.OK)
                return;

            var data = dcm.Value;

            var oldOffset = data.Offset ?? new Float3Struct();
            var newOffset = offsetForm.OffsetValue;

            data.X = ShiftAxis(data.X, oldOffset.X - newOffset.X);
            data.Y = ShiftAxis(data.Y, oldOffset.Y - newOffset.Y);
            data.Z = ShiftAxis(data.Z, oldOffset.Z - newOffset.Z);
            data.Offset = newOffset;

            dcm = data;

            UpdateOffset();
            ClearPages();
            ClearGraphs();
        }

        private static float[] ShiftAxis(float[] axis, float delta)
        {
            var shifted = new float[axis.Length];

            for (int i = 0; i < axis.Length; i++)
                shifted[i] = axis[i] + delta;

            return shifted;
        }

        private void CheckPageButtons()
        {
            btnLeftPageNo.Enabled = pageNum > 1;
            btnRightPageNo.Enabled = pageNum < asc.Value.NumberOfMeasurements;
        }

        private void OnPrevPage(object sender, EventArgs e)
        {
            if (pageNum > 1)
            {
                pageNum--;
                txtPageNum.Text = pageNum.ToString();
            }
        }

        private void OnNextPage(object sender, EventArgs e)
        {
            if (pageNum < asc.Value.NumberOfMeasurements)
            {
                pageNum++;
                txtPageNum.Text = pageNum.ToString();
            }
        }

        private void OnPageNumChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtPageNum.Text, out int val) && val >= 1 && val <= asc.Value.NumberOfMeasurements)
            {
                Cursor = Cursors.WaitCursor;
                pageNum = val;
                ClearGraphs();
                var plotData = PrepareData(asc.Value.Data[pageNum - 1]);
                VerifyData(ref plotData);
                Plot(plotData, drawingPanel, true);
                CheckPageButtons();
                Cursor = Cursors.Default;
            }

            txtPageNum.Text = pageNum.ToString();
        }

        private void OnRun(object sender, EventArgs e)
        {
            if (asc == null || dcm == null)
                return;

            Cursor = Cursors.WaitCursor;

            ClearPages();
            ClearGraphs();
            exportPDFToolStripMenuItem.Enabled = true;

            var measurements = asc.Value;

            for (int i = 0; i < measurements.NumberOfMeasurements; i++)
                CheckDataBoundaries(measurements.Data[0], i + 1);

            PlotData plotData = PrepareData(measurements.Data[0]);
            VerifyData(ref plotData);
            Plot(plotData, drawingPanel, true);

            txtPageNum.Enabled = true;
            btnRightPageNo.Enabled = measurements.NumberOfMeasurements > 1;

            Cursor = Cursors.Default;
        }

        private struct PlotData
        {
            internal float[] positions;
            internal float[] measuredValues;
            internal float[] calculatedValues;
            internal float[] gamma;
            internal float[] distMinGamma;
            internal float[] doseMinGamma;
            internal float cdRef;
            internal Float3Struct? normLoc; // Normalization location if provided, or null if Dmax is used
            internal string plotTitle;
            internal string horAxisText;
            internal float threshold;
            internal float passRate;
        }

        private void Plot(PlotData plotData, TableLayoutPanel panel, bool screenDrawing)
        {
            if (screenDrawing)
                txtTitle.Text = plotData.plotTitle;

            var settings = new Properties.Settings();
            var drawDashedGraphs = settings.dashedGraphs;

            // Relative Dose plot
            var relDosePlot = new ScottPlot.WinForms.FormsPlot()
            {
                Dock = DockStyle.Fill
            };
            panel.Controls.Add(relDosePlot, 0, 0);
            relDosePlot.Plot.ShowLegend(Alignment.UpperRight);
            var graph = relDosePlot.Plot.Add.Scatter(plotData.positions, plotData.measuredValues);
            graph.LegendText = "Measured";
            graph.Color = ScottPlot.Colors.Blue;
            graph.MarkerStyle = MarkerStyle.None;

            graph = relDosePlot.Plot.Add.Scatter(plotData.positions, plotData.calculatedValues);
            graph.LegendText = "TPS";
            graph.Color = ScottPlot.Colors.Red;
            if (drawDashedGraphs)
                graph.LineStyle.Pattern = LinePattern.Dashed;

            graph.MarkerStyle = MarkerStyle.None;

            var threshold = new float[plotData.calculatedValues.Length];
            for (int i = 0; i < threshold.Length; i++)
                threshold[i] = plotData.threshold;

            graph = relDosePlot.Plot.Add.Scatter(plotData.positions, threshold);
            graph.LegendText = "Threshold";
            graph.Color = ScottPlot.Colors.Magenta;
            graph.LineStyle.Pattern = LinePattern.Dotted;
            graph.MarkerStyle = MarkerStyle.None;

            relDosePlot.Plot.XLabel(plotData.horAxisText);
            relDosePlot.Plot.Axes.SetLimitsX(plotData.positions[0], plotData.positions[^1]);
            relDosePlot.Plot.YLabel("Relative Dose");
            relDosePlot.Plot.FigureBackground.Color = ScottPlot.Colors.White;
            relDosePlot.Refresh();

            var tpsDoseLabel = new System.Windows.Forms.Label()
            {
                Text = string.Format("TPS dose at normalization point is {0:F3} Gy", plotData.cdRef),
                Location = new Point(55, 17),
                BackColor = System.Drawing.Color.White,
                AutoSize = true
            };
            relDosePlot.Controls.Add(tpsDoseLabel);
            if (screenDrawing)
                tpsDoseLabel.BringToFront();

            // Gamma plot
            var gamaPlot = new ScottPlot.WinForms.FormsPlot()
            {
                Dock = DockStyle.Fill,
            };
            panel.Controls.Add(gamaPlot, 0, 1);

            graph = gamaPlot.Plot.Add.Scatter(plotData.positions, plotData.gamma);
            graph.Color = ScottPlot.Colors.Blue;
            graph.MarkerStyle = MarkerStyle.None;

            gamaPlot.Plot.XLabel(plotData.horAxisText);
            gamaPlot.Plot.Axes.SetLimitsX(plotData.positions[0], plotData.positions[^1]);
            gamaPlot.Plot.YLabel("Gamma");
            gamaPlot.Plot.Axes.SetLimitsY(0, 1.5);
            gamaPlot.Plot.FigureBackground.Color = ScottPlot.Colors.White;
            gamaPlot.Refresh();

            var passRateLabel = new System.Windows.Forms.Label()
            {
                Text = "Pass rate: " + (float.IsNaN(plotData.passRate) ? "N/A" : string.Format("{0:F1}%", plotData.passRate)),
                Location = new Point(55, 17),
                BackColor = System.Drawing.Color.White,
                AutoSize = true
            };
            gamaPlot.Controls.Add(passRateLabel);
            if (screenDrawing)
                passRateLabel.BringToFront();

            // AU plot
            var auPlot = new ScottPlot.WinForms.FormsPlot()
            {
                Dock = DockStyle.Fill,
            };
            panel.Controls.Add(auPlot, 0, 2);
            auPlot.Plot.ShowLegend(Alignment.UpperRight);

            graph = auPlot.Plot.Add.Scatter(plotData.positions, plotData.distMinGamma);
            graph.LegendText = "distMinGam";
            graph.Color = ScottPlot.Colors.Blue;
            graph.MarkerStyle = MarkerStyle.None;

            graph = auPlot.Plot.Add.Scatter(plotData.positions, plotData.doseMinGamma);
            graph.LegendText = "doseMinGam";
            if (drawDashedGraphs)
                graph.LineStyle.Pattern = LinePattern.Dashed;

            graph.Color = ScottPlot.Colors.Red;
            graph.MarkerStyle = MarkerStyle.None;

            auPlot.Plot.XLabel(plotData.horAxisText);
            auPlot.Plot.Axes.SetLimitsX(plotData.positions[0], plotData.positions[^1]);
            auPlot.Plot.YLabel("AU");
            auPlot.Plot.Axes.SetLimitsY(0, 1.5);
            auPlot.Plot.FigureBackground.Color = ScottPlot.Colors.White;
            auPlot.Refresh();
        }

        /* 
         * Evaluate the calculated dose grid to determine if the measure profile fits inside
         * Check if calculated dose grid is larger than measured for all boundaries
         */
        private void CheckDataBoundaries(AscReader.SingleMeasurement measurement, int measurementNumber)
        {
            // WARNING: Not tested, we need data for this use case!

            var measData = measurement.BeamData;
            var calData = dcm.Value;

            var minx = measData.X[0] < calData.X[0];
            var miny = measData.Z[0] < calData.Y[0];
            var minz = measData.Y[0] < calData.Z[0];
            var maxx = measData.X[^1] > calData.X[^1];
            var maxy = measData.Z[^1] > calData.Y[^1];
            var maxz = measData.Y[^1] > calData.Z[^1];

            // If the measured dose extends outside calculated dose for any dimension, warn the user
            if (minx || maxx || miny || maxy || minz || maxz)
            {
                var str = string.Format("Measurement number {0}{1}", measurementNumber, Environment.NewLine);
                str += "Calculated dose grid does not fully encompass measured dose profile:";

                var minIndex = new int[3];
                var maxIndex = new int[3];

                if (minx)
                {
                    str += string.Format("{0}Crossline Minimum: Measured = {1:F2}, Calculated = {2:F2}",
                        Environment.NewLine, measData.X[0], calData.X[0]);

                    var ind = 0;
                    while (measData.X[ind] < calData.X[0] && ind < measData.X.Length)
                        ind++;
                    minIndex[0] = ind;
                }

                if (maxx)
                {
                    str += string.Format("{0}Crossline Maximum: Measured = {1:F2}, Calculated = {2:F2}",
                        Environment.NewLine, measData.X[^1], calData.X[^1]);

                    var ind = measData.X.Length - 1;
                    while (measData.X[ind] > calData.X[^1] && ind > 0)
                        ind--;
                    maxIndex[0] = ind;
                }

                if (miny)
                {
                    str += string.Format("{0}Depth Minimum: Measured = {1:F2}, Calculated = {2:F2}",
                        Environment.NewLine, measData.Z[0], calData.Y[0]);

                    var ind = 0;
                    while (measData.Z[ind] < calData.Y[0] && ind < measData.Z.Length)
                        ind++;
                    minIndex[2] = ind;
                }

                if (maxy)
                {
                    str += string.Format("{0}Depth Maximum: Measured = {1:F2}, Calculated = {2:F2}",
                        Environment.NewLine, measData.Z[^1], calData.Y[^1]);

                    var ind = measData.Z.Length - 1;
                    while (measData.Z[ind] > calData.Y[^1] && ind > 0)
                        ind--;
                    maxIndex[2] = ind;
                }

                if (minz)
                {
                    str += string.Format("{0}Inline Minimum: Measured = {1:F2}, Calculated = {2:F2}",
                        Environment.NewLine, measData.Y[0], calData.Z[0]);

                    var ind = 0;
                    while (measData.Y[ind] < calData.Z[0] && ind < measData.Y.Length)
                        ind++;
                    minIndex[1] = ind;
                }

                if (maxz)
                {
                    str += string.Format("{0}Inline Maximum: Measured = {1:F2}, Calculated = {2:F2}",
                        Environment.NewLine, measData.Y[^1], calData.Z[^1]);

                    var ind = measData.Y.Length - 1;
                    while (measData.Y[ind] > calData.Z[^1] && ind > 0)
                        ind--;
                    maxIndex[1] = ind;
                }

                // Shrink measured dose parameters
                if (minx || miny || minz)
                {
                    var rem = minIndex.Max();
                    measData.X = measData.X.Skip(rem).ToArray();
                    measData.Y = measData.Y.Skip(rem).ToArray();
                    measData.Z = measData.Z.Skip(rem).ToArray();
                    measData.V = measData.V.Skip(rem).ToArray();
                }

                if (maxx || maxy || maxz)
                {
                    var rem = maxIndex.Min();
                    measData.X = measData.X.SkipLast(rem).ToArray();
                    measData.Y = measData.Y.SkipLast(rem).ToArray();
                    measData.Z = measData.Z.SkipLast(rem).ToArray();
                    measData.V = measData.V.SkipLast(rem).ToArray();
                }

                str += string.Format("{0}{0}Measured dose profile has been truncated to allow interpolation of calculated dose data. The full measured profile will not be analyzed. This can be resolved by making the calculation dose grid larger.", Environment.NewLine);
                MessageBox.Show(str, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static float InterpolateTrilinear(DcmReader.CalculatedData data, double x, double y, double z)
        {
            if (data.X is null || data.Y is null || data.Z is null || data.V is null)
                throw new ArgumentException("The calculated dose grid is incomplete.", nameof(data));

            if (data.V.GetLength(0) != data.X.Length ||
                data.V.GetLength(1) != data.Y.Length ||
                data.V.GetLength(2) != data.Z.Length)
                throw new ArgumentException("Dose-grid dimensions must match the coordinate-axis lengths.", nameof(data));

            var (x0, x1, tx) = FindBracket(data.X, x, nameof(x));
            var (y0, y1, ty) = FindBracket(data.Y, y, nameof(y));
            var (z0, z1, tz) = FindBracket(data.Z, z, nameof(z));

            var dose = data.V;

            var c00 = Lerp(dose[x0, y0, z0], dose[x1, y0, z0], tx);
            var c10 = Lerp(dose[x0, y1, z0], dose[x1, y1, z0], tx);
            var c01 = Lerp(dose[x0, y0, z1], dose[x1, y0, z1], tx);
            var c11 = Lerp(dose[x0, y1, z1], dose[x1, y1, z1], tx);

            var c0 = Lerp(c00, c10, ty);
            var c1 = Lerp(c01, c11, ty);

            return (float)Lerp(c0, c1, tz);

            static double Lerp(double a, double b, double t)
            {
                return a + (b - a) * t;
            }

            static (int Lower, int Upper, double Weight) FindBracket(float[] axis, double value, string axisName)
            {
                if (axis.Length < 2)
                {
                    throw new ArgumentException(
                        $"The {axisName} axis must contain at least two coordinates.",
                        axisName);
                }

                if (!double.IsFinite(value))
                {
                    throw new ArgumentOutOfRangeException(
                        axisName,
                        value,
                        "The interpolation coordinate must be finite.");
                }

                for (int i = 0; i < axis.Length; i++)
                {
                    if (!float.IsFinite(axis[i]))
                    {
                        throw new ArgumentException(
                            $"The {axisName} axis contains a non-finite coordinate.",
                            axisName);
                    }
                }

                var ascending = axis[1] > axis[0];
                if (axis[1] == axis[0])
                {
                    throw new ArgumentException(
                        $"The {axisName} axis must be strictly monotonic.",
                        axisName);
                }

                for (int i = 1; i < axis.Length; i++)
                {
                    if (ascending ? axis[i] <= axis[i - 1] : axis[i] >= axis[i - 1])
                    {
                        throw new ArgumentException(
                            $"The {axisName} axis must be strictly monotonic.",
                            axisName);
                    }
                }

                var min = Math.Min(axis[0], axis[^1]);
                var max = Math.Max(axis[0], axis[^1]);

                if (value < min || value > max)
                    throw new ArgumentOutOfRangeException(axisName, value, $"The coordinate is outside the {axisName} axis bounds [{min}, {max}].");

                var low = 0;
                var high = axis.Length - 1;

                while (high - low > 1)
                {
                    var middle = low + (high - low) / 2;

                    if (ascending ? value < axis[middle] : value > axis[middle])
                        high = middle;
                    else
                        low = middle;
                }

                var weight = (value - axis[low]) / (axis[high] - axis[low]);
                return (low, high, weight);
            }
        }

        /* Prepare data for drawing on graphs
         */
        private PlotData PrepareData(AscReader.SingleMeasurement measurement)
        {
            var measData = measurement.BeamData;
            var calcData = dcm.Value;

            // Find the moving axis
            // Note that for diagonal type 'D' we still take X!
            var idm = measData.X;
            if (measurement.AxisType == 'Y')
                idm = measData.Y;
            else if (measurement.AxisType == 'Z')
                idm = measData.Z;

            // *** Resample for gamma analysis ***

            // Resample independent data with the same range but a finer spacing
            var SAMP_PER_CM = 200; // samples per cm
            var idmRange = Math.Abs(idm[^1] - idm[0]);
            var numberOfPoints = Math.Min(2500, (int)Math.Floor(SAMP_PER_CM * idmRange)); // number of samples needed, max 2500

            var plotData = new PlotData
            {
                positions = new float[numberOfPoints]
            };
            plotData.positions[0] = idm[0];   // Insert first value
            plotData.positions[^1] = idm[^1]; // Insert last value

            // Fill the array of positions with linearly spaced values between first and last values
            FillLinearlySpaced(plotData.positions);

            // Interpolator initialization requires arrays of doubles, not floats
            var measuredPositions = idm.Select(n => Math.Round((double)n, 4)).ToArray();
            var measuredValues = measData.V.Select(n => Math.Round((double)n, 4)).ToArray();

            // Create interpolator with measured positions and values (real measured data)
            var interpolatorM = MathNet.Numerics.Interpolation.CubicSpline.InterpolatePchipSorted(
                measuredPositions,
                measuredValues);

            // Find interpolated measured values for each of new positions
            plotData.measuredValues = new float[numberOfPoints];
            plotData.calculatedValues = new float[numberOfPoints];
            for (var i = 0; i < numberOfPoints; i++)
                plotData.measuredValues[i] = (float)interpolatorM.Interpolate(plotData.positions[i]);

            // Prepare calculated data for interpolation
            int xIndex, yIndex, zIndex;
            var calculatedPositions = Array.Empty<double>();
            var calculatedValues = Array.Empty<double>();

            switch (measurement.AxisType)
            {
                case 'X':
                    yIndex = FindNearestIndex(calcData.Y, measurement.BeamData.Z[0]);
                    zIndex = FindNearestIndex(calcData.Z, measurement.BeamData.Y[0]);

                    for (int i = 0; i < numberOfPoints; i++)
                        plotData.calculatedValues[i] = InterpolateTrilinear(calcData, plotData.positions[i], calcData.Y[yIndex], calcData.Z[zIndex]);
                    break;
                case 'Z':
                    xIndex = FindNearestIndex(calcData.X, measurement.BeamData.X[0]);
                    zIndex = FindNearestIndex(calcData.Z, measurement.BeamData.Y[0]);

                    for (int i = 0; i < numberOfPoints; i++)
                        plotData.calculatedValues[i] = InterpolateTrilinear(calcData, calcData.X[xIndex], plotData.positions[i], calcData.Z[zIndex]);
                    break;
                case 'Y':
                    xIndex = FindNearestIndex(calcData.X, measurement.BeamData.X[0]);
                    yIndex = FindNearestIndex(calcData.Y, measurement.BeamData.Z[0]);

                    for (int i = 0; i < numberOfPoints; i++)
                        plotData.calculatedValues[i] = InterpolateTrilinear(calcData, calcData.X[xIndex], calcData.Y[yIndex], plotData.positions[i]);
                    break;
                case 'D':
                    {
                        var beamData = measurement.BeamData;

                        var xStart = beamData.X[0];
                        var xEnd = beamData.X[^1];

                        // BeamData.Z maps to calculated Y; BeamData.Y maps to calculated Z.
                        var calcYStart = beamData.Z[0];
                        var calcYEnd = beamData.Z[^1];
                        var calcZStart = beamData.Y[0];
                        var calcZEnd = beamData.Y[^1];

                        for (int i = 0; i < numberOfPoints; i++)
                        {
                            var t = (plotData.positions[i] - xStart) / (xEnd - xStart);

                            var calcY = calcYStart + t * (calcYEnd - calcYStart);
                            var calcZ = calcZStart + t * (calcZEnd - calcZStart);

                            plotData.calculatedValues[i] = InterpolateTrilinear(calcData, plotData.positions[i], calcY, calcZ);
                        }

                        break;
                    }
            }

            // *** Normalization ***

            // Measured data are always normalized with maximum value
            var maxMeasuredVal = plotData.measuredValues.Max();
            for (int i = 0; i < plotData.measuredValues.Length; i++)
                plotData.measuredValues[i] /= maxMeasuredVal;

            // Apply normalization to calculated values, use user preferences to determine normalization location
            var settings = new Properties.Settings();
            plotData.normLoc = null;
            string normText = "";
            switch (measurement.AxisType)
            {
                case 'X':
                    // The x position of the measurement changes, so the profile must have some crossline profile component.
                    // Normalization based on crossline normalization preferences:
                    if (settings.NormInCrossMan)
                    {
                        plotData.normLoc = new Float3Struct(settings.crossX, measurement.BeamData.Z[0], measurement.BeamData.Y[0]);
                        normText = string.Format("Profiles normalized at X = {0:F2} cm", plotData.normLoc.Value.X);
                    }

                    plotData.horAxisText = "Crossline Position (X) [cm]";
                    plotData.plotTitle = string.Format("Crossline Profiles at Depth(Y) = {0:F2} cm, Inline Position(Z) = {1:F2} cm",
                        measurement.BeamData.Z[0],
                        measurement.BeamData.Y[0]);
                    break;
                case 'Y':
                    // The y position of the measurement changes, so the profile must have some inline profile component.
                    // Normalization based on inline normalization preferences:
                    if (settings.NormInCrossMan)
                    {
                        plotData.normLoc = new Float3Struct(measurement.BeamData.X[0], measurement.BeamData.Z[0], settings.inlineZ);
                        normText = string.Format("Profiles normalized at Z = {0:F2} cm", plotData.normLoc.Value.Z);
                    }

                    plotData.horAxisText = "Inline Position (Z) [cm]";
                    plotData.plotTitle = string.Format("Inline Profiles at Depth(Y) = {0:F2} cm, Crossline Position(X) = {1:F2} cm",
                        measurement.BeamData.Z[0],
                        measurement.BeamData.X[0]);
                    break;
                case 'Z':
                    // The depth of the measurement changes, so the profile must have some depth dose component.
                    // Normalization based on PDD normalization preferences:
                    if (settings.normDepthMan)
                    {
                        plotData.normLoc = new Float3Struct(measurement.BeamData.X[0], settings.depthY, measurement.BeamData.Y[0]);
                        normText = string.Format("Profiles normalized at Y = {0:F2} cm", plotData.normLoc.Value.Y);
                    }

                    plotData.horAxisText = "Depth (Y) [cm]";
                    plotData.plotTitle = string.Format("Depth-Dose Profiles at Crossline Position (X) = {0:F2} cm, Inline Position (Z) = {1:F2} cm",
                        measurement.BeamData.X[0],
                        measurement.BeamData.Y[0]);
                    break;
                case 'D':
                    // This is the case when axis type is diagonal. We will still use X axis (crossline) setting
                    // Normalization based on crossline normalization preferences:
                    if (settings.NormInCrossMan)
                    {
                        plotData.normLoc = new Float3Struct(settings.crossX, measurement.BeamData.Z[0], settings.inlineZ);
                        normText = string.Format("Profiles normalized at X = {0:F2} cm; Z = {1:F2} cm", plotData.normLoc.Value.X, plotData.normLoc.Value.Z);
                    }
                    plotData.horAxisText = "Crossline Position (X) [cm]";
                    plotData.plotTitle = string.Format("Diagonal Profiles from ({0:F2}, {1:F2}, {2:F2}) to ({3:F2}, {4:F2}, {5:F2})",
                        measurement.StartPos.X,
                        measurement.StartPos.Z,
                        measurement.StartPos.Y,
                        measurement.EndPos.X,
                        measurement.EndPos.Z,
                        measurement.EndPos.Y);
                    break;
            }

            if (plotData.normLoc.HasValue)
            {
                // Normalization position is specified by user
                plotData.cdRef = InterpolateTrilinear(calcData, plotData.normLoc.Value.X, plotData.normLoc.Value.Y, plotData.normLoc.Value.Z);

                var m = 1.0f;
                // Normalize measured value at normalization location
                switch (measurement.AxisType)
                {
                    case 'X':
                    case 'D':
                        m = (float)interpolatorM.Interpolate(plotData.normLoc.Value.X) / maxMeasuredVal;
                        break;
                    case 'Y':
                        m = (float)interpolatorM.Interpolate(plotData.normLoc.Value.Z) / maxMeasuredVal;
                        break;
                    case 'Z':
                        m = (float)interpolatorM.Interpolate(plotData.normLoc.Value.Y) / maxMeasuredVal;
                        break;
                }

                // Normalize calculated values at normalization location - match measured value at normalization location
                var q = m / plotData.cdRef;
                for (int i = 0; i < plotData.calculatedValues.Length; i++)
                    plotData.calculatedValues[i] *= q;
            }
            else
            {
                // Use maximum value for normalization
                normText = "Profiles normalized at maximum dose location for each profile";
                plotData.cdRef = plotData.calculatedValues.Max();
                for (int i = 0; i < plotData.calculatedValues.Length; i++)
                    plotData.calculatedValues[i] /= plotData.cdRef;
            }

            if (settings.useThreshold)
                plotData.threshold = settings.threshold / 100;
            else
                plotData.threshold = 0;

            plotData.gamma = new float[numberOfPoints];

            plotData.plotTitle = string.Format("{0}{1}{2}{1}{3}",
                                    Path.GetFileNameWithoutExtension(txtDCMFile.Text),
                                    Environment.NewLine,
                                    plotData.plotTitle,
                                    normText);

            return plotData;
        }

        /*
         * Reference:
         *   D.A.Low and J.F.Dempsey.Evaluation of the gamma dose distribution
         *   comparison method.Medical Physics, 30(5):2455 2464, 2003.
         */
        private static void VerifyData(ref PlotData plotData)
        {
            var settings = new Properties.Settings();
            var useLocalAnalysis = settings.doseAnalysisLocal;

            // Distance threshold
            var distThr = (double)settings.dta;
            var distThrSquared = distThr * distThr;

            // Dose threshold
            var doseThr = (double)settings.doseDiff / 100.0; // Convert from percent to decimal
            var doseThrSquared = doseThr * doseThr;

            var len = plotData.positions.Length;

            plotData.gamma = new float[len];
            plotData.distMinGamma = new float[len];
            plotData.doseMinGamma = new float[len];

            // One gamma value per calculated sample, searching all measured samples.
            for (int calcIndex = 0; calcIndex < len; calcIndex++)
            {
                var minGammaSquared = double.PositiveInfinity;
                var minDistErr = 0.0;
                var minDoseErr = 0.0;

                for (int measuredIndex = 0; measuredIndex < len; measuredIndex++)
                {
                    var distanceMm =
                        ((double)plotData.positions[measuredIndex] - plotData.positions[calcIndex]) * 10.0;
                    var distErr = distanceMm * distanceMm / distThrSquared;

                    var doseDifference =
                        (double)plotData.measuredValues[measuredIndex] -
                        plotData.calculatedValues[calcIndex];

                    if (useLocalAnalysis)
                        doseDifference /= plotData.measuredValues[measuredIndex];

                    var doseErr = doseDifference * doseDifference / doseThrSquared;
                    var gammaSquared = distErr + doseErr;

                    if (gammaSquared < minGammaSquared)
                    {
                        minGammaSquared = gammaSquared;
                        minDistErr = distErr;
                        minDoseErr = doseErr;
                    }
                }

                plotData.gamma[calcIndex] = (float)Math.Sqrt(minGammaSquared);
                plotData.distMinGamma[calcIndex] = (float)Math.Sqrt(minDistErr);
                plotData.doseMinGamma[calcIndex] = (float)Math.Sqrt(minDoseErr);
            }

            var aboveTh = 0;
            var aboveThPass = 0;

            for (int i = 0; i < len; i++)
            {
                if (plotData.measuredValues[i] >= plotData.threshold &&
                    plotData.calculatedValues[i] > 0)
                {
                    aboveTh++;
                    if (plotData.gamma[i] <= 1)
                        aboveThPass++;
                }
            }

            plotData.passRate = aboveTh == 0
                ? float.NaN
                : (float)aboveThPass / aboveTh * 100;
        }

        private void OnExportPDF(object sender, EventArgs e)
        {
            var dlg = new SaveFileDialog
            {
                FileName = Path.GetFileNameWithoutExtension(txtDCMFile.Text),
                Filter = "PDF file (*.pdf)|*.pdf"
            };
            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            Cursor = Cursors.WaitCursor;
            var doc = new Document();
            var bmpWidth = (int)(16 / 2.54 * 300);  // 16cm at 300dpi
            var bmpHeight = (int)(10 / 2.54 * 300); // 10cm at 300dpi

            var measurements = asc.Value;
            var tempFiles = new List<string>();

            // Prepare off-screen panel for drawing
            var panel = new TableLayoutPanel
            {
                Width = bmpWidth,
                Height = bmpHeight,
                RowCount = 3
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));

            // Insert first page in PDF with detailed information about this calculation
            var section = doc.AddSection();
            var settings = new Properties.Settings();

            var table = section.AddTable();
            table.Borders.Color = MigraDoc.DocumentObjectModel.Colors.Black;

            table.AddColumn("7cm");
            table.AddColumn("10cm");

            var row = table.AddRow();
            row.Cells[0].AddParagraph("Measurement file");
            row.Cells[1].AddParagraph(txtASCFile.Text);

            row = table.AddRow();
            row.Cells[0].AddParagraph("DICOM-RT DOSE file");
            row.Cells[1].AddParagraph(txtDCMFile.Text);

            row = table.AddRow();
            row.Cells[0].AddParagraph("DICOM offset");
            row.Cells[1].AddParagraph(txtDCMOffset.Text);

            row = table.AddRow();
            row.Cells[0].AddParagraph("Normalize depth dose profile to");
            if (settings.normDepthMan)
                row.Cells[1].AddParagraph(settings.depthY + "cm");
            else
                row.Cells[1].AddParagraph("Dmax");

            row = table.AddRow();
            row.Cells[0].AddParagraph(string.Format("Normalize Crossline and Inline profiles to"));
            if (settings.NormInCrossMan)
                row.Cells[1].AddParagraph(string.Format("Crossline (X) {0}cm, Inline (Z) {1}cm", settings.crossX, settings.inlineZ));
            else
                row.Cells[1].AddParagraph("Dmax");

            row = table.AddRow();
            row.Cells[0].AddParagraph("Dose difference");
            row.Cells[1].AddParagraph(settings.doseDiff.ToString() + "%");

            row = table.AddRow();
            row.Cells[0].AddParagraph("DTA");
            row.Cells[1].AddParagraph(settings.dta.ToString() + "mm");

            row = table.AddRow();
            row.Cells[0].AddParagraph("Threshold");
            row.Cells[1].AddParagraph(settings.useThreshold ? settings.threshold.ToString() : "-");

            row = table.AddRow();
            row.Cells[0].AddParagraph("Dose analysis");
            row.Cells[1].AddParagraph(settings.doseAnalysisLocal ? "Local" : "Global");

            try
            {
                for (int i = 0; i < measurements.NumberOfMeasurements; i++)
                {
                    PlotData plotData = PrepareData(measurements.Data[i]);
                    VerifyData(ref plotData);

                    // Add page break after every second graph
                    if (i % 2 == 0)
                        section.AddPageBreak();
                    else
                        section.AddParagraph();

                    section.AddParagraph(plotData.plotTitle).Format.Alignment = ParagraphAlignment.Center;

                    Plot(plotData, panel, false);
                    var bmp = new Bitmap(bmpWidth, bmpHeight);
                    bmp.SetResolution(300, 300);
                    panel.DrawToBitmap(bmp, new Rectangle(0, 0, bmpWidth, bmpHeight));
                    panel.Controls.Clear();
                    var bmpFile = Path.Combine(
                        Path.GetTempPath(),
                        Path.ChangeExtension(Path.GetRandomFileName(), ".png")
                    );
                    bmp.Save(bmpFile, System.Drawing.Imaging.ImageFormat.Png);
                    section.AddImage(bmpFile);
                    tempFiles.Add(bmpFile);
                }
                var pdfRenderer = new PdfDocumentRenderer();
                pdfRenderer.Document = doc;
                pdfRenderer.RenderDocument();
                pdfRenderer.PdfDocument.Save(dlg.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Delete temporary image files
                foreach (var tempFile in tempFiles)
                    File.Delete(tempFile);

                Cursor = Cursors.Default;
            }
        }

        private void OnAbout(object sender, EventArgs e)
        {
            var aboutBox = new AboutBox();
            aboutBox.ShowDialog();
        }
    }
}
