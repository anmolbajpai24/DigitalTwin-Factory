using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    [Flags]
    public enum MarkerKind
    {
        None = 0,
        Facility = 1,
        ZonePin = 2,
        InteriorCamera = 4,
        ExteriorCamera = 8
    }

    // Pins UI elements to world points. Elements are created once and only moved afterwards.
    public sealed class MarkerLayer
    {
        private const float Gap = 4f;
        private const int NudgePasses = 3;

        private struct Entry
        {
            public VisualElement Holder;
            public VisualElement Body;
            public Vector3 World;
            public MarkerKind Kind;
            public bool Shown;
        }

        private readonly VisualElement layer;
        private readonly List<Entry> entries = new();
        private VisualElement[] obstacles = Array.Empty<VisualElement>();
        private MarkerKind visible;

        // Per-frame scratch, sized when markers are added so Update never allocates
        private Vector2[] anchors = Array.Empty<Vector2>();
        private Rect[] rects = Array.Empty<Rect>();
        private bool[] wanted = Array.Empty<bool>();

        public MarkerLayer(VisualElement layer) => this.layer = layer;

        public void Add(VisualElement content, Vector3 world, MarkerKind kind)
        {
            // The holder is moved with translate. The body is shifted so its bottom centre sits on the point.
            var holder = new VisualElement { pickingMode = PickingMode.Ignore };
            holder.AddToClassList("marker");
            content.AddToClassList("marker__body");
            holder.Add(content);
            // Visibility, not display, so hidden markers keep their measured size
            holder.style.visibility = Visibility.Hidden;
            layer.Add(holder);
            entries.Add(new Entry { Holder = holder, Body = content, World = world, Kind = kind });

            Array.Resize(ref anchors, entries.Count);
            Array.Resize(ref rects, entries.Count);
            Array.Resize(ref wanted, entries.Count);
        }

        // Panels that markers must not draw over.
        public void SetObstacles(VisualElement[] panels) => obstacles = panels;

        public void SetVisible(MarkerKind kinds) => visible = kinds;

        // Call after the camera has moved for the frame.
        public void Update(UnityEngine.Camera camera)
        {
            if (camera == null || layer.panel == null) return;

            Transform view = camera.transform;
            Vector3 forward = view.forward;
            Vector3 origin = view.position;

            for (int i = 0; i < entries.Count; i++)
            {
                Entry entry = entries[i];
                wanted[i] = (entry.Kind & visible) != 0 && Vector3.Dot(forward, entry.World - origin) > 0.1f;
                if (!wanted[i]) continue;

                anchors[i] = RuntimePanelUtils.CameraTransformWorldToPanel(layer.panel, entry.World, camera);
                Rect size = entry.Body.layout;
                float width = float.IsNaN(size.width) ? 0f : size.width;
                float height = float.IsNaN(size.height) ? 0f : size.height;
                rects[i] = new Rect(anchors[i].x - width * 0.5f, anchors[i].y - height, width, height);
            }

            Separate();

            for (int i = 0; i < entries.Count; i++)
            {
                bool show = wanted[i] && !OverlapsObstacle(rects[i]);
                Entry entry = entries[i];
                if (show != entry.Shown)
                {
                    entry.Holder.style.visibility = show ? Visibility.Visible : Visibility.Hidden;
                    entry.Shown = show;
                    entries[i] = entry;
                }

                if (!show) continue;

                // The body hangs above the holder's point, so the holder goes where the body's bottom edge should be
                entry.Holder.style.translate = new Translate(anchors[i].x, rects[i].yMax);
            }
        }

        // Earlier markers keep their place; later ones that overlap are lifted above them.
        private void Separate()
        {
            for (int pass = 0; pass < NudgePasses; pass++)
            {
                bool moved = false;
                for (int i = 1; i < entries.Count; i++)
                {
                    if (!wanted[i]) continue;

                    for (int j = 0; j < i; j++)
                    {
                        if (!wanted[j] || !rects[i].Overlaps(rects[j])) continue;

                        rects[i].y = rects[j].yMin - Gap - rects[i].height;
                        moved = true;
                    }
                }

                if (!moved) return;
            }
        }

        private bool OverlapsObstacle(Rect rect)
        {
            foreach (VisualElement panel in obstacles)
            {
                if (panel.resolvedStyle.display == DisplayStyle.None || panel.resolvedStyle.opacity < 0.05f) continue;
                if (panel.worldBound.Overlaps(rect)) return true;
            }

            return false;
        }
    }
}
