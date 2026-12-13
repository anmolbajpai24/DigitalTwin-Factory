using System;
using System.Collections.Generic;
using System.Linq;
using Kloudspot.DigitalTwin.Camera;
using Kloudspot.DigitalTwin.Facility;
using Kloudspot.DigitalTwin.Telemetry;
using Kloudspot.DigitalTwin.Weather;
using Kloudspot.DigitalTwin.Web;
using UnityEngine;

namespace Kloudspot.DigitalTwin.Core
{
    // The one place that wires systems together. Nothing else needs to know about both ends.
    public sealed class AppRoot : MonoBehaviour
    {
        [SerializeField] private RoofController roof;
        [SerializeField] private CameraDirector cameras;
        [SerializeField] private ZoneRegistry zones;
        [SerializeField] private MachineStatusPresenter machineStatus;
        [SerializeField] private OpenMeteoWeatherService weather;
        [SerializeField] private float telemetryInterval = 2f;

        private SimulatedTelemetrySource telemetry;
        private CameraInfo[] cameraCatalog;

        public ViewStateMachine Views { get; } = new();
        public CameraDirector Cameras => cameras;
        public FacilityModel Facility { get; private set; }
        public IWeatherService Weather => weather;
        public ZoneRegistry Zones => zones;
        public IReadOnlyList<CameraInfo> CameraCatalog => cameraCatalog;
        public WebBridge Web { get; } = new();
        public bool LightsOn => roof.LightsOn;

        private void Awake()
        {
            telemetry = new SimulatedTelemetrySource(zones.Machines.Select(machine => machine.name));
            Facility = new FacilityModel(telemetry);
            cameraCatalog = cameras.CctvPoints
                .Select((point, i) => new CameraInfo(i, point.CameraId, point.Label, point.ZoneId, point.Angle.Pivot))
                .ToArray();
        }

        private void OnEnable()
        {
            Views.Changed += HandleViewChanged;
            InvokeRepeating(nameof(TickTelemetry), telemetryInterval, telemetryInterval);
        }

        private void Start() => machineStatus.Bind(Facility, zones.Machines);

        private void OnDisable()
        {
            Views.Changed -= HandleViewChanged;
            CancelInvoke();
        }

        private void OnDestroy() => Facility?.Dispose();

        public void SetPointerBlocker(Func<Vector2, bool> isOverUi) => cameras.SetPointerBlocker(isOverUi);

        private void TickTelemetry() => telemetry.Tick();

        private void HandleViewChanged(ViewChange change)
        {
            if (Views.IsRoofOpen) roof.Open();
            else roof.Close();

            cameras.Show(change);

            if (change.Current == ViewState.Cctv) RaiseCameraFeed(change.CctvIndex);
        }

        // UI icons go through Views.ShowCctv too, so a click raises the same event as the C key.
        // The page sees the same id the twin shows (CAM-05), not the scene object's id.
        private void RaiseCameraFeed(int index)
        {
            CctvCameraPoint point = cameras.CctvPoints[index];
            Web.RaiseCameraFeedClick(new CameraFeedPayload(cameraCatalog[index].ShortName, point.ZoneId, point.Label, point.StreamUrl,
                point.Angle.Pitch, point.Angle.Yaw, DateTime.UtcNow));
        }
    }
}
