using Kloudspot.DigitalTwin.Facility;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Kloudspot.DigitalTwin.Core
{
    [RequireComponent(typeof(AppRoot))]
    public sealed class KeyboardShortcuts : MonoBehaviour
    {
        private AppRoot app;

        private void Awake() => app = GetComponent<AppRoot>();

        private void Update()
        {
            Keyboard keys = Keyboard.current;
            if (keys == null) return;

            ViewStateMachine views = app.Views;
            if (keys.hKey.wasPressedThisFrame) views.GoHome();
            else if (keys.rKey.wasPressedThisFrame) views.ToggleRoof();
            else if (keys.digit1Key.wasPressedThisFrame) views.ShowZone(ZoneId.Assembly);
            else if (keys.digit2Key.wasPressedThisFrame) views.ShowZone(ZoneId.Packaging);
            else if (keys.digit3Key.wasPressedThisFrame) views.ShowZone(ZoneId.Inspection);
            else if (keys.digit4Key.wasPressedThisFrame) views.ShowZone(ZoneId.Storage);
            else if (keys.cKey.wasPressedThisFrame) views.CycleCctv(app.Cameras.CctvPoints.Count);
            else if (keys.escapeKey.wasPressedThisFrame) views.Back();
        }
    }
}
