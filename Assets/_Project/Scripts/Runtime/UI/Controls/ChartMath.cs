using System;
using System.Collections.Generic;

namespace Kloudspot.DigitalTwin.UI
{
    public static class ChartMath
    {
        // Degrees per slice. They add up to 360, or are all zero when there is nothing to show.
        public static float[] SliceSweeps(IReadOnlyList<float> values)
        {
            var sweeps = new float[values.Count];
            float total = 0f;
            for (int i = 0; i < values.Count; i++) total += Math.Max(0f, values[i]);
            if (total <= 0f) return sweeps;

            for (int i = 0; i < values.Count; i++) sweeps[i] = Math.Max(0f, values[i]) / total * 360f;
            return sweeps;
        }

        // Smallest step from the 1, 2, 2.5, 5 series that covers the range in the wanted number of ticks.
        public static float NiceStep(float range, int ticks)
        {
            if (range <= 0f || ticks <= 0) return 1f;

            double raw = range / ticks;
            double magnitude = Math.Pow(10, Math.Floor(Math.Log10(raw)));
            double fraction = raw / magnitude;
            double nice = fraction <= 1.0001 ? 1 : fraction <= 2.0001 ? 2 : fraction <= 2.5001 ? 2.5 : fraction <= 5.0001 ? 5 : 10;
            return (float)(nice * magnitude);
        }

        public static float AxisMax(float dataMax, int ticks)
        {
            float step = NiceStep(dataMax, ticks);
            return Math.Max(step, (float)Math.Ceiling(dataMax / step - 0.0001f) * step);
        }

        public static float BarHeight(float value, float axisMax, float plotHeight)
        {
            if (axisMax <= 0f) return 0f;
            return Math.Clamp(value / axisMax, 0f, 1f) * plotHeight;
        }
    }
}
