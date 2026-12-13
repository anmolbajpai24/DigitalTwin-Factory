using Kloudspot.DigitalTwin.Facility;
using UnityEngine;

namespace Kloudspot.DigitalTwin.Core
{
    // What the UI may know about a CCTV camera, without touching the scene object.
    public readonly struct CameraInfo
    {
        public CameraInfo(int index, string cameraId, string label, string zoneKey, Vector3 position)
        {
            Index = index;
            CameraId = cameraId;
            Label = label;
            ZoneKey = zoneKey;
            Position = position;
        }

        public int Index { get; }
        public string CameraId { get; }
        public string Label { get; }
        public string ZoneKey { get; }
        public Vector3 Position { get; }

        public string ShortName => $"CAM-{Index + 1:00}";

        // Exterior mounts (gate, dock) have a zone key that is not one of the four zones.
        public bool TryGetZone(out ZoneId zone) => System.Enum.TryParse(ZoneKey, true, out zone);

        public bool IsInterior => TryGetZone(out _);
    }
}
