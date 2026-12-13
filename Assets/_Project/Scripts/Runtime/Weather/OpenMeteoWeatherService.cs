using System;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.Networking;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Kloudspot.DigitalTwin.Weather
{
    // Weather data by Open-Meteo.com (CC BY 4.0).
    public sealed class OpenMeteoWeatherService : MonoBehaviour, IWeatherService
    {
        private const string CacheKey = "weather.lastGood";
        private const string CachePlaceKey = "weather.place";
        private const string CacheTimeKey = "weather.fetchedAt";
        private const string UnnamedPlace = "Your location";

        [SerializeField] private double latitude = 12.97;
        [SerializeField] private double longitude = 77.59;
        [SerializeField] private string factoryPlace = "Bengaluru";
        [SerializeField] private int timeoutSeconds = 8;
        [SerializeField] private float refreshSeconds = 600f;
        [SerializeField] private float retrySeconds = 60f;

        private double viewerLatitude;
        private double viewerLongitude;
        private string viewerPlace;

        public bool HasData { get; private set; }
        public WeatherData Current { get; private set; }
        public string PlaceName { get; private set; }
        public DateTime FetchedAt { get; private set; }

        public event Action<WeatherData> Updated;

        public static string BuildUrl(double latitude, double longitude) => string.Format(CultureInfo.InvariantCulture,
            "https://api.open-meteo.com/v1/forecast?latitude={0}&longitude={1}&current=temperature_2m,relative_humidity_2m,weather_code,is_day,wind_speed_10m",
            latitude, longitude);

        private static string BuildPlaceUrl(double latitude, double longitude) => string.Format(CultureInfo.InvariantCulture,
            "https://api.bigdatacloud.net/data/reverse-geocode-client?latitude={0}&longitude={1}&localityLanguage=en",
            latitude, longitude);

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void KloudspotRequestLocation(string gameObjectName);
#endif

        private void OnEnable()
        {
            StartCoroutine(RefreshLoop());
            // The factory reading shows straight away; the viewer's replaces it if they allow location.
#if UNITY_WEBGL && !UNITY_EDITOR
            KloudspotRequestLocation(gameObject.name);
#endif
        }

        private void OnDisable() => StopAllCoroutines();

        // Called from KloudspotBridge.jslib
        public void OnBrowserLocation(string coordinates)
        {
            if (!LocationParser.TryParseCoordinates(coordinates, out viewerLatitude, out viewerLongitude)) return;

            StopAllCoroutines();
            StartCoroutine(SwitchToViewer());
        }

        // Called from KloudspotBridge.jslib
        public void OnBrowserLocationFailed(string reason) =>
            Debug.Log($"Browser location unavailable ({reason}), using {factoryPlace}.");

        private IEnumerator SwitchToViewer()
        {
            viewerPlace = UnnamedPlace;
            using (UnityWebRequest request = UnityWebRequest.Get(BuildPlaceUrl(viewerLatitude, viewerLongitude)))
            {
                request.timeout = timeoutSeconds;
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success
                    && LocationParser.TryParsePlace(request.downloadHandler.text, out string name))
                {
                    viewerPlace = name;
                }
            }

            yield return RefreshLoop();
        }

        private IEnumerator RefreshLoop()
        {
            // Show the saved reading straight away, then replace it when the request returns.
            if (!HasData) PublishCache();

            while (true)
            {
                bool fetched = false;
                yield return Fetch(success => fetched = success);
                yield return new WaitForSecondsRealtime(fetched ? refreshSeconds : retrySeconds);
            }
        }

        private IEnumerator Fetch(Action<bool> done)
        {
            bool forViewer = viewerPlace != null;
            string url = forViewer ? BuildUrl(viewerLatitude, viewerLongitude) : BuildUrl(latitude, longitude);

            using (UnityWebRequest request = UnityWebRequest.Get(url))
            {
                request.timeout = timeoutSeconds;
                yield return request.SendWebRequest();

                WeatherData data = default;
                bool ok = request.result == UnityWebRequest.Result.Success
                    && OpenMeteoParser.TryParse(request.downloadHandler.text, false, out data);
                if (!ok)
                {
                    Debug.Log($"Weather request failed, keeping last reading: {request.error}");
                    if (HasData) Publish(Current.AsCached(), PlaceName, FetchedAt);
                    done(false);
                    yield break;
                }

                string place = forViewer ? viewerPlace : factoryPlace;
                PlayerPrefs.SetString(CacheKey, request.downloadHandler.text);
                PlayerPrefs.SetString(CachePlaceKey, place);
                PlayerPrefs.SetString(CacheTimeKey, DateTime.Now.ToString("o", CultureInfo.InvariantCulture));
                PlayerPrefs.Save();
                Publish(data, place, DateTime.Now);
                done(true);
            }
        }

        private void PublishCache()
        {
            if (!OpenMeteoParser.TryParse(PlayerPrefs.GetString(CacheKey, ""), true, out WeatherData cached)) return;

            DateTime.TryParse(PlayerPrefs.GetString(CacheTimeKey, ""), CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out DateTime time);
            Publish(cached, PlayerPrefs.GetString(CachePlaceKey, factoryPlace), time);
        }

        private void Publish(WeatherData data, string place, DateTime fetchedAt)
        {
            Current = data;
            PlaceName = place;
            FetchedAt = fetchedAt;
            HasData = true;
            Updated?.Invoke(data);
        }
    }
}
