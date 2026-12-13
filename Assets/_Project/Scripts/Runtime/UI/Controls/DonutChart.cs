using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    // The statics are read-only style property names, nothing to reset between Play sessions.
    [UxmlElement]
    [NoAutoStaticsCleanup]
    public sealed partial class DonutChart : VisualElement
    {
        private static readonly CustomStyleProperty<Color>[] SegmentProperties =
        {
            new("--segment-0"), new("--segment-1"), new("--segment-2"), new("--segment-3")
        };

        private static readonly CustomStyleProperty<float> ThicknessProperty = new("--ring-thickness");

        private readonly List<float> values = new();
        private readonly Color[] colors = { Color.green, Color.yellow, Color.red, Color.gray };
        private readonly Label centreValue = new();
        private readonly Label centreCaption = new();
        private float thickness = 16f;

        public DonutChart()
        {
            AddToClassList("donut");
            centreValue.AddToClassList("donut__value");
            centreValue.AddToClassList("w-700");
            centreCaption.AddToClassList("donut__caption");
            Add(centreValue);
            Add(centreCaption);

            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(ReadStyle);
        }

        [UxmlAttribute]
        public string Values
        {
            get => string.Join(",", values);
            set { ChartParsing.Numbers(value, values); MarkDirtyRepaint(); }
        }

        [UxmlAttribute]
        public string CentreValue
        {
            get => centreValue.text;
            set => centreValue.text = value;
        }

        [UxmlAttribute]
        public string CentreCaption
        {
            get => centreCaption.text;
            set => centreCaption.text = value;
        }

        public void SetValues(params float[] segments)
        {
            values.Clear();
            values.AddRange(segments);
            MarkDirtyRepaint();
        }

        private void ReadStyle(CustomStyleResolvedEvent evt)
        {
            for (int i = 0; i < colors.Length; i++)
            {
                if (evt.customStyle.TryGetValue(SegmentProperties[i], out Color color)) colors[i] = color;
            }

            if (evt.customStyle.TryGetValue(ThicknessProperty, out float width)) thickness = width;
            MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext context)
        {
            Rect area = contentRect;
            float radius = (Mathf.Min(area.width, area.height) - thickness) * 0.5f;
            if (radius <= 0f) return;

            Painter2D painter = context.painter2D;
            painter.lineWidth = thickness;
            painter.lineCap = LineCap.Butt;

            float[] sweeps = ChartMath.SliceSweeps(values);
            float start = -90f;
            for (int i = 0; i < sweeps.Length; i++)
            {
                if (sweeps[i] <= 0f) continue;

                painter.strokeColor = colors[i % colors.Length];
                painter.BeginPath();
                painter.Arc(area.center, radius, start, start + sweeps[i]);
                painter.Stroke();
                start += sweeps[i];
            }
        }
    }
}
