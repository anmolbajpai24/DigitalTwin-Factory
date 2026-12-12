using Unity.Cinemachine;
using UnityEngine;

namespace Kloudspot.DigitalTwin.Camera
{
    // One virtual camera reused for many angles. Cinemachine only blends between
    // different cameras, so moving between two angles of the same one is eased here.
    [RequireComponent(typeof(CinemachineCamera))]
    public sealed class CameraAngleRig : MonoBehaviour
    {
        [SerializeField] private float moveDuration = 1.2f;

        private CinemachineCamera virtualCamera;
        private ZoneCameraAngle from;
        private ZoneCameraAngle to;
        private ZoneCameraAngle current;
        private float progress = 1f;

        public CinemachineCamera VirtualCamera
        {
            get
            {
                if (virtualCamera == null) virtualCamera = GetComponent<CinemachineCamera>();
                return virtualCamera;
            }
        }

        public void SetAngle(ZoneCameraAngle angle, bool instant)
        {
            from = current;
            to = angle;
            progress = instant ? 1f : 0f;
            if (instant) Apply(angle);
        }

        private void Update()
        {
            if (progress >= 1f) return;
            progress = Mathf.Min(1f, progress + Time.deltaTime / moveDuration);
            Apply(ZoneCameraAngle.Lerp(from, to, Mathf.SmoothStep(0f, 1f, progress)));
        }

        private void Apply(ZoneCameraAngle angle)
        {
            current = angle;
            transform.SetPositionAndRotation(angle.Position, angle.Rotation);
            VirtualCamera.Lens.FieldOfView = angle.FieldOfView;
        }
    }
}
