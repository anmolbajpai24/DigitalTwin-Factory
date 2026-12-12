using System;

namespace Kloudspot.DigitalTwin.Telemetry
{
    public interface ITelemetrySource
    {
        TelemetrySnapshot Current { get; }
        event Action<TelemetrySnapshot> Updated;
    }
}
