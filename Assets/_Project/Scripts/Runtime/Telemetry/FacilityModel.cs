using System;

namespace Kloudspot.DigitalTwin.Telemetry
{
    // What presenters read. They never talk to the source, so swapping it changes nothing for them.
    public sealed class FacilityModel : IDisposable
    {
        private readonly ITelemetrySource source;

        public FacilityModel(ITelemetrySource source)
        {
            this.source = source;
            Snapshot = source.Current;
            source.Updated += HandleUpdated;
        }

        public TelemetrySnapshot Snapshot { get; private set; }

        public event Action Changed;

        public int MachineCount => Snapshot.Machines.Count;

        public MachineStatus StatusOf(string machineName) =>
            Snapshot.Machines.TryGetValue(machineName, out MachineStatus status) ? status : MachineStatus.Offline;

        public int Count(MachineStatus status)
        {
            int count = 0;
            foreach (MachineStatus value in Snapshot.Machines.Values)
            {
                if (value == status) count++;
            }

            return count;
        }

        public void Dispose() => source.Updated -= HandleUpdated;

        private void HandleUpdated(TelemetrySnapshot snapshot)
        {
            Snapshot = snapshot;
            Changed?.Invoke();
        }
    }
}
