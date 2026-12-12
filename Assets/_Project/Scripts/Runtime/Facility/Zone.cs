using System.Collections.Generic;
using Kloudspot.DigitalTwin.Camera;
using UnityEngine;

namespace Kloudspot.DigitalTwin.Facility
{
    public sealed class Zone
    {
        public Zone(ZoneId id, IReadOnlyList<Transform> objects, IReadOnlyList<Transform> machines, Bounds bounds, ZoneCameraAngle defaultAngle)
        {
            Id = id;
            Objects = objects;
            Machines = machines;
            Bounds = bounds;
            DefaultAngle = defaultAngle;
        }

        public ZoneId Id { get; }
        public IReadOnlyList<Transform> Objects { get; }
        public IReadOnlyList<Transform> Machines { get; }
        public Bounds Bounds { get; }
        public ZoneCameraAngle DefaultAngle { get; }
    }
}
