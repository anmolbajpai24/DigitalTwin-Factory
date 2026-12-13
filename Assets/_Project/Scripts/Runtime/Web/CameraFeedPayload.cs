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
        // Doubles, so JsonUtility writes 35.3 and not the float's 35.29999923706055
        [SerializeField] private double pitch;
        [SerializeField] private double yaw;
        [SerializeField] private string timestamp;

        public CameraFeedPayload(string cameraId, string zoneId, string label, string streamUrl, float pitch, float yaw, DateTime utcNow)
        {
            this.cameraId = cameraId;
            this.zoneId = zoneId;
            this.label = label;
            this.streamUrl = streamUrl;
            this.pitch = Math.Round(pitch, 1);
            this.yaw = Math.Round(yaw, 1);
            timestamp = utcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
        }

        public string ToJson() => JsonUtility.ToJson(this);
    }
}
