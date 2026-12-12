using System;
using System.Collections.Generic;
using Kloudspot.DigitalTwin.Camera;
using UnityEngine;

namespace Kloudspot.DigitalTwin.Facility
{
    public sealed class ZoneRegistry : MonoBehaviour
    {
        [SerializeField] private Transform factoryRoot;
        [SerializeField] private float zonePitch = 55f;
        [SerializeField] private float zoneFieldOfView = 40f;

        private readonly List<Zone> zones = new();
        private readonly List<Transform> machines = new();

        public IReadOnlyList<Zone> Zones
        {
            get { EnsureResolved(); return zones; }
        }

        public IReadOnlyList<Transform> Machines
        {
            get { EnsureResolved(); return machines; }
        }

        public Zone Get(ZoneId id) => Zones[(int)id];

        // Lazy, so callers do not depend on Awake order.
        private void EnsureResolved()
        {
            if (zones.Count > 0) return;

            int zoneCount = Enum.GetValues(typeof(ZoneId)).Length;
            var objects = new List<Transform>[zoneCount];
            var zoneMachines = new List<Transform>[zoneCount];
            for (int i = 0; i < zoneCount; i++)
            {
                objects[i] = new List<Transform>();
                zoneMachines[i] = new List<Transform>();
            }

            foreach (Transform child in factoryRoot)
            {
                bool isMachine = FacilityNaming.IsMachine(child.name);
                if (isMachine) machines.Add(child);

                if (!FacilityNaming.TryGetZone(child.name, out ZoneId id)) continue;
                objects[(int)id].Add(child);
                if (isMachine) zoneMachines[(int)id].Add(child);
            }

            for (int i = 0; i < zoneCount; i++)
            {
                Bounds bounds = CalculateBounds(objects[i]);
                float yaw = OutwardYaw(bounds.center - factoryRoot.position);
                var angle = ZoneCameraAngle.Frame(bounds, zonePitch, yaw, zoneFieldOfView);
                zones.Add(new Zone((ZoneId)i, objects[i], zoneMachines[i], bounds, angle));
            }
        }

        // Look from the middle of the building toward the zone, so the nearest outer wall is behind it.
        private static float OutwardYaw(Vector3 fromCentre)
        {
            fromCentre.y = 0f;
            if (fromCentre.magnitude < 5f) return 0f;
            float yaw = Mathf.Atan2(fromCentre.x, fromCentre.z) * Mathf.Rad2Deg;
            return Mathf.Round(yaw / 90f) * 90f;
        }

        private static Bounds CalculateBounds(List<Transform> objects)
        {
            var bounds = new Bounds();
            bool started = false;
            foreach (Transform item in objects)
            {
                foreach (Renderer renderer in item.GetComponentsInChildren<Renderer>())
                {
                    if (!started)
                    {
                        bounds = renderer.bounds;
                        started = true;
                    }
                    else
                    {
                        bounds.Encapsulate(renderer.bounds);
                    }
                }
            }

            return bounds;
        }
    }
}
