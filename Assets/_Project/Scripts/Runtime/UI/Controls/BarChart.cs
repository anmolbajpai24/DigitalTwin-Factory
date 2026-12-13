using System;
using System.Collections.Generic;
using System.Globalization;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    [UxmlElement]
    [NoAutoStaticsCleanup]
    public sealed partial class BarChart : VisualElement
    {
        private const float AxisWidth = 40f;
        private const float LabelHeight = 20f;
        private const float TopPadding = 16f;
        private const int Ticks = 5;

        private static readonly CustomStyleProperty<Color> TopProperty = new("--bar-top");
        private static readonly CustomStyleProperty<Color> BottomProperty = new("--bar-bottom");
        private static readonly CustomStyleProperty<Color> HighlightProperty = new("--bar-highlight");
        private static readonly CustomStyleProperty<Color> GridProperty = new("--chart-grid");

        private readonly List<float> values = new();
        private readonly List<string> categories = new();
        private readonly List<int> highlighted = new();
        private readonly List<Label> axisLabels = new();
        private readonly List<Label> categoryLabels = new();
        private readonly List<Label> valueLabels = new();

        private Color top = Color.cyan;
        private Color bottom = Color.blue;
        private Color highlight = Color.yellow;
        private Color grid = Color.gray;
        private int labelEvery = 1;
        private bool showValues = true;

        public BarChart()
        {
            AddToClassList("chart");
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(ReadStyle);
            RegisterCallback<GeometryChangedEvent>(_ => LayoutLabels());
        }

        [UxmlAttribute]
        public string Values
        {
            get => string.Join(",", values);
            set { ChartParsing.Numbers(value, values); Refresh(); }
        }

        [UxmlAttribute]
        public string Categories
        {
            get => string.Join(",", categories);
            set { categories.Clear(); categories.AddRange(ChartParsing.Parts(value)); Refresh(); }
        }

        [UxmlAttribute]
        public int LabelEvery
        {
            get => labelEvery;
            set { labelEvery = Math.Max(1, value); Refresh(); }
        }

        [UxmlAttribute]
        public bool ShowValues
        {
            get => showValues;
            set { showValues = value; Refresh(); }
        }

        public void SetData(IReadOnlyList<float> bars, IReadOnlyList<string> names)
        {
            values.Clear();
            values.AddRange(bars);
            categories.Clear();
            categories.AddRange(names);
            Refresh();
        }

        // Bars drawn in the highlight colour.
        public void SetHighlighted(IReadOnlyList<int> indices)
        {
            highlighted.Clear();
            highlighted.AddRange(indices);
            MarkDirtyRepaint();
        }

        private float AxisMax
        {
            get
            {
                float max = 0f;
                foreach (float value in values) max = Math.Max(max, value);
                return ChartMath.AxisMax(max, Ticks);
            }
        }

        private Rect Plot => new(AxisWidth, TopPadding,
            Math.Max(0f, contentRect.width - AxisWidth), Math.Max(0f, contentRect.height - LabelHeight - TopPadding));

        private void Refresh()
        {
            LayoutLabels();
            MarkDirtyRepaint();
        }

        private void LayoutLabels()
        {
            Rect plot = Plot;
            if (float.IsNaN(plot.width) || plot.width <= 0f) return;

            float axisMax = AxisMax;
            float step = ChartMath.NiceStep(axisMax, Ticks);
            int lines = Mathf.RoundToInt(axisMax / step) + 1;
            ChartParsing.SizePool(this, axisLabels, lines, "chart__axis-label");
            for (int i = 0; i < lines; i++)
            {
                axisLabels[i].text = (i * step).ToString("#,0.##", CultureInfo.InvariantCulture);
                axisLabels[i].style.left = 0f;
                axisLabels[i].style.top = plot.yMax - plot.height * (i * step / axisMax);
            }

            ChartParsing.SizePool(this, categoryLabels, categories.Count, "chart__category-label");
            ChartParsing.SizePool(this, valueLabels, showValues ? values.Count : 0, "chart__value-label");
            float slot = values.Count > 0 ? plot.width / values.Count : 0f;
            for (int i = 0; i < categories.Count; i++)
            {
                categoryLabels[i].text = i % labelEvery == 0 ? categories[i] : "";
                categoryLabels[i].style.left = plot.x + slot * (i + 0.5f);
                categoryLabels[i].style.top = plot.yMax + 4f;
            }

            for (int i = 0; showValues && i < values.Count; i++)
            {
                valueLabels[i].text = values[i].ToString("#,0", CultureInfo.InvariantCulture);
                valueLabels[i].style.left = plot.x + slot * (i + 0.5f);
                valueLabels[i].style.top = plot.yMax - ChartMath.BarHeight(values[i], axisMax, plot.height);
            }
        }

        private void ReadStyle(CustomStyleResolvedEvent evt)
        {
            if (evt.customStyle.TryGetValue(TopProperty, out Color a)) top = a;
            if (evt.customStyle.TryGetValue(BottomProperty, out Color b)) bottom = b;
            if (evt.customStyle.TryGetValue(HighlightProperty, out Color c)) highlight = c;
            if (evt.customStyle.TryGetValue(GridProperty, out Color d)) grid = d;
            MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext context)
        {
            Rect plot = Plot;
            if (plot.width < 1f || plot.height < 1f) return;

            Painter2D painter = context.painter2D;
            float axisMax = AxisMax;
            float step = ChartMath.NiceStep(axisMax, Ticks);

            painter.strokeColor = grid;
            painter.lineWidth = 1f;
            for (float value = 0f; value <= axisMax + step * 0.5f; value += step)
            {
                float y = plot.yMax - plot.height * (value / axisMax);
                painter.BeginPath();
                painter.MoveTo(new Vector2(plot.x, y));
                painter.LineTo(new Vector2(plot.xMax, y));
                painter.Stroke();
            }

            if (values.Count == 0) return;

            float slot = plot.width / values.Count;
            float width = slot * 0.6f;
            for (int i = 0; i < values.Count; i++)
            {
                float height = ChartMath.BarHeight(values[i], axisMax, plot.height);
                if (height <= 0f) continue;

                float left = plot.x + slot * i + (slot - width) * 0.5f;
                float barTop = plot.yMax - height;
                Color upper = highlighted.Contains(i) ? highlight : top;
                Color lower = highlighted.Contains(i) ? highlight : bottom;
                painter.fillGradient = FillGradient.MakeLinearGradient(upper, lower,
                    new Vector2(left, barTop), new Vector2(left, plot.yMax), AddressMode.Clamp);

                painter.BeginPath();
                painter.MoveTo(new Vector2(left, plot.yMax));
                painter.LineTo(new Vector2(left, barTop));
                painter.LineTo(new Vector2(left + width, barTop));
                painter.LineTo(new Vector2(left + width, plot.yMax));
                painter.ClosePath();
                painter.Fill();
            }
        }
    }
}
