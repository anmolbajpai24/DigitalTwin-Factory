using System;
using Kloudspot.DigitalTwin.Core;
using Kloudspot.DigitalTwin.Facility;
using Kloudspot.DigitalTwin.Telemetry;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    // Builds the facility tooltip, zone pins and CCTV icons, and keeps their text current.
    public sealed class MarkersView : IDisposable
    {
        private const float TooltipHeight = 10f;
        private const float PinLift = 1.5f;

        private readonly AppRoot app;
        private readonly MarkerLayer layer;
        private readonly StatusDot facilityDot;
        private readonly Label facilityStatus;
        private readonly Label facilityPeople;
        private readonly StatusDot[] pinDots;
        private readonly Label[] pinPeople;

        public MarkersView(VisualElement root, AppRoot app)
        {
            this.app = app;
            layer = new MarkerLayer(root);

            Bounds site = app.Zones.Zones[0].Bounds;
            foreach (Zone zone in app.Zones.Zones) site.Encapsulate(zone.Bounds);

            var facility = new Button(app.Views.ShowInterior) { focusable = false };
            facility.AddToClassList("tooltip-card");
            var title = new Label("Kloudspot Factory") { pickingMode = PickingMode.Ignore };
            title.AddToClassList("w-700");
            var status = new VisualElement { pickingMode = PickingMode.Ignore };
            status.AddToClassList("tooltip-card__row");
            facilityDot = new StatusDot();
            facilityStatus = new Label { pickingMode = PickingMode.Ignore };
            status.Add(facilityDot);
            status.Add(facilityStatus);
            facilityPeople = new Label { pickingMode = PickingMode.Ignore };
            var hint = new Label("Click to open") { pickingMode = PickingMode.Ignore };
            hint.AddToClassList("muted");
            facility.Add(title);
            facility.Add(status);
            facility.Add(facilityPeople);
            facility.Add(hint);
            layer.Add(facility, new Vector3(site.center.x, TooltipHeight, site.center.z), MarkerKind.Facility);

            int zoneCount = app.Zones.Zones.Count;
            pinDots = new StatusDot[zoneCount];
            pinPeople = new Label[zoneCount];
            for (int i = 0; i < zoneCount; i++)
            {
                var id = (ZoneId)i;
                Bounds bounds = app.Zones.Get(id).Bounds;
                var pin = new Button(() => app.Views.ShowZone(id)) { focusable = false };
                pin.AddToClassList("zone-pin");
                pinDots[i] = new StatusDot();
                var name = new Label(id.ToString()) { pickingMode = PickingMode.Ignore };
                name.AddToClassList("w-600");
                pinPeople[i] = new Label { pickingMode = PickingMode.Ignore };
                pinPeople[i].AddToClassList("muted");
                pin.Add(pinDots[i]);
                pin.Add(name);
                pin.Add(pinPeople[i]);
                layer.Add(pin, new Vector3(bounds.center.x, bounds.max.y + PinLift, bounds.center.z), MarkerKind.ZonePin);
            }

            foreach (CameraInfo camera in app.CameraCatalog)
            {
                int index = camera.Index;
                var icon = new Button(() => app.Views.ShowCctv(index)) { focusable = false };
                icon.AddToClassList("cctv-icon");
                icon.Add(new IconElement { Icon = "cctv" });
                icon.Add(new Label(camera.ShortName) { pickingMode = PickingMode.Ignore });
                layer.Add(icon, camera.Position, camera.IsInterior ? MarkerKind.InteriorCamera : MarkerKind.ExteriorCamera);
            }

            app.Facility.Changed += Refresh;
            Refresh();
        }

        public void Dispose() => app.Facility.Changed -= Refresh;

        public void SetView(ViewState state)
        {
            MarkerKind kinds = state switch
            {
                ViewState.Overview => MarkerKind.Facility | MarkerKind.ExteriorCamera,
                ViewState.Interior => MarkerKind.ZonePin | MarkerKind.InteriorCamera,
                ViewState.Zone => MarkerKind.InteriorCamera,
                _ => MarkerKind.None
            };
            layer.SetVisible(kinds);
        }

        public void Update(UnityEngine.Camera camera) => layer.Update(camera);

        public void SetObstacles(VisualElement[] panels) => layer.SetObstacles(panels);

        private void Refresh()
        {
            TelemetrySnapshot data = app.Facility.Snapshot;
            bool alerts = data.ActiveAlerts > 0;
            facilityDot.Tone = alerts ? StatusTone.Warning : StatusTone.Good;
            facilityStatus.text = alerts ? $"{data.ActiveAlerts} active alerts" : "All clear";
            facilityPeople.text = $"{data.SiteOccupancy} people on site";

            for (int i = 0; i < pinDots.Length; i++)
            {
                var zone = (ZoneId)i;
                ZoneTelemetry zoneData = data.Zone(zone);
                pinDots[i].Tone = ZoneStats.Count(app.Zones.Get(zone), app.Facility).Tone(zoneData);
                pinPeople[i].text = $"{zoneData.Occupancy} people";
            }
        }
    }
}
