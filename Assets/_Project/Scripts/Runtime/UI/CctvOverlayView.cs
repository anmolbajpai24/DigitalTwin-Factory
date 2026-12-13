using System;
using System.Globalization;
using Kloudspot.DigitalTwin.Core;
using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    // Camera label, REC dot, live clock and a note that the feed went to the web page.
    public sealed class CctvOverlayView
    {
        private const int BlinkMs = 600;

        private readonly Label camera;
        private readonly Label zone;
        private readonly Label clock;
        private readonly VisualElement recDot;
        private int shownSecond = -1;

        public CctvOverlayView(VisualElement root, AppRoot app)
        {
            camera = root.Q<Label>("cctv-camera");
            zone = root.Q<Label>("cctv-zone");
            clock = root.Q<Label>("cctv-clock");
            recDot = root.Q("rec-dot");
            root.Q<Button>("cctv-back").clicked += app.Views.Back;
            recDot.schedule.Execute(() => recDot.ToggleInClassList("rec-dot--off")).Every(BlinkMs);
        }

        public void Show(CameraInfo info)
        {
            camera.text = $"{info.ShortName}  {info.Label}";
            zone.text = info.IsInterior ? "Interior camera" : "Exterior camera";
            shownSecond = -1;
        }

        public void Tick()
        {
            DateTime now = DateTime.Now;
            if (now.Second == shownSecond) return;

            shownSecond = now.Second;
            clock.text = now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }
    }
}
