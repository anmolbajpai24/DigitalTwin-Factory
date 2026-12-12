using UnityEngine;

namespace Kloudspot.DigitalTwin.Camera
{
    public sealed class CctvCameraPoint : MonoBehaviour
    {
        [SerializeField] private string cameraId;
        [SerializeField] private string label;
        [SerializeField] private string zoneId;
        [SerializeField] private string streamUrl;
        [SerializeField] private ZoneCameraAngle angle;

        public string CameraId => cameraId;
        public string Label => label;
        public string ZoneId => zoneId;
        public string StreamUrl => streamUrl;
        public ZoneCameraAngle Angle => angle;
    }
}
