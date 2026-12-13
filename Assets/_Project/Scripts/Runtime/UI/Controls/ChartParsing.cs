using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    // Shared by the charts: comma separated sample data for UI Builder, and a label pool.
    internal static class ChartParsing
    {
        public static void Numbers(string text, List<float> into)
        {
            into.Clear();
            foreach (string part in Parts(text))
            {
                if (float.TryParse(part, NumberStyles.Float, CultureInfo.InvariantCulture, out float number)) into.Add(number);
            }
        }

        public static string[] Parts(string text) =>
            string.IsNullOrWhiteSpace(text) ? Array.Empty<string>() : text.Split(',');

        // Reuses labels and only creates more when the data grows.
        public static void SizePool(VisualElement parent, List<Label> pool, int count, string className)
        {
            while (pool.Count < count)
            {
                var label = new Label { pickingMode = PickingMode.Ignore };
                label.AddToClassList(className);
                pool.Add(label);
                parent.Add(label);
            }

            for (int i = 0; i < pool.Count; i++) pool[i].EnableInClassList("hidden", i >= count);
        }
    }
}
