using System;
using System.Collections.Generic;
using Kloudspot.DigitalTwin.Core;
using Kloudspot.DigitalTwin.Facility;
using Unity.Cinemachine;
using UnityEngine;

namespace Kloudspot.DigitalTwin.Camera
{
    public sealed class CameraDirector : MonoBehaviour
    {
        private const int Live = 10;
        private const int Idle = 0;

        [SerializeField] private CinemachineCamera overviewCamera;
        [SerializeField] private OverviewOrbitInput orbitInput;
        [SerializeField] private CameraAngleRig zoneRig;
        [SerializeField] private CameraAngleRig cctvRig;
        [SerializeField] private ZoneRegistry zones;
        [SerializeField] private CctvCameraPoint[] cctvPoints;

        public IReadOnlyList<CctvCameraPoint> CctvPoints => cctvPoints;

        public void SetPointerBlocker(Func<Vector2, bool> isOverUi) => orbitInput.IsPointerOverUi = isOverUi;

        public void Show(ViewChange change)
        {
            if (change.Current == ViewState.Zone) Aim(zoneRig, zones.Get(change.Zone).DefaultAngle);
            if (change.Current == ViewState.Cctv) Aim(cctvRig, cctvPoints[change.CctvIndex].Angle);

            bool orbiting = change.Current == ViewState.Overview || change.Current == ViewState.Interior;
            overviewCamera.Priority = orbiting ? Live : Idle;
            zoneRig.VirtualCamera.Priority = change.Current == ViewState.Zone ? Live : Idle;
            cctvRig.VirtualCamera.Priority = change.Current == ViewState.Cctv ? Live : Idle;
            orbitInput.enabled = orbiting;
        }

        private static void Aim(CameraAngleRig rig, ZoneCameraAngle angle)
        {
            // Jump if the camera is off screen and let the brain blend to it; ease if it is visible
            rig.SetAngle(angle, !CinemachineCore.IsLive(rig.VirtualCamera));
        }
    }
}
