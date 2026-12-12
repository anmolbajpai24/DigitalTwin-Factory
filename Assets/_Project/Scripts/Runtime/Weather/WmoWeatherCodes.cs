namespace Kloudspot.DigitalTwin.Weather
{
    // WMO 4677 codes as Open-Meteo returns them.
    public static class WmoWeatherCodes
    {
        public static string Label(int code) => code switch
        {
            0 => "Clear sky",
            1 => "Mainly clear",
            2 => "Partly cloudy",
            3 => "Overcast",
            45 or 48 => "Fog",
            51 or 53 or 55 => "Drizzle",
            56 or 57 => "Freezing drizzle",
            61 => "Light rain",
            63 => "Rain",
            65 => "Heavy rain",
            66 or 67 => "Freezing rain",
            71 => "Light snow",
            73 => "Snow",
            75 => "Heavy snow",
            77 => "Snow grains",
            80 or 81 or 82 => "Rain showers",
            85 or 86 => "Snow showers",
            95 => "Thunderstorm",
            96 or 99 => "Thunderstorm with hail",
            _ => "Unknown"
        };

        public static string IconKey(int code, bool isDay)
        {
            string kind = code switch
            {
                0 or 1 => "clear",
                2 => "partly-cloudy",
                3 => "cloudy",
                45 or 48 => "fog",
                >= 51 and <= 57 => "drizzle",
                (>= 61 and <= 67) or (>= 80 and <= 82) => "rain",
                (>= 71 and <= 77) or 85 or 86 => "snow",
                >= 95 and <= 99 => "thunderstorm",
                _ => "unknown"
            };

            return kind + (isDay ? "-day" : "-night");
        }
    }
}
