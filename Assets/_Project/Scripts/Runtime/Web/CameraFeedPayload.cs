using System;
using System.Globalization;
using UnityEngine;

namespace Kloudspot.DigitalTwin.Web
{
    // The serialized field names are the JSON keys the web page reads.
    [Serializable]
    public sealed class CameraFeedPayload
    {
        [SerializeField] private string cameraId;
        [SerializeField] private string zoneId;
        [SerializeField] private string label;
        [SerializeField] private string streamUrl;
        [SerializeField] private float pitch;
        [SerializeField] private float yaw;
        [SerializeField] private string timestamp;

        public CameraFeedPayload(string cameraId, string zoneId, string label, string streamUrl, float pitch, float yaw, DateTime utcNow)
        {
            this.cameraId = cameraId;
            this.zoneId = zoneId;
            this.label = label;
            this.streamUrl = streamUrl;
            this.pitch = pitch;
            this.yaw = yaw;
            timestamp = utcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
        }

        public string ToJson() => JsonUtility.ToJson(this);
    }
}
