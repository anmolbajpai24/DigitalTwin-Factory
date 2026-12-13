using Kloudspot.DigitalTwin.Facility;
using Kloudspot.DigitalTwin.Telemetry;
using UnityEngine;

namespace Kloudspot.DigitalTwin.UI
{
    // Machine counts for one zone, from the registry's names and the model's statuses.
    public readonly struct ZoneStats
    {
        private ZoneStats(int total, int running, int idle, int fault, int offline)
        {
            Total = total;
            Running = running;
            Idle = idle;
            Fault = fault;
            Offline = offline;
        }

        public int Total { get; }
        public int Running { get; }
        public int Idle { get; }
        public int Fault { get; }
        public int Offline { get; }

        public static ZoneStats Count(Zone zone, FacilityModel model)
        {
            int running = 0, idle = 0, fault = 0, offline = 0;
            foreach (Transform machine in zone.Machines)
            {
                switch (model.StatusOf(machine.name))
                {
                    case MachineStatus.Running: running++; break;
                    case MachineStatus.Idle: idle++; break;
                    case MachineStatus.Fault: fault++; break;
                    default: offline++; break;
                }
            }

            return new ZoneStats(zone.Machines.Count, running, idle, fault, offline);
        }

        public StatusTone Tone(ZoneTelemetry telemetry) =>
            StatusRules.Zone(Fault, OccupancyRules.Level(telemetry.Occupancy, telemetry.Capacity));
    }
}
