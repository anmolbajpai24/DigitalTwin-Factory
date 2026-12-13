using System;
using System.Collections.Generic;
using Kloudspot.DigitalTwin.Facility;
using Kloudspot.DigitalTwin.Telemetry;
using Kloudspot.DigitalTwin.Web;
using NUnit.Framework;

namespace Kloudspot.DigitalTwin.Tests
{
    public class TelemetryTests
    {
        private static IEnumerable<string> MachineNames()
        {
            var groups = new (string prefix, int count)[]
            {
                ("CNC_", 8), ("AssemblyCell_", 4), ("CMM_", 1), ("StretchWrapper_", 2), ("RollerConveyor_", 2),
                ("AirCompressor_", 1), ("Chiller_", 1), ("Transformer_", 1), ("Forklift_", 2)
            };

            foreach (var (prefix, count) in groups)
            {
                for (int i = 1; i <= count; i++) yield return prefix + i.ToString("00");
            }
        }

        [Test]
        public void StartsAtTheMockupValues()
        {
            var model = new FacilityModel(new SimulatedTelemetrySource(MachineNames()));

            Assert.AreEqual(12450, model.Snapshot.ProductionPcs);
            Assert.AreEqual(13000, model.Snapshot.TargetPcs);
            Assert.AreEqual(92f, model.Snapshot.EfficiencyPercent);
            Assert.AreEqual(320f, model.Snapshot.PowerKw);
            Assert.AreEqual(2, model.Snapshot.ActiveAlerts);
            Assert.AreEqual(22, model.MachineCount);
            Assert.AreEqual(16, model.Count(MachineStatus.Running));
            Assert.AreEqual(2, model.Count(MachineStatus.Idle));
            Assert.AreEqual(2, model.Count(MachineStatus.Fault));
            Assert.AreEqual(2, model.Count(MachineStatus.Offline));

            ZoneTelemetry assembly = model.Snapshot.Zone(ZoneId.Assembly);
            Assert.AreEqual(1150f, assembly.OutputPerHour);
            Assert.AreEqual(28.4f, assembly.TemperatureC);
            Assert.AreEqual(0.12f, assembly.VibrationMmPerSec);
            Assert.AreEqual(6.8f, assembly.PowerKw);
        }

        [Test]
        public void TickingRaisesChangesAndStaysInRange()
        {
            var source = new SimulatedTelemetrySource(MachineNames());
            var model = new FacilityModel(source);
            int changes = 0;
            model.Changed += () => changes++;

            for (int i = 0; i < 500; i++) source.Tick();

            Assert.AreEqual(500, changes);
            Assert.LessOrEqual(model.Snapshot.ProductionPcs, 13000);
            Assert.That(model.Snapshot.PowerKw, Is.InRange(308f, 332f));
            Assert.That(model.Snapshot.EfficiencyPercent, Is.InRange(90f, 94f));
            Assert.That(model.Snapshot.Zone(ZoneId.Assembly).TemperatureC, Is.InRange(27.5f, 29.3f));
        }

        [Test]
        public void DisposedModelStopsListening()
        {
            var source = new SimulatedTelemetrySource(MachineNames());
            var model = new FacilityModel(source);
            int changes = 0;
            model.Changed += () => changes++;

            model.Dispose();
            source.Tick();

            Assert.AreEqual(0, changes);
        }

        [Test]
        public void CameraFeedPayloadHasTheAgreedKeys()
        {
            var time = new DateTime(2026, 12, 12, 10, 5, 9, DateTimeKind.Utc);
            string json = new CameraFeedPayload("CAM-04", "storage", "Storage", "https://example.com/s", 35.264393f, 211.79891f, time).ToJson();

            StringAssert.Contains("\"cameraId\":\"CAM-04\"", json);
            StringAssert.Contains("\"zoneId\":\"storage\"", json);
            StringAssert.Contains("\"pitch\":35.3,", json);
            StringAssert.Contains("\"yaw\":211.8,", json);
            StringAssert.Contains("\"timestamp\":\"2026-12-12T10:05:09Z\"", json);
        }
    }
}
