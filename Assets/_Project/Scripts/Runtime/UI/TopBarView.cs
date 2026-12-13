using System;
using System.Collections.Generic;
using System.Globalization;
using Kloudspot.DigitalTwin.Core;
using Kloudspot.DigitalTwin.Facility;
using Kloudspot.DigitalTwin.Weather;
using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    // Every button calls the same ViewStateMachine method as its keyboard shortcut.
    public sealed class TopBarView : IDisposable
    {
        private const string ActiveClass = "bar-button--active";
        private const string NoCamera = "Cameras";

        private readonly AppRoot app;
        private readonly Label breadcrumb;
        private readonly Label roofLabel;
        private readonly Button[] zoneButtons;
        private readonly DropdownField cameraMenu;
        private readonly VisualElement weatherIcon;
        private readonly Label weatherText;
        private readonly Label clock;

        private string weatherIconClass;
        private int shownSecond = -1;

        public TopBarView(VisualElement root, AppRoot app)
        {
            this.app = app;
            breadcrumb = root.Q<Label>("breadcrumb");
            roofLabel = root.Q<Label>("roof-label");
            cameraMenu = root.Q<DropdownField>("camera-menu");
            weatherIcon = root.Q("weather-icon");
            weatherText = root.Q<Label>("weather-text");
            clock = root.Q<Label>("clock");

            root.Q<Button>("home-button").clicked += app.Views.GoHome;
            root.Q<Button>("roof-button").clicked += app.Views.ToggleRoof;

            zoneButtons = new Button[Enum.GetValues(typeof(ZoneId)).Length];
            for (int i = 0; i < zoneButtons.Length; i++)
            {
                var zone = (ZoneId)i;
                zoneButtons[i] = root.Q<Button>($"zone-button-{i + 1}");
                zoneButtons[i].clicked += () => app.Views.ShowZone(zone);
            }

            var choices = new List<string>();
            foreach (CameraInfo camera in app.CameraCatalog) choices.Add($"{camera.ShortName}  {camera.Label}");
            cameraMenu.choices = choices;
            cameraMenu.RegisterValueChangedCallback(_ => app.Views.ShowCctv(cameraMenu.index));

            app.Weather.Updated += ShowWeather;
            if (app.Weather.HasData) ShowWeather(app.Weather.Current);
        }

        public void Dispose() => app.Weather.Updated -= ShowWeather;

        public void Refresh()
        {
            ViewStateMachine views = app.Views;
            bool inCctv = views.State == ViewState.Cctv;
            CameraInfo? camera = inCctv ? app.CameraCatalog[views.CctvIndex] : null;

            breadcrumb.text = Breadcrumbs.Build(views.State, views.Zone, camera);
            roofLabel.text = views.IsRoofOpen ? "Close roof" : "Open roof";
            for (int i = 0; i < zoneButtons.Length; i++)
            {
                zoneButtons[i].EnableInClassList(ActiveClass, views.State == ViewState.Zone && (int)views.Zone == i);
            }

            cameraMenu.SetValueWithoutNotify(inCctv ? cameraMenu.choices[views.CctvIndex] : NoCamera);
        }

        public void Tick()
        {
            DateTime now = DateTime.Now;
            if (now.Second == shownSecond) return;

            shownSecond = now.Second;
            clock.text = now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
        }

        private void ShowWeather(WeatherData data)
        {
            weatherText.text = string.Format(CultureInfo.InvariantCulture, "{0:0} °C  {1}", data.TemperatureC, data.Label);

            if (weatherIconClass != null) weatherIcon.RemoveFromClassList(weatherIconClass);
            weatherIconClass = WeatherIcons.ClassFor(data.IconKey);
            weatherIcon.AddToClassList(weatherIconClass);
        }
    }
}
