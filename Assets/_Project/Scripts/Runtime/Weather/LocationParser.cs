using System;
using System.Globalization;
using UnityEngine;

namespace Kloudspot.DigitalTwin.Weather
{
    public static class LocationParser
    {
        [Serializable]
        private class Place
        {
            public string city;
            public string locality;
            public string principalSubdivision;
        }

        // "latitude,longitude" as the browser bridge sends it
        public static bool TryParseCoordinates(string text, out double latitude, out double longitude)
        {
            latitude = longitude = 0;
            string[] parts = text?.Split(',');
            if (parts == null || parts.Length != 2) return false;

            return double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out latitude)
                && double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out longitude)
                && Math.Abs(latitude) <= 90 && Math.Abs(longitude) <= 180;
        }

        // Reads a BigDataCloud reverse geocode response.
        public static bool TryParsePlace(string json, out string name)
        {
            name = null;
            if (string.IsNullOrWhiteSpace(json)) return false;

            Place place;
            try
            {
                place = JsonUtility.FromJson<Place>(json);
            }
            catch (ArgumentException)
            {
                return false;
            }

            if (place == null) return false;
            name = !string.IsNullOrEmpty(place.city) ? place.city
                : !string.IsNullOrEmpty(place.locality) ? place.locality
                : place.principalSubdivision;
            return !string.IsNullOrEmpty(name);
        }
    }
}
