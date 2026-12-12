using System;

namespace Kloudspot.DigitalTwin.Weather
{
    public interface IWeatherService
    {
        bool HasData { get; }
        WeatherData Current { get; }
        event Action<WeatherData> Updated;
    }
}
