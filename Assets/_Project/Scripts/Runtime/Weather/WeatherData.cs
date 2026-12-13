namespace Kloudspot.DigitalTwin.Weather
{
    public readonly struct WeatherData
    {
        public WeatherData(float temperatureC, float humidityPercent, int weatherCode, bool isDay, float windSpeedKmh, string observedAt, bool fromCache)
        {
            TemperatureC = temperatureC;
            HumidityPercent = humidityPercent;
            WeatherCode = weatherCode;
            IsDay = isDay;
            WindSpeedKmh = windSpeedKmh;
            ObservedAt = observedAt;
            FromCache = fromCache;
        }

        public float TemperatureC { get; }
        public float HumidityPercent { get; }
        public int WeatherCode { get; }
        public bool IsDay { get; }
        public float WindSpeedKmh { get; }
        public string ObservedAt { get; }

        // True when this is the saved result from an earlier run, not a fresh reading.
        public bool FromCache { get; }

        // The same reading, marked as old after a failed refresh.
        public WeatherData AsCached() => new(TemperatureC, HumidityPercent, WeatherCode, IsDay, WindSpeedKmh, ObservedAt, true);

        public string Label => WmoWeatherCodes.Label(WeatherCode);
        public string IconKey => WmoWeatherCodes.IconKey(WeatherCode, IsDay);
    }
}
