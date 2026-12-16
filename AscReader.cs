using System.Diagnostics;
using static MPPG.ArrayUtils;

namespace MPPG
{
    internal class AscReader
    {
        public struct FieldSizeStruct(int x, int y)
        {
            public int X { get; internal set; } = x;
            public int Y { get; internal set; } = y;
        }

        public struct BeamData(int n)
        {
            public float[] X { get; internal set; } = new float[n];
            public float[] Y { get; internal set; } = new float[n];
            public float[] Z { get; internal set; } = new float[n];
            public float[] V { get; internal set; } = new float[n];
        }

        public struct SingleMeasurement
        {
            public string? Version { get; internal set; }
            public string? Date { get; internal set; }
            public string? Time { get; internal set; }
            public string? BeamType { get; internal set; }
            public float BeamEnergy { get; internal set; }
            public FieldSizeStruct FieldSize { get; internal set; }
            public string? DataType { get; internal set; }
            public int NumPoints { get; internal set; }
            public int SSD { get; internal set; }
            public Float3Struct StartPos { get; internal set; }
            public Float3Struct EndPos { get; internal set; }
            public BeamData BeamData { get; internal set; }
            public char AxisType { get; internal set; }
            public float Depth { get; internal set; }
        }

        public struct Measurements
        {
            public int NumberOfMeasurements { get; internal set; }
            public string? ScannerSystem { get; internal set; }
            public List<SingleMeasurement> Data;
        }

        private static void CheckDuplicates(float[] idm, float[] val)
        {
            // Check if any points of the measured data are at the same location. Get rid of any measured
            // points that are at repeat locations, this will crash interpolation
            for (int i = 1; i < idm.Length; i++)
            {
                // Use tolarance check as this is comparison of floating point values
                if (idm[i] - idm[i - 1] < 0.0001)
                {
                    Debug.WriteLine("*** Duplicate found ***");
                    // TODO: Remove duplicated measurement
                    /*not_rep_pts = [true; (idm(1:end - 1) - idm(2:end)) ~= 0]; % not repeated points
                    idm = idm(not_rep_pts); // remove repeats in the sample positions
                    md = md(not_rep_pts);   // remove repeats in measured data*/
                }
            }
        }

        public static Measurements? Read(string filePath) 
        {  
            if (!File.Exists(filePath)) 
                return null;

            Measurements ret;

            using (var reader = new StreamReader(filePath))
            {
                var line = reader.ReadLine();

                // The first line must have number of measurements
                if (line == null || !line.StartsWith(":MSR"))
                    return null;

                ret = new Measurements();
                var index = line.IndexOf('#');
                var val = index == -1 ? line[4..] : line[4..index];
                ret.NumberOfMeasurements = int.Parse(val.Trim());

                line = reader.ReadLine();

                // Second line is beam data scanner system id
                if (line == null || !line.StartsWith(":SYS"))
                    return null;

                index = line.IndexOf('#');
                val = index == -1 ? line[4..] : line[4..index];
                ret.ScannerSystem = val.Trim();

                ret.Data = new(ret.NumberOfMeasurements);
                line = reader.ReadLine();
                for (int i = 0; i < ret.NumberOfMeasurements; i++)
                {
                    var measurement = new SingleMeasurement();
                    bool reading = true;
                    var count = 0;
                    float minX = float.PositiveInfinity, maxX = float.NegativeInfinity,
                          minY = float.PositiveInfinity, maxY = float.NegativeInfinity,
                          minZ = float.PositiveInfinity, maxZ = float.NegativeInfinity;

                    while (reading && line != null)
                    {
                        if (line.StartsWith('#'))
                        {   // Skip comment lines
                            line = reader.ReadLine();
                            continue;
                        }

                        index = line.IndexOf('#');
                        if (index > -1)
                        {
                            // Strip comments
                            line = line[..index];
                        }

                        switch (line[..4])
                        {
                            case "%VNR": // Version
                                measurement.Version = line[4..].Trim();
                                break;
                            case "%DAT": // Date
                                measurement.Date = line[4..].Trim();
                                break;
                            case "%TIM": // Time
                                measurement.Time = line[4..].Trim();
                                break;
                            case "%BMT": // Beam type and energy
                                var lineParts = line.Split('\t', StringSplitOptions.TrimEntries);
                                measurement.BeamType = lineParts[1];
                                measurement.BeamEnergy = float.Parse(lineParts[2]);
                                break;
                            case "%FSZ": // Field size (x, y)
                                lineParts = line.Split('\t', StringSplitOptions.TrimEntries);
                                measurement.FieldSize = new FieldSizeStruct(int.Parse(lineParts[1]), int.Parse(lineParts[2]));
                                break;
                            case "%SCN": // Data type
                                measurement.DataType = line[4..].Trim();
                                break;
                            case "%PTS": // Number of points
                                measurement.NumPoints = int.Parse(line[4..].Trim());
                                measurement.BeamData = new BeamData(measurement.NumPoints);
                                break;
                            case "%SSD":
                                measurement.SSD = int.Parse(line[4..].Trim());
                                break;
                            case "%STS": // Start scan values in mm (X, Y, Z)
                                lineParts = line.Split('\t', StringSplitOptions.TrimEntries);
                                measurement.StartPos = new Float3Struct(
                                    float.Parse(lineParts[1]),
                                    float.Parse(lineParts[2]),
                                    float.Parse(lineParts[3]));
                                break;
                            case "%EDS": // End scan values in mm (X, Y, Z)
                                lineParts = line.Split('\t', StringSplitOptions.TrimEntries);
                                measurement.EndPos = new Float3Struct(
                                    float.Parse(lineParts[1]),
                                    float.Parse(lineParts[2]),
                                    float.Parse(lineParts[3]));
                                break;
                            case ":EOM":
                                reading = false;
                                break;
                        }

                        if (line.StartsWith('='))
                        {
                            // To match DICOM coordinate system, we take the y coordinates of the ASC file and use them as x coordinates. 
                            // We take the negated x coordinates of the ASC file and put them in y coordinates. Z values are the same.
                            // Convert all to cm by dividing by 10. The ASC file has values in mm.
                            var lineParts = line.Split('\t', StringSplitOptions.TrimEntries);
                            var x = float.Parse(lineParts[2]) / 10;  // cm
                            var y = -float.Parse(lineParts[1]) / 10; // cm
                            var z = float.Parse(lineParts[3]) / 10;  // cm
                            var v = float.Parse(lineParts[4]);

                            // Track minimum and maximum values
                            if (x < minX) minX = x;
                            if (y < minY) minY = y;
                            if (z < minZ) minZ = z;
                            if (x > maxX) maxX = x;
                            if (y > maxY) maxY = y;
                            if (z > maxZ) maxZ = z;

                            measurement.BeamData.X[count] = x;
                            measurement.BeamData.Y[count] = y;
                            measurement.BeamData.Z[count] = z;
                            measurement.BeamData.V[count] = v;
                            count++;
                        }

                        line = reader.ReadLine();
                    }

                    // Detect scanning axis
                    if (maxX - minX > .1)
                    {
                        measurement.AxisType = 'X';
                        if (measurement.BeamData.X[0] > measurement.BeamData.X[^1])
                        {
                            Array.Reverse(measurement.BeamData.X);
                            Array.Reverse(measurement.BeamData.V);
                        }
                        CheckDuplicates(measurement.BeamData.X, measurement.BeamData.V);
                    }
                    if (maxY - minY > .1)
                    {
                        // If AxisType is already set ('X') and we also have running Y then this is diagonal ('D') measurement
                        if (measurement.AxisType == '\0')
                            measurement.AxisType = 'Y';
                        else
                            measurement.AxisType = 'D';

                        if (measurement.BeamData.Y[0] > measurement.BeamData.Y[^1])
                        {
                            Array.Reverse(measurement.BeamData.Y);
                            Array.Reverse(measurement.BeamData.V);
                        }
                        CheckDuplicates(measurement.BeamData.Y, measurement.BeamData.V);
                    }
                    if (maxZ - minZ > .1)
                    {
                        measurement.AxisType = 'Z';
                        if (measurement.BeamData.Z[0] > measurement.BeamData.Z[^1])
                        {
                            Array.Reverse(measurement.BeamData.Z);
                            Array.Reverse(measurement.BeamData.V);
                        }
                        CheckDuplicates(measurement.BeamData.Z, measurement.BeamData.V);
                    }

                    if (measurement.AxisType == 'X' || measurement.AxisType == 'Y')
                        measurement.Depth = minZ;

                    // Some scanning system export profiles that have meandering position values along axes that are
                    // supposed to be fixed. This block of code pre-emptively addresses the problem by:
                    // (1) Identifies if the scan is moving along this axis. If the start and end location differ by more than 1 mm
                    // it is "moving". If they differ by less that 1 mm, then this axis is assumed to be stationary.
                    // (2) If the axis is stationary, all of the values in the vector are set to the mode of that vector.
                    switch (measurement.AxisType)
                    {
                        case 'X':
                            FillArray(measurement.BeamData.Y, FindArrayMode(measurement.BeamData.Y));
                            FillArray(measurement.BeamData.Z, FindArrayMode(measurement.BeamData.Z));
                            break;
                        case 'Y':
                            FillArray(measurement.BeamData.X, FindArrayMode(measurement.BeamData.X));
                            FillArray(measurement.BeamData.Z, FindArrayMode(measurement.BeamData.Z));
                            break;
                        case 'Z':
                            FillArray(measurement.BeamData.X, FindArrayMode(measurement.BeamData.X));
                            FillArray(measurement.BeamData.Y, FindArrayMode(measurement.BeamData.Y));
                            break;
                        case 'D':
                            FillArray(measurement.BeamData.Z, FindArrayMode(measurement.BeamData.Z));
                            break;
                    }

                    ret.Data.Add(measurement);
                }
                
                reader.Close();
            }
            return ret; 
        }
    }
}
