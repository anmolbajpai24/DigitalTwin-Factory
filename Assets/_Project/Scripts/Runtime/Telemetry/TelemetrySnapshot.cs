using System;
using System.Collections.Generic;
using Kloudspot.DigitalTwin.Facility;

namespace Kloudspot.DigitalTwin.Telemetry
{
    public sealed class TelemetrySnapshot
    {
        private readonly ZoneTelemetry[] zones;

        public TelemetrySnapshot(int productionPcs, int targetPcs, float efficiencyPercent, float powerKw, int activeAlerts,
            ZoneTelemetry[] zones, IReadOnlyDictionary<string, MachineStatus> machines)
        {
            ProductionPcs = productionPcs;
            TargetPcs = targetPcs;
            EfficiencyPercent = efficiencyPercent;
            PowerKw = powerKw;
            ActiveAlerts = activeAlerts;
            this.zones = zones;
            Machines = machines;
        }

        public int ProductionPcs { get; }
        public int TargetPcs { get; }
        public float EfficiencyPercent { get; }
        public float PowerKw { get; }
        public int ActiveAlerts { get; }
        public IReadOnlyDictionary<string, MachineStatus> Machines { get; }

        public ZoneTelemetry Zone(ZoneId id) => zones[(int)id];

        // Site totals are always the sum of the zones, so they cannot drift apart.
        public int SiteOccupancy => Sum(zone => zone.Occupancy);
        public int SiteCapacity => Sum(zone => zone.Capacity);
        public int SiteFootfallToday => Sum(zone => zone.FootfallToday);

        public float SiteTemperatureC => Average(zone => zone.TemperatureC);
        public float SiteHumidityPercent => Average(zone => zone.HumidityPercent);
        public float SiteCo2Ppm => Average(zone => zone.Co2Ppm);

        private int Sum(Func<ZoneTelemetry, int> value)
        {
            int total = 0;
            foreach (ZoneTelemetry zone in zones) total += value(zone);
            return total;
        }

        private float Average(Func<ZoneTelemetry, float> value)
        {
            float total = 0f;
            foreach (ZoneTelemetry zone in zones) total += value(zone);
            return total / zones.Length;
        }
    }
}
