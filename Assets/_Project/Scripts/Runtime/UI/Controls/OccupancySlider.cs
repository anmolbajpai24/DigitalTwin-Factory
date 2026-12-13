using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    // A read-only meter: fill, optional threshold marker, colour by level.
    [UxmlElement]
    [NoAutoStaticsCleanup]
    public sealed partial class OccupancySlider : VisualElement
    {
        private static readonly CustomStyleProperty<Color> TrackProperty = new("--meter-track");
        private static readonly CustomStyleProperty<Color> GoodProperty = new("--meter-good");
        private static readonly CustomStyleProperty<Color> WarningProperty = new("--meter-warning");
        private static readonly CustomStyleProperty<Color> BadProperty = new("--meter-bad");
        private static readonly CustomStyleProperty<Color> MarkerProperty = new("--meter-marker");

        private Color track = Color.black;
        private Color good = Color.green;
        private Color warning = Color.yellow;
        private Color bad = Color.red;
        private Color marker = Color.white;
        private float fill;
        private float threshold;
        private StatusTone tone;

        public OccupancySlider()
        {
            AddToClassList("meter");
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(ReadStyle);
        }

        // 0 to 1
        [UxmlAttribute]
        public float Fill
        {
            get => fill;
            set { fill = Mathf.Clamp01(value); MarkDirtyRepaint(); }
        }

        // 0 to 1, where 0 hides the marker
        [UxmlAttribute]
        public float Threshold
        {
            get => threshold;
            set { threshold = Mathf.Clamp01(value); MarkDirtyRepaint(); }
        }

        [UxmlAttribute]
        public StatusTone Tone
        {
            get => tone;
            set { tone = value; MarkDirtyRepaint(); }
        }

        private void ReadStyle(CustomStyleResolvedEvent evt)
        {
            if (evt.customStyle.TryGetValue(TrackProperty, out Color a)) track = a;
            if (evt.customStyle.TryGetValue(GoodProperty, out Color b)) good = b;
            if (evt.customStyle.TryGetValue(WarningProperty, out Color c)) warning = c;
            if (evt.customStyle.TryGetValue(BadProperty, out Color d)) bad = d;
            if (evt.customStyle.TryGetValue(MarkerProperty, out Color e)) marker = e;
            MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext context)
        {
            Rect area = contentRect;
            if (area.width < 1f || area.height < 1f) return;

            Painter2D painter = context.painter2D;
            Capsule(painter, area, track);
            if (fill > 0f)
            {
                Color colour = tone == StatusTone.Bad ? bad : tone == StatusTone.Warning ? warning : good;
                Capsule(painter, new Rect(area.x, area.y, Mathf.Max(area.height, area.width * fill), area.height), colour);
            }

            if (threshold <= 0f) return;

            float x = area.x + area.width * threshold;
            painter.strokeColor = marker;
            painter.lineWidth = 2f;
            painter.BeginPath();
            painter.MoveTo(new Vector2(x, area.y - 3f));
            painter.LineTo(new Vector2(x, area.yMax + 3f));
            painter.Stroke();
        }

        private static void Capsule(Painter2D painter, Rect rect, Color colour)
        {
            float radius = rect.height * 0.5f;
            painter.fillColor = colour;
            painter.BeginPath();
            painter.Arc(new Vector2(rect.x + radius, rect.y + radius), radius, 90f, 270f);
            painter.Arc(new Vector2(rect.xMax - radius, rect.y + radius), radius, 270f, 450f);
            painter.ClosePath();
            painter.Fill();
        }
    }
}
