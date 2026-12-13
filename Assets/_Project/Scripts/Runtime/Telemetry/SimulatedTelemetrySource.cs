using System;
using System.Collections.Generic;
using Kloudspot.DigitalTwin.Facility;
using Unity.Scripting.LifecycleManagement;

namespace Kloudspot.DigitalTwin.Telemetry
{
    // All values are simulated. They start at the mockup numbers and drift inside a small band.
    // The static tables are read-only seed data, so there is nothing to reset when domain reload is off.
    [NoAutoStaticsCleanup]
    public sealed class SimulatedTelemetrySource : ITelemetrySource
    {
        private const int Target = 13000;
        private const int Alerts = 2;

        private static readonly Dictionary<string, MachineStatus> NotRunning = new()
        {
            { "CNC_03", MachineStatus.Idle },
            { "CNC_06", MachineStatus.Idle },
            { "RollerConveyor_02", MachineStatus.Fault },
            { "Chiller_01", MachineStatus.Fault },
            { "StretchWrapper_02", MachineStatus.Offline },
            { "Forklift_02", MachineStatus.Offline }
        };

        // Order matches ZoneId.
        private static readonly ZoneTelemetry[] ZoneSeeds =
        {
            new(1150f, 3.8f, 28.4f, 48f, 720f, 0.12f, 6.8f, 14, 20, 46,
                History(600f, 760f, 820f, 890f, 960f, 1040f, 1110f),
                new[] { 8, 14, 16, 17, 18, 16, 9, 15, 17, 18, 14, 10, 6 }),
            new(620f, 1.5f, 26.9f, 51f, 650f, 0.08f, 4.2f, 9, 14, 28,
                History(430f, 470f, 520f, 540f, 575f, 600f, 620f),
                new[] { 4, 8, 9, 10, 11, 9, 5, 8, 10, 12, 9, 6, 3 }),
            new(500f, -0.6f, 23.5f, 45f, 560f, 0.03f, 2.1f, 4, 8, 15,
                History(470f, 505f, 515f, 498f, 510f, 503f, 500f),
                new[] { 2, 4, 5, 5, 6, 4, 2, 4, 5, 5, 4, 3, 1 }),
            new(340f, 0.9f, 25.1f, 55f, 510f, 0.02f, 1.7f, 5, 12, 22,
                History(260f, 285f, 300f, 310f, 325f, 332f, 340f),
                new[] { 3, 7, 9, 8, 6, 5, 3, 6, 7, 6, 8, 9, 4 })
        };

        private readonly Random random;
        private readonly Dictionary<string, MachineStatus> machines = new();

        public SimulatedTelemetrySource(IEnumerable<string> machineNames, int seed = 1)
        {
            random = new Random(seed);
            foreach (string name in machineNames)
            {
                machines[name] = NotRunning.TryGetValue(name, out MachineStatus status) ? status : MachineStatus.Running;
            }

            Current = new TelemetrySnapshot(12450, Target, 92f, 320f, Alerts, (ZoneTelemetry[])ZoneSeeds.Clone(), machines);
        }

        public TelemetrySnapshot Current { get; private set; }

        public event Action<TelemetrySnapshot> Updated;

        public void Tick()
        {
            var zones = new ZoneTelemetry[ZoneSeeds.Length];
            for (int i = 0; i < zones.Length; i++) zones[i] = Drift(Current.Zone((ZoneId)i), ZoneSeeds[i]);

            Current = new TelemetrySnapshot(
                Math.Min(Target, Current.ProductionPcs + random.Next(1, 4)),
                Target,
                Walk(Current.EfficiencyPercent, 92f, 2f, 0.3f),
                Walk(Current.PowerKw, 320f, 12f, 3f),
                Alerts,
                zones,
                machines);

            Updated?.Invoke(Current);
        }

        // The last hour is given. The seven hours before it ramp up to it with a small ripple.
        private static float[] History(params float[] lastHour)
        {
            int total = ZoneTelemetry.HistoryHours * ZoneTelemetry.StepsPerHour + 1;
            int earlier = total - lastHour.Length;
            var history = new float[total];
            for (int i = 0; i < earlier; i++)
            {
                float ramp = 0.75f + 0.25f * i / earlier;
                float ripple = 0.04f * MathF.Sin(i * 0.9f);
                history[i] = MathF.Round(lastHour[0] * (ramp + ripple));
            }

            lastHour.CopyTo(history, earlier);
            return history;
        }

        private ZoneTelemetry Drift(ZoneTelemetry now, ZoneTelemetry seed)
        {
            int occupancy = now.Occupancy;
            int footfall = now.FootfallToday;
            if (random.NextDouble() < 0.15)
            {
                int next = Math.Clamp(occupancy + (random.Next(2) == 0 ? -1 : 1), seed.Occupancy - 2, seed.Occupancy + 2);
                if (next > occupancy) footfall++;
                occupancy = next;
            }

            return new ZoneTelemetry(
                Walk(now.OutputPerHour, seed.OutputPerHour, seed.OutputPerHour * 0.03f, seed.OutputPerHour * 0.008f),
                seed.OutputChangePercent,
                Walk(now.TemperatureC, seed.TemperatureC, 0.8f, 0.1f),
                Walk(now.HumidityPercent, seed.HumidityPercent, 3f, 0.4f),
                Walk(now.Co2Ppm, seed.Co2Ppm, 60f, 8f),
                Walk(now.VibrationMmPerSec, seed.VibrationMmPerSec, seed.VibrationMmPerSec * 0.2f, seed.VibrationMmPerSec * 0.05f),
                Walk(now.PowerKw, seed.PowerKw, 0.4f, 0.1f),
                occupancy,
                seed.Capacity,
                footfall,
                seed.OutputHistory,
                seed.HourlyHeadcount);
        }

        private float Walk(float value, float centre, float range, float step)
        {
            float next = value + (float)(random.NextDouble() * 2 - 1) * step;
            return Math.Clamp(next, centre - range, centre + range);
        }
    }
}
