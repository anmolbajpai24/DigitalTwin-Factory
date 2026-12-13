using System;
using Kloudspot.DigitalTwin.Core;
using Kloudspot.DigitalTwin.Facility;
using Kloudspot.DigitalTwin.Telemetry;
using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    public sealed class InteriorView : IDisposable
    {
        private readonly struct Row
        {
            public Row(VisualElement root)
            {
                Dot = root.Q<StatusDot>("dot");
                Meter = root.Q<OccupancySlider>("meter");
                People = root.Q<Label>("people");
                Output = root.Q<Label>("output");
            }

            public StatusDot Dot { get; }
            public OccupancySlider Meter { get; }
            public Label People { get; }
            public Label Output { get; }
        }

        private readonly AppRoot app;
        private readonly Row[] rows;
        private readonly VisualElement lightsIcon;
        private readonly Label lightsText;
        private bool? lightsShown;

        public InteriorView(VisualElement root, AppRoot app, Action close)
        {
            this.app = app;
            lightsIcon = root.Q("lights-icon");
            lightsText = root.Q<Label>("lights-text");

            rows = new Row[Enum.GetValues(typeof(ZoneId)).Length];
            for (int i = 0; i < rows.Length; i++)
            {
                var zone = (ZoneId)i;
                Button button = root.Q<Button>($"zone-row-{i + 1}");
                button.clicked += () => app.Views.ShowZone(zone);
                rows[i] = new Row(button);
            }

            root.Q<PanelHeader>("header").CloseClicked += close;
            app.Facility.Changed += Refresh;
            Refresh();
        }

        public void Dispose() => app.Facility.Changed -= Refresh;

        // The lights follow a Timeline signal, so they can change between telemetry updates.
        public void Tick()
        {
            bool on = app.LightsOn;
            if (lightsShown == on) return;

            lightsShown = on;
            lightsIcon.EnableInClassList("lights__icon--on", on);
            lightsText.text = on ? "Interior lights on" : "Interior lights off";
        }

        private void Refresh()
        {
            for (int i = 0; i < rows.Length; i++)
            {
                var zone = (ZoneId)i;
                ZoneTelemetry data = app.Facility.Snapshot.Zone(zone);
                ZoneStats stats = ZoneStats.Count(app.Zones.Get(zone), app.Facility);

                rows[i].Dot.Tone = stats.Tone(data);
                rows[i].Meter.Fill = (float)data.Occupancy / data.Capacity;
                rows[i].Meter.Tone = StatusRules.Occupancy(OccupancyRules.Level(data.Occupancy, data.Capacity));
                rows[i].People.text = $"{data.Occupancy} / {data.Capacity} people";
                rows[i].Output.text = $"{UiFormat.Whole(data.OutputPerHour)} pcs/hr";
            }
        }
    }
}
