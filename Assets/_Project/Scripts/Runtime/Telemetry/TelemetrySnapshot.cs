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
    }
}
