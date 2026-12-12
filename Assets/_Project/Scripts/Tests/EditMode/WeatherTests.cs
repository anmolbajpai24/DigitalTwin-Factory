using System.Globalization;
using System.Threading;
using Kloudspot.DigitalTwin.Weather;
using NUnit.Framework;

namespace Kloudspot.DigitalTwin.Tests
{
    public class WeatherTests
    {
        private const string Sample =
            "{\"latitude\":13.0,\"longitude\":77.6,\"current\":{\"time\":\"2026-12-12T16:30\",\"interval\":900," +
            "\"temperature_2m\":23.4,\"relative_humidity_2m\":61,\"weather_code\":3,\"is_day\":0,\"wind_speed_10m\":7.9}}";

        [TestCase(0, "Clear sky")]
        [TestCase(3, "Overcast")]
        [TestCase(63, "Rain")]
        [TestCase(95, "Thunderstorm")]
        [TestCase(1234, "Unknown")]
        public void LabelsWeatherCodes(int code, string expected)
        {
            Assert.AreEqual(expected, WmoWeatherCodes.Label(code));
        }

        [TestCase(0, true, "clear-day")]
        [TestCase(0, false, "clear-night")]
        [TestCase(55, true, "drizzle-day")]
        [TestCase(81, false, "rain-night")]
        [TestCase(86, true, "snow-day")]
        [TestCase(99, true, "thunderstorm-day")]
        public void BuildsIconKeys(int code, bool isDay, string expected)
        {
            Assert.AreEqual(expected, WmoWeatherCodes.IconKey(code, isDay));
        }

        [Test]
        public void ParsesTheCurrentBlock()
        {
            Assert.IsTrue(OpenMeteoParser.TryParse(Sample, false, out WeatherData data));
            Assert.AreEqual(23.4f, data.TemperatureC, 0.001f);
            Assert.AreEqual(61f, data.HumidityPercent, 0.001f);
            Assert.AreEqual(3, data.WeatherCode);
            Assert.IsFalse(data.IsDay);
            Assert.AreEqual(7.9f, data.WindSpeedKmh, 0.001f);
            Assert.AreEqual("2026-12-12T16:30", data.ObservedAt);
        }

        [TestCase("")]
        [TestCase("not json")]
        [TestCase("{}")]
        [TestCase("{\"error\":true,\"reason\":\"bad latitude\"}")]
        public void RejectsResponsesWithoutAReading(string json)
        {
            Assert.IsFalse(OpenMeteoParser.TryParse(json, false, out _));
        }

        [Test]
        public void UrlUsesDotDecimalsInAnyLocale()
        {
            CultureInfo before = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");
                StringAssert.Contains("latitude=12.97&longitude=77.59&", OpenMeteoWeatherService.BuildUrl(12.97, 77.59));
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = before;
            }
        }
    }
}
