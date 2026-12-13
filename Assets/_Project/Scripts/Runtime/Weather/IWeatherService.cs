using System;

namespace Kloudspot.DigitalTwin.Weather
{
    public interface IWeatherService
    {
        bool HasData { get; }
        WeatherData Current { get; }

        // Where the reading is for, and when it was fetched.
        string PlaceName { get; }
        DateTime FetchedAt { get; }
        event Action<WeatherData> Updated;
    }
}
