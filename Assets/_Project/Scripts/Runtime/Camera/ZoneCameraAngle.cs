using System;
using UnityEngine;

namespace Kloudspot.DigitalTwin.Camera
{
    [Serializable]
    public struct ZoneCameraAngle
    {
        [SerializeField] private Vector3 pivot;
        [SerializeField] private float pitch;
        [SerializeField] private float yaw;
        [SerializeField] private float distance;
        [SerializeField] private float fieldOfView;

        public ZoneCameraAngle(Vector3 pivot, float pitch, float yaw, float distance, float fieldOfView)
        {
            this.pivot = pivot;
            this.pitch = pitch;
            this.yaw = yaw;
            this.distance = distance;
            this.fieldOfView = fieldOfView;
        }

        public Vector3 Pivot => pivot;
        public float Pitch => pitch;
        public float Yaw => yaw;
        public float Distance => distance;
        public float FieldOfView => fieldOfView;

        public Quaternion Rotation => Quaternion.Euler(pitch, yaw, 0f);

        public Vector3 Position => pivot - Rotation * Vector3.forward * distance;

        public static ZoneCameraAngle Lerp(ZoneCameraAngle from, ZoneCameraAngle to, float t)
        {
            t = Mathf.Clamp01(t);
            return new ZoneCameraAngle(
                Vector3.Lerp(from.pivot, to.pivot, t),
                // LerpAngle takes the short way round, so 350 to 10 does not spin backwards
                Mathf.LerpAngle(from.pitch, to.pitch, t),
                Mathf.LerpAngle(from.yaw, to.yaw, t),
                Mathf.Lerp(from.distance, to.distance, t),
                Mathf.Lerp(from.fieldOfView, to.fieldOfView, t));
        }

        // Fits the bounding sphere in the vertical field of view, so it works from any angle.
        public static ZoneCameraAngle Frame(Bounds bounds, float pitch, float yaw, float fieldOfView, float padding = 1f)
        {
            float halfFov = fieldOfView * 0.5f * Mathf.Deg2Rad;
            float distance = bounds.extents.magnitude * padding / Mathf.Sin(halfFov);
            return new ZoneCameraAngle(bounds.center, pitch, yaw, distance, fieldOfView);
        }

        // A fixed mount: the camera sits at the position and only aims.
        public static ZoneCameraAngle FromMount(Vector3 position, Vector3 target, float fieldOfView)
        {
            Vector3 euler = Quaternion.LookRotation(target - position, Vector3.up).eulerAngles;
            float pitch = Mathf.DeltaAngle(0f, euler.x);
            return new ZoneCameraAngle(position, pitch, euler.y, 0f, fieldOfView);
        }
    }
}
