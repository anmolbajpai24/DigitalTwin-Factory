using System;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.Networking;

namespace Kloudspot.DigitalTwin.Weather
{
    // Weather data by Open-Meteo.com (CC BY 4.0).
    public sealed class OpenMeteoWeatherService : MonoBehaviour, IWeatherService
    {
        private const string CacheKey = "weather.lastGood";

        [SerializeField] private double latitude = 12.97;
        [SerializeField] private double longitude = 77.59;
        [SerializeField] private int timeoutSeconds = 8;
        [SerializeField] private float refreshSeconds = 600f;

        public bool HasData { get; private set; }
        public WeatherData Current { get; private set; }

        public event Action<WeatherData> Updated;

        public static string BuildUrl(double latitude, double longitude) => string.Format(CultureInfo.InvariantCulture,
            "https://api.open-meteo.com/v1/forecast?latitude={0}&longitude={1}&current=temperature_2m,relative_humidity_2m,weather_code,is_day,wind_speed_10m",
            latitude, longitude);

        private void OnEnable() => StartCoroutine(RefreshLoop());

        private void OnDisable() => StopAllCoroutines();

        private IEnumerator RefreshLoop()
        {
            // Show the saved reading straight away, then replace it when the request returns.
            if (!HasData && OpenMeteoParser.TryParse(PlayerPrefs.GetString(CacheKey, ""), true, out WeatherData cached)) Publish(cached);

            var wait = new WaitForSecondsRealtime(refreshSeconds);
            while (true)
            {
                yield return Fetch();
                yield return wait;
            }
        }

        private IEnumerator Fetch()
        {
            using (UnityWebRequest request = UnityWebRequest.Get(BuildUrl(latitude, longitude)))
            {
                request.timeout = timeoutSeconds;
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.Log($"Weather request failed, keeping last reading: {request.error}");
                    yield break;
                }

                string json = request.downloadHandler.text;
                if (!OpenMeteoParser.TryParse(json, false, out WeatherData data))
                {
                    Debug.Log("Weather response could not be read, keeping last reading.");
                    yield break;
                }

                PlayerPrefs.SetString(CacheKey, json);
                PlayerPrefs.Save();
                Publish(data);
            }
        }

        private void Publish(WeatherData data)
        {
            Current = data;
            HasData = true;
            Updated?.Invoke(data);
        }
    }
}
