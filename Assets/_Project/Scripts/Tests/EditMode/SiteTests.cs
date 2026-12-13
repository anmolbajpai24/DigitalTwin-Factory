using System.Linq;
using Kloudspot.DigitalTwin.Facility;
using Kloudspot.DigitalTwin.Telemetry;
using Kloudspot.DigitalTwin.UI;
using Kloudspot.DigitalTwin.Weather;
using NUnit.Framework;

namespace Kloudspot.DigitalTwin.Tests
{
    public class SiteTests
    {
        [Test]
        public void SiteTotalsAreTheSumOfTheZones()
        {
            var source = new SimulatedTelemetrySource(new[] { "CNC_01" });
            for (int i = 0; i < 50; i++) source.Tick();
            TelemetrySnapshot data = source.Current;
            var zones = System.Enum.GetValues(typeof(ZoneId)).Cast<ZoneId>().Select(data.Zone).ToArray();

            Assert.AreEqual(zones.Sum(zone => zone.Occupancy), data.SiteOccupancy);
            Assert.AreEqual(zones.Sum(zone => zone.Capacity), data.SiteCapacity);
            Assert.AreEqual(zones.Sum(zone => zone.FootfallToday), data.SiteFootfallToday);
            Assert.That(data.SiteHumidityPercent, Is.InRange(45f, 55f));
            Assert.That(data.SiteCo2Ppm, Is.InRange(550f, 680f));
        }

        [TestCase(600f, StatusTone.Good)]
        [TestCase(900f, StatusTone.Warning)]
        [TestCase(1400f, StatusTone.Bad)]
        public void AirQualityFollowsCo2(float ppm, StatusTone tone)
        {
            Assert.AreEqual(tone, StatusRules.AirQuality(ppm));
        }

        [Test]
        public void ReadsBrowserCoordinates()
        {
            Assert.IsTrue(LocationParser.TryParseCoordinates("12.971,-77.594", out double latitude, out double longitude));
            Assert.AreEqual(12.971, latitude, 0.0001);
            Assert.AreEqual(-77.594, longitude, 0.0001);
        }

        [TestCase("")]
        [TestCase("12.9")]
        [TestCase("91,0")]
        [TestCase("north,east")]
        public void RejectsBadCoordinates(string text)
        {
            Assert.IsFalse(LocationParser.TryParseCoordinates(text, out _, out _));
        }

        [TestCase("{\"city\":\"Pune\",\"locality\":\"Kothrud\"}", "Pune")]
        [TestCase("{\"city\":\"\",\"locality\":\"Kothrud\"}", "Kothrud")]
        [TestCase("{\"principalSubdivision\":\"Kerala\"}", "Kerala")]
        public void PicksTheMostSpecificPlaceName(string json, string expected)
        {
            Assert.IsTrue(LocationParser.TryParsePlace(json, out string name));
            Assert.AreEqual(expected, name);
        }

        [TestCase("")]
        [TestCase("not json")]
        [TestCase("{}")]
        public void NoPlaceNameFromAnEmptyResponse(string json)
        {
            Assert.IsFalse(LocationParser.TryParsePlace(json, out _));
        }
    }
}
