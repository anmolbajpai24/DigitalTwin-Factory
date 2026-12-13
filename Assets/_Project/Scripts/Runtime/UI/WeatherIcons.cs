namespace Kloudspot.DigitalTwin.UI
{
    // Maps a weather icon key ("rain-night") to the USS class that carries the picture.
    public static class WeatherIcons
    {
        public static string ClassFor(string iconKey)
        {
            bool night = iconKey.EndsWith("-night");
            string kind = iconKey.Substring(0, iconKey.LastIndexOf('-'));
            return kind switch
            {
                "clear" => night ? "icon--moon" : "icon--sun",
                "partly-cloudy" => night ? "icon--cloud-moon" : "icon--cloud-sun",
                "fog" => "icon--cloud-fog",
                "drizzle" => "icon--cloud-drizzle",
                "rain" => "icon--cloud-rain",
                "snow" => "icon--cloud-snow",
                "thunderstorm" => "icon--cloud-lightning",
                _ => "icon--cloud"
            };
        }
    }
}
