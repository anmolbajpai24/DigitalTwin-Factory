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
        private struct Entry
        {
            public VisualElement Element;
            public Vector3 World;
            public MarkerKind Kind;
            public bool Shown;
        }

        private readonly VisualElement layer;
        private readonly List<Entry> entries = new();
        private MarkerKind visible;

        public MarkerLayer(VisualElement layer) => this.layer = layer;

        public void Add(VisualElement content, Vector3 world, MarkerKind kind)
        {
            // The outer element is moved with translate. The inner one is shifted so its bottom centre sits on the point.
            var holder = new VisualElement { pickingMode = PickingMode.Ignore };
            holder.AddToClassList("marker");
            content.AddToClassList("marker__body");
            holder.Add(content);
            holder.style.display = DisplayStyle.None;
            layer.Add(holder);
            entries.Add(new Entry { Element = holder, World = world, Kind = kind });
        }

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
                bool inFront = (entry.Kind & visible) != 0 && Vector3.Dot(forward, entry.World - origin) > 0.1f;
                if (inFront != entry.Shown)
                {
                    entry.Element.style.display = inFront ? DisplayStyle.Flex : DisplayStyle.None;
                    entry.Shown = inFront;
                    entries[i] = entry;
                }

                if (!inFront) continue;

                Vector2 position = RuntimePanelUtils.CameraTransformWorldToPanel(layer.panel, entry.World, camera);
                entry.Element.style.translate = new Translate(position.x, position.y);
            }
        }
    }
}
