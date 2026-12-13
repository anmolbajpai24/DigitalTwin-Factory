using System;
using System.Globalization;
using Kloudspot.DigitalTwin.Core;
using Kloudspot.DigitalTwin.Telemetry;
using Kloudspot.DigitalTwin.Weather;
using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    public sealed class SiteStatusView : IDisposable
    {
        private readonly AppRoot app;
        private readonly PanelHeader header;
        private readonly StatusDot chipDot, airDot;
        private readonly Label chipText, footfall, onSite, indoorTemperature, indoorHumidity, indoorCo2, airText;
        private readonly OccupancySlider occupancy;
        private readonly Label outdoorTemperature, condition, outdoorHumidity, place, updated, cached;
        private readonly VisualElement weatherIcon;
        private string weatherIconClass;

        public SiteStatusView(VisualElement root, AppRoot app, Action close)
        {
            this.app = app;
            header = root.Q<PanelHeader>("header");
            chipDot = root.Q<StatusDot>("chip-dot");
            chipText = root.Q<Label>("chip-text");
            footfall = root.Q<Label>("footfall");
            onSite = root.Q<Label>("on-site");
            occupancy = root.Q<OccupancySlider>("site-occupancy");
            indoorTemperature = root.Q<Label>("indoor-temperature");
            indoorHumidity = root.Q<Label>("indoor-humidity");
            indoorCo2 = root.Q<Label>("indoor-co2");
            airDot = root.Q<StatusDot>("air-dot");
            airText = root.Q<Label>("air-text");
            weatherIcon = root.Q("weather-icon");
            outdoorTemperature = root.Q<Label>("outdoor-temperature");
            condition = root.Q<Label>("condition");
            outdoorHumidity = root.Q<Label>("outdoor-humidity");
            place = root.Q<Label>("place");
            updated = root.Q<Label>("updated");
            cached = root.Q<Label>("cached");

            header.CloseClicked += close;
            app.Facility.Changed += RefreshSite;
            app.Weather.Updated += ShowWeather;
            RefreshSite();
            if (app.Weather.HasData) ShowWeather(app.Weather.Current);
        }

        public void Dispose()
        {
            app.Facility.Changed -= RefreshSite;
            app.Weather.Updated -= ShowWeather;
        }

        private void RefreshSite()
        {
            TelemetrySnapshot data = app.Facility.Snapshot;
            OccupancyLevel level = OccupancyRules.Level(data.SiteOccupancy, data.SiteCapacity);
            StatusTone tone = StatusRules.Occupancy(level);

            header.Tone = tone;
            chipDot.Tone = tone;
            chipText.text = level == OccupancyLevel.OverLimit ? "Over limit" : level.ToString();
            footfall.text = UiFormat.Whole(data.SiteFootfallToday);
            onSite.text = $"{data.SiteOccupancy} / {data.SiteCapacity}";
            occupancy.Fill = (float)data.SiteOccupancy / data.SiteCapacity;
            occupancy.Threshold = (float)OccupancyRules.AlertThreshold(data.SiteCapacity) / data.SiteCapacity;
            occupancy.Tone = tone;

            indoorTemperature.text = $"{UiFormat.One(data.SiteTemperatureC)} °C";
            indoorHumidity.text = $"{UiFormat.Whole(data.SiteHumidityPercent)}% RH";
            indoorCo2.text = $"{UiFormat.Whole(data.SiteCo2Ppm)} ppm";
            StatusTone air = StatusRules.AirQuality(data.SiteCo2Ppm);
            airDot.Tone = air;
            airText.text = air == StatusTone.Good ? "Air quality good" : air == StatusTone.Warning ? "Air quality fair" : "Air quality poor";
        }

        private void ShowWeather(WeatherData data)
        {
            outdoorTemperature.text = $"{UiFormat.Whole(data.TemperatureC)} °C";
            condition.text = data.Label;
            outdoorHumidity.text = $"Humidity {UiFormat.Whole(data.HumidityPercent)}%";
            place.text = app.Weather.PlaceName;
            DateTime time = app.Weather.FetchedAt;
            updated.text = time == default ? "" : "Updated " + time.ToString("HH:mm", CultureInfo.InvariantCulture);
            cached.EnableInClassList("hidden", !data.FromCache);

            if (weatherIconClass != null) weatherIcon.RemoveFromClassList(weatherIconClass);
            weatherIconClass = WeatherIcons.ClassFor(data.IconKey);
            weatherIcon.AddToClassList(weatherIconClass);
        }
    }
}
