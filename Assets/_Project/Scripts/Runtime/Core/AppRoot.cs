using Kloudspot.DigitalTwin.Camera;
using Kloudspot.DigitalTwin.Facility;
using UnityEngine;

namespace Kloudspot.DigitalTwin.Core
{
    // The one place that wires systems together. Nothing else needs to know about both ends.
    public sealed class AppRoot : MonoBehaviour
    {
        [SerializeField] private RoofController roof;
        [SerializeField] private CameraDirector cameras;

        public ViewStateMachine Views { get; } = new();
        public CameraDirector Cameras => cameras;

        private void OnEnable() => Views.Changed += HandleViewChanged;

        private void OnDisable() => Views.Changed -= HandleViewChanged;

        private void HandleViewChanged(ViewChange change)
        {
            if (Views.IsRoofOpen) roof.Open();
            else roof.Close();

            cameras.Show(change);
        }
    }
}
