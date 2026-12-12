using System;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#else
using UnityEngine;
#endif

namespace Kloudspot.DigitalTwin.Web
{
    public sealed class WebBridge
    {
        public const string CameraFeedClickEvent = "ON_CameraFeed_CLICK";

        public event Action<string, string> EventRaised;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void KloudspotDispatchEvent(string eventName, string json);
#endif

        public void RaiseCameraFeedClick(CameraFeedPayload payload)
        {
            string json = payload.ToJson();
#if UNITY_WEBGL && !UNITY_EDITOR
            KloudspotDispatchEvent(CameraFeedClickEvent, json);
#else
            Debug.Log($"{CameraFeedClickEvent} {json}");
#endif
            EventRaised?.Invoke(CameraFeedClickEvent, json);
        }
    }
}
