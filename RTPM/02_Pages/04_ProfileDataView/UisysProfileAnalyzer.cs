using System;
using System.Collections.Generic;

namespace RTPM.RunProfile
{
    internal sealed class UisysChannelResult
    {
        internal readonly double[] Values = new double[6];
        internal readonly double[] Slopes = new double[6];
        internal readonly double[] Durations = new double[6];
        internal readonly int[,] Indices = new int[6, 2];
        internal readonly bool[] Valid = new bool[6];

        internal UisysChannelResult()
        {
            for (int section = 0; section < 6; section++)
                Indices[section, 0] = Indices[section, 1] = -1;
        }
    }

    // UISYS/UI301A6V measurement rules. Other profiler analysis remains separate.
    internal static class UisysProfileAnalyzer
    {
        internal static UisysChannelResult Analyze(IList<double> values, double samplingTime,
            double[,] limits, bool ramp3Peak, bool ramp3Soak, bool coolPeak,
            int ramp1Window, int ramp3Window, int coolWindow)
        {
            var result = new UisysChannelResult();
            if (values == null || values.Count < 2 || samplingTime <= 0 ||
                double.IsNaN(samplingTime) || double.IsInfinity(samplingTime)) return result;
            if (limits == null || limits.GetLength(0) < 6 || limits.GetLength(1) < 2)
                throw new ArgumentException("Six temperature ranges are required.", "limits");

            double peak = double.NegativeInfinity;
            int lastPeak = -1;
            for (int i = 0; i < values.Count; i++)
            {
                if (double.IsNaN(values[i]) || double.IsInfinity(values[i])) return result;
                if (values[i] >= peak) { peak = values[i]; lastPeak = i; }
            }

            SetRange(result, values, samplingTime, 0,
                First(values, 0, lastPeak, limits[0, 0], true, true),
                First(values, 0, lastPeak, limits[0, 1], true, true));
            SetRange(result, values, samplingTime, 1,
                First(values, 0, lastPeak, limits[1, 0], true, false),
                First(values, 0, lastPeak, limits[1, 1], true, false));

            int ramp3End = ramp3Soak ? First(values, 0, lastPeak, limits[3, 0], true, true) :
                ramp3Peak ? lastPeak : First(values, 0, lastPeak, limits[2, 1], true, true);
            SetRange(result, values, samplingTime, 2,
                First(values, 0, lastPeak, limits[2, 0], true, true), ramp3End);

            int aboveCount = 0;
            for (int i = 0; i < values.Count; i++)
            {
                if (values[i] < limits[3, 0]) continue;
                if (aboveCount == 0) result.Indices[3, 0] = i;
                result.Indices[3, 1] = i;
                aboveCount++;
            }
            result.Durations[3] = result.Values[3] = aboveCount * samplingTime;
            result.Valid[3] = true;
            if (aboveCount > 1)
            {
                int first = result.Indices[3, 0], last = result.Indices[3, 1];
                result.Slopes[3] = (values[last] - values[first]) / ((last - first) * samplingTime);
            }
            result.Indices[4, 0] = result.Indices[4, 1] = lastPeak;
            result.Values[4] = peak;
            result.Valid[4] = true;

            int coolStart = coolPeak ? lastPeak : First(values, lastPeak, values.Count - 1, limits[5, 0], false, true);
            int coolEnd = coolStart < 0 ? -1 : First(values, coolStart, values.Count - 1, limits[5, 1], false, true);
            // A recorded curve can end before reaching the cooling limit.
            if (coolStart >= 0 && coolEnd < 0) coolEnd = values.Count - 1;
            SetRange(result, values, samplingTime, 5, coolStart, coolEnd);

            int[] slopeSections = { 0, 2, 5 };
            int[] windows = { ramp1Window, ramp3Window, coolWindow };
            for (int i = 0; i < slopeSections.Length; i++)
            {
                int section = slopeSections[i];
                if (!result.Valid[section]) continue;
                if (result.Durations[section] <= 0) { result.Valid[section] = false; continue; }
                result.Values[section] = result.Slopes[section] = DivSlope(values,
                    result.Indices[section, 0], result.Indices[section, 1], samplingTime,
                    windows[i], section == 5);
            }
            return result;
        }

        private static int First(IList<double> values, int start, int stop, double limit, bool rising, bool strict)
        {
            for (int i = start; i <= stop; i++)
                if (rising ? (strict ? values[i] > limit : values[i] >= limit) :
                    (strict ? values[i] < limit : values[i] <= limit)) return i;
            return -1;
        }

        private static void SetRange(UisysChannelResult result, IList<double> values,
            double samplingTime, int section, int start, int stop)
        {
            if (start < 0 || stop < start) return;
            result.Indices[section, 0] = start;
            result.Indices[section, 1] = stop;
            result.Durations[section] = (stop - start) * samplingTime;
            result.Slopes[section] = stop == start ? 0 :
                (values[stop] - values[start]) / result.Durations[section];
            result.Values[section] = result.Durations[section];
            result.Valid[section] = true;
        }

        private static double DivSlope(IList<double> values, int start, int stop,
            double samplingTime, int windowSeconds, bool cooling)
        {
            double requestedIntervals = Math.Ceiling(windowSeconds / samplingTime - 1e-12);
            int span = stop - start;
            if (windowSeconds <= 0 || requestedIntervals > span)
                return (values[stop] - values[start]) / (span * samplingTime);
            int intervals = Math.Max(1, (int)requestedIntervals);
            double slope = cooling ? double.PositiveInfinity : double.NegativeInfinity;
            // A window contains intervals+1 endpoints; adjacent windows share one endpoint.
            for (int i = start; i <= stop - intervals; i += intervals)
            {
                double value = (values[i + intervals] - values[i]) / (intervals * samplingTime);
                slope = cooling ? Math.Min(slope, value) : Math.Max(slope, value);
            }
            return slope;
        }
    }
}
