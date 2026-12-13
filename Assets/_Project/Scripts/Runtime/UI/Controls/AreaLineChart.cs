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
    public sealed partial class AreaLineChart : VisualElement
    {
        private const float AxisWidth = 40f;
        private const float LabelHeight = 20f;
        private const float Inset = 14f;
        private const int Ticks = 5;
        private const int MaxMarkers = 16;

        private static readonly CustomStyleProperty<Color> LineProperty = new("--line-color");
        private static readonly CustomStyleProperty<Color> FillTopProperty = new("--fill-top");
        private static readonly CustomStyleProperty<Color> FillBottomProperty = new("--fill-bottom");
        private static readonly CustomStyleProperty<Color> PointProperty = new("--point-color");
        private static readonly CustomStyleProperty<Color> GridProperty = new("--chart-grid");

        private readonly List<float> values = new();
        private readonly List<string> categories = new();
        private readonly List<Label> axisLabels = new();
        private readonly List<Label> categoryLabels = new();
        private readonly List<Vector2> points = new();
        private readonly Gradient areaGradient = new();

        private Color line = Color.cyan;
        private Color fillTop = new(0f, 0.5f, 1f, 0.4f);
        private Color fillBottom = new(0f, 0.5f, 1f, 0.05f);
        private Color point = Color.white;
        private Color grid = Color.gray;
        private bool sparkline;
        private int labelEvery = 1;

        public AreaLineChart()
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

        // A bare curve with no axes, grid or point markers.
        [UxmlAttribute]
        public bool Sparkline
        {
            get => sparkline;
            set { sparkline = value; Refresh(); }
        }

        // Labels are counted back from the newest point, so the latest one is always shown.
        [UxmlAttribute]
        public int LabelEvery
        {
            get => labelEvery;
            set { labelEvery = Math.Max(1, value); Refresh(); }
        }

        public void SetData(IReadOnlyList<float> series, IReadOnlyList<string> names = null)
        {
            values.Clear();
            values.AddRange(series);
            categories.Clear();
            if (names != null) categories.AddRange(names);
            Refresh();
        }

        private Rect Plot => sparkline
            ? new Rect(1f, 2f, Math.Max(0f, contentRect.width - 2f), Math.Max(0f, contentRect.height - 4f))
            : new Rect(AxisWidth, 6f, Math.Max(0f, contentRect.width - AxisWidth - Inset),
                Math.Max(0f, contentRect.height - LabelHeight - 6f));

        // Axis charts start at zero. A sparkline shows shape, so it spans its own range.
        private void Range(out float min, out float max)
        {
            min = float.MaxValue;
            max = float.MinValue;
            foreach (float value in values)
            {
                min = Math.Min(min, value);
                max = Math.Max(max, value);
            }

            if (values.Count == 0) min = max = 0f;
            if (sparkline)
            {
                if (max - min < 0.001f) max = min + 1f;
                return;
            }

            min = 0f;
            max = ChartMath.AxisMax(max, Ticks);
        }

        private void Refresh()
        {
            LayoutLabels();
            MarkDirtyRepaint();
        }

        private void LayoutLabels()
        {
            Rect plot = Plot;
            if (float.IsNaN(plot.width) || plot.width <= 0f) return;

            Range(out _, out float max);
            float step = ChartMath.NiceStep(max, Ticks);
            int lines = sparkline ? 0 : Mathf.RoundToInt(max / step) + 1;
            ChartParsing.SizePool(this, axisLabels, lines, "chart__axis-label");
            for (int i = 0; i < lines; i++)
            {
                axisLabels[i].text = (i * step).ToString("#,0.##", CultureInfo.InvariantCulture);
                axisLabels[i].style.left = 0f;
                axisLabels[i].style.top = plot.yMax - plot.height * (i * step / max);
            }

            ChartParsing.SizePool(this, categoryLabels, sparkline ? 0 : categories.Count, "chart__category-label");
            for (int i = 0; !sparkline && i < categories.Count; i++)
            {
                bool labelled = (categories.Count - 1 - i) % labelEvery == 0;
                categoryLabels[i].text = labelled ? categories[i] : "";
                categoryLabels[i].style.left = X(plot, i, categories.Count);
                categoryLabels[i].style.top = plot.yMax + 4f;
            }
        }

        private static float X(Rect plot, int index, int count) =>
            count < 2 ? plot.center.x : plot.x + plot.width * index / (count - 1);

        private void ReadStyle(CustomStyleResolvedEvent evt)
        {
            if (evt.customStyle.TryGetValue(LineProperty, out Color a)) line = a;
            if (evt.customStyle.TryGetValue(FillTopProperty, out Color b)) fillTop = b;
            if (evt.customStyle.TryGetValue(FillBottomProperty, out Color c)) fillBottom = c;
            if (evt.customStyle.TryGetValue(PointProperty, out Color d)) point = d;
            if (evt.customStyle.TryGetValue(GridProperty, out Color e)) grid = e;

            // Built by hand: the two-colour FillGradient overload drops alpha
            areaGradient.SetKeys(
                new[] { new GradientColorKey(fillTop, 0f), new GradientColorKey(fillBottom, 1f) },
                new[] { new GradientAlphaKey(fillTop.a, 0f), new GradientAlphaKey(fillBottom.a, 1f) });
            MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext context)
        {
            Rect plot = Plot;
            if (plot.width < 1f || plot.height < 1f) return;

            Painter2D painter = context.painter2D;
            Range(out float min, out float max);
            if (!sparkline) DrawGrid(painter, plot, max);
            if (values.Count < 2) return;

            points.Clear();
            for (int i = 0; i < values.Count; i++)
            {
                float height = plot.height * Mathf.Clamp01((values[i] - min) / (max - min));
                points.Add(new Vector2(X(plot, i, values.Count), plot.yMax - height));
            }

            painter.fillGradient = FillGradient.MakeLinearGradient(areaGradient,
                new Vector2(plot.x, plot.y), new Vector2(plot.x, plot.yMax), AddressMode.Clamp);
            painter.BeginPath();
            painter.MoveTo(new Vector2(points[0].x, plot.yMax));
            painter.LineTo(points[0]);
            Trace(painter);
            painter.LineTo(new Vector2(points[^1].x, plot.yMax));
            painter.ClosePath();
            painter.Fill();

            painter.strokeColor = line;
            painter.lineWidth = 2f;
            painter.lineJoin = LineJoin.Round;
            painter.BeginPath();
            painter.MoveTo(points[0]);
            Trace(painter);
            painter.Stroke();

            // Long series would turn into a row of touching dots
            if (sparkline || points.Count > MaxMarkers) return;

            painter.fillColor = point;
            foreach (Vector2 position in points)
            {
                painter.BeginPath();
                painter.Arc(position, 3.5f, 0f, 360f);
                painter.Fill();
                painter.Stroke();
            }
        }

        // Straight segments on charts you read values from, a soft curve on the sparkline.
        private void Trace(Painter2D painter)
        {
            for (int i = 1; i < points.Count; i++)
            {
                if (!sparkline)
                {
                    painter.LineTo(points[i]);
                    continue;
                }

                float half = (points[i].x - points[i - 1].x) * 0.5f;
                painter.BezierCurveTo(points[i - 1] + new Vector2(half, 0f), points[i] - new Vector2(half, 0f), points[i]);
            }
        }

        private void DrawGrid(Painter2D painter, Rect plot, float max)
        {
            painter.strokeColor = grid;
            painter.lineWidth = 1f;
            float step = ChartMath.NiceStep(max, Ticks);
            for (float value = 0f; value <= max + step * 0.5f; value += step)
            {
                float y = plot.yMax - plot.height * (value / max);
                painter.BeginPath();
                painter.MoveTo(new Vector2(plot.x, y));
                painter.LineTo(new Vector2(plot.xMax, y));
                painter.Stroke();
            }

            for (int i = 0; i < values.Count; i++)
            {
                if ((values.Count - 1 - i) % labelEvery != 0) continue;

                float x = X(plot, i, values.Count);
                painter.BeginPath();
                painter.MoveTo(new Vector2(x, plot.y));
                painter.LineTo(new Vector2(x, plot.yMax));
                painter.Stroke();
            }
        }
    }
}
