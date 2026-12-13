using System;
using System.Collections.Generic;
using System.Globalization;

namespace Kloudspot.DigitalTwin.UI
{
    public static class TimeSeries
    {
        // Labels for evenly spaced points that end at the current step, oldest first.
        public static string[] ClockLabels(DateTime now, int count, int stepMinutes)
        {
            DateTime end = now.Date.AddHours(now.Hour).AddMinutes(now.Minute / stepMinutes * stepMinutes);
            var labels = new string[count];
            for (int i = 0; i < count; i++)
            {
                labels[i] = end.AddMinutes((i - count + 1) * stepMinutes).ToString("HH:mm", CultureInfo.InvariantCulture);
            }

            return labels;
        }

        public static float[] Latest(IReadOnlyList<float> history, int count)
        {
            count = Math.Min(count, history.Count);
            var latest = new float[count];
            for (int i = 0; i < count; i++) latest[i] = history[history.Count - count + i];
            return latest;
        }

        // "10:00-11:00", or two ranges when the day has two equal peaks.
        public static string PeakText(IReadOnlyList<int> hourly, int firstHour, List<int> peakIndices)
        {
            peakIndices.Clear();
            int best = 0;
            foreach (int value in hourly) best = Math.Max(best, value);

            string text = "";
            for (int i = 0; i < hourly.Count; i++)
            {
                if (hourly[i] != best) continue;
                peakIndices.Add(i);
                if (text.Length > 0) text += ", ";
                text += string.Format(CultureInfo.InvariantCulture, "{0:00}:00-{1:00}:00", firstHour + i, firstHour + i + 1);
            }

            return text;
        }
    }
}
