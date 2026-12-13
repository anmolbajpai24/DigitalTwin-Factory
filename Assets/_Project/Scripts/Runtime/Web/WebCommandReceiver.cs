using Kloudspot.DigitalTwin.Core;
using Kloudspot.DigitalTwin.Facility;
using UnityEngine;

namespace Kloudspot.DigitalTwin.Web
{
    // The page calls unityInstance.SendMessage("WebBridge", "<method>", arg), so this
    // GameObject must be named WebBridge. Each method is the same call a button or key makes.
    public sealed class WebCommandReceiver : MonoBehaviour
    {
        [SerializeField] private AppRoot app;

        public void GoHome() => app.Views.GoHome();

        public void ToggleRoof() => app.Views.ToggleRoof();

        public void FocusZone(string zoneId)
        {
            if (WebCommands.TryParseZone(zoneId, out ZoneId zone)) app.Views.ShowZone(zone);
            else Debug.Log($"WebBridge.FocusZone: unknown zone '{zoneId}'");
        }

        public void OpenCamera(string cameraId)
        {
            if (WebCommands.TryFindCamera(app.CameraCatalog, cameraId, out int index)) app.Views.ShowCctv(index);
            else Debug.Log($"WebBridge.OpenCamera: unknown camera '{cameraId}'");
        }
    }
}
