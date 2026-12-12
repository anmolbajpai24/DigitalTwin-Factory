using System;
using UnityEngine;

namespace Kloudspot.DigitalTwin.Weather
{
    public static class OpenMeteoParser
    {
        // JsonUtility needs field names that match the JSON keys exactly.
        [Serializable]
        private class Response
        {
            public Current current;
        }

        [Serializable]
        private class Current
        {
            public string time;
            public float temperature_2m;
            public float relative_humidity_2m;
            public int weather_code;
            public int is_day;
            public float wind_speed_10m;
        }

        public static bool TryParse(string json, bool fromCache, out WeatherData data)
        {
            data = default;
            if (string.IsNullOrWhiteSpace(json)) return false;

            Response response;
            try
            {
                response = JsonUtility.FromJson<Response>(json);
            }
            catch (ArgumentException)
            {
                return false;
            }

            // A missing "current" block still gives an empty object, so check for the timestamp.
            Current now = response?.current;
            if (now == null || string.IsNullOrEmpty(now.time)) return false;

            data = new WeatherData(now.temperature_2m, now.relative_humidity_2m, now.weather_code,
                now.is_day == 1, now.wind_speed_10m, now.time, fromCache);
            return true;
        }
    }
}
