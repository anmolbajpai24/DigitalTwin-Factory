using System;
using System.Collections.Generic;
using Kloudspot.DigitalTwin.Core;
using Kloudspot.DigitalTwin.Facility;
using Kloudspot.DigitalTwin.Telemetry;
using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    // The panel for the selected zone: production numbers on one tab, people on the other.
    public sealed class ZoneUI : IDisposable
    {
        private const int StepMinutes = 60 / ZoneTelemetry.StepsPerHour;

        private static string IconFor(ZoneId zone) => zone switch
        {
            ZoneId.Assembly => "bot",
            ZoneId.Packaging => "package",
            ZoneId.Inspection => "flask-conical",
            _ => "warehouse"
        };

        private readonly AppRoot app;
        private readonly PanelHeader header;
        private readonly VisualElement productionPage;
        private readonly VisualElement peoplePage;
        private readonly Label machines, machinesCaption, running, idle, fault;
        private readonly Label rate, rateChangeText, temperature, vibration, power;
        private readonly VisualElement rateChange;
        private readonly AreaLineChart sparkline, trend, occupancyChart;
        private readonly DropdownField range;
        private readonly Label headcount, thresholdText, footfall, peakText;
        private readonly OccupancySlider occupancy;
        private readonly BarChart peakChart;
        private readonly VisualElement cameraButtons;
        private readonly VisualElement statRow;

        private readonly int[] rangeHours = { 1, 4, 8 };
        private readonly List<int> peakIndices = new();
        private readonly List<float> hourly = new();
        private readonly List<string> hourLabels = new();
        private ZoneId zone;

        public ZoneUI(VisualElement root, AppRoot app)
        {
            this.app = app;
            header = root.Q<PanelHeader>("header");
            productionPage = root.Q("page-production");
            peoplePage = root.Q("page-people");
            machines = root.Q<Label>("machines");
            machinesCaption = root.Q<Label>("machines-caption");
            running = root.Q<Label>("running");
            idle = root.Q<Label>("idle");
            fault = root.Q<Label>("fault");
            rate = root.Q<Label>("rate");
            rateChange = root.Q("rate-change");
            rateChangeText = root.Q<Label>("rate-change-text");
            temperature = root.Q<Label>("temperature");
            vibration = root.Q<Label>("vibration");
            power = root.Q<Label>("power");
            sparkline = root.Q<AreaLineChart>("sparkline");
            trend = root.Q<AreaLineChart>("trend");
            occupancyChart = root.Q<AreaLineChart>("occupancy-chart");
            range = root.Q<DropdownField>("range");
            headcount = root.Q<Label>("headcount");
            thresholdText = root.Q<Label>("threshold-text");
            footfall = root.Q<Label>("footfall");
            peakText = root.Q<Label>("peak-text");
            occupancy = root.Q<OccupancySlider>("occupancy");
            peakChart = root.Q<BarChart>("peak-chart");
            cameraButtons = root.Q("camera-buttons");
            statRow = root.Q("stat-row");

            range.choices = new List<string> { "Last 1 Hour", "Last 4 Hours", "Last 8 Hours" };
            range.index = 0;
            range.RegisterValueChangedCallback(_ => Refresh());

            root.Q<TabBar>("tabs").SelectionChanged += SelectTab;
            SelectTab(0);

            header.CloseClicked += app.Views.Back;
            app.Facility.Changed += Refresh;
        }

        public void Dispose() => app.Facility.Changed -= Refresh;

        public void Show(ZoneId id)
        {
            zone = id;
            header.Title = $"{id} Zone";
            header.Icon = IconFor(id);
            BuildCameraButtons();
            Refresh();
        }

        private void SelectTab(int index)
        {
            productionPage.EnableInClassList("hidden", index != 0);
            peoplePage.EnableInClassList("hidden", index != 1);
        }

        private void BuildCameraButtons()
        {
            cameraButtons.Clear();
            foreach (CameraInfo camera in app.CameraCatalog)
            {
                if (!camera.TryGetZone(out ZoneId cameraZone) || cameraZone != zone) continue;

                int index = camera.Index;
                var button = new Button(() => app.Views.ShowCctv(index)) { focusable = false };
                button.AddToClassList("bar-button");
                button.Add(new IconElement { Icon = "cctv" });
                button.Add(new Label($"{camera.ShortName}  {camera.Label}") { pickingMode = PickingMode.Ignore });
                cameraButtons.Add(button);
            }
        }

        private void Refresh()
        {
            ZoneTelemetry data = app.Facility.Snapshot.Zone(zone);
            ZoneStats stats = ZoneStats.Count(app.Zones.Get(zone), app.Facility);

            header.Tone = stats.Tone(data);
            RefreshProduction(data, stats);
            RefreshPeople(data);
        }

        private void RefreshProduction(ZoneTelemetry data, ZoneStats stats)
        {
            // A zone with no machines shows no machine row rather than a line of zeros
            statRow.EnableInClassList("hidden", stats.Total == 0);
            machines.text = UiFormat.Whole(stats.Total);
            string noun = UiFormat.Machines(stats.Total);
            machinesCaption.text = stats.Offline > 0 ? $"{noun} ({stats.Offline} off)" : noun;
            running.text = UiFormat.Whole(stats.Running);
            idle.text = UiFormat.Whole(stats.Idle);
            fault.text = UiFormat.Whole(stats.Fault);

            rate.text = $"{UiFormat.Whole(data.OutputPerHour)} pcs/hr";
            bool down = data.OutputChangePercent < 0f;
            // An icon, not a text arrow: the Inter font has no triangle glyph and the web build has no fallback
            rateChangeText.text = $"{(down ? "" : "+")}{UiFormat.One(data.OutputChangePercent)}%";
            rateChange.EnableInClassList("rate__change--down", down);
            sparkline.SetData(TimeSeries.Latest(data.OutputHistory, ZoneTelemetry.StepsPerHour + 1));

            temperature.text = $"{UiFormat.One(data.TemperatureC)} °C";
            vibration.text = $"{UiFormat.Two(data.VibrationMmPerSec)} mm/s";
            power.text = $"{UiFormat.One(data.PowerKw)} kW";

            int hours = rangeHours[Math.Max(0, range.index)];
            float[] series = TimeSeries.Latest(data.OutputHistory, hours * ZoneTelemetry.StepsPerHour + 1);
            // One label per step for an hour, then hourly, then every two hours
            trend.LabelEvery = hours == 1 ? 1 : hours == 4 ? ZoneTelemetry.StepsPerHour : ZoneTelemetry.StepsPerHour * 2;
            trend.SetData(series, TimeSeries.ClockLabels(DateTime.Now, series.Length, StepMinutes));
        }

        private void RefreshPeople(ZoneTelemetry data)
        {
            int threshold = OccupancyRules.AlertThreshold(data.Capacity);
            headcount.text = $"{data.Occupancy} / {data.Capacity}";
            occupancy.Fill = (float)data.Occupancy / data.Capacity;
            occupancy.Threshold = (float)threshold / data.Capacity;
            occupancy.Tone = StatusRules.Occupancy(OccupancyRules.Level(data.Occupancy, data.Capacity));
            thresholdText.text = $"Alert above {threshold}";
            footfall.text = $"Footfall today: {UiFormat.Whole(data.FootfallToday)}";

            hourly.Clear();
            hourLabels.Clear();
            for (int i = 0; i < data.HourlyHeadcount.Count; i++)
            {
                hourly.Add(data.HourlyHeadcount[i]);
                hourLabels.Add((ZoneTelemetry.FirstShiftHour + i).ToString("00"));
            }

            peakText.text = "Peak " + TimeSeries.PeakText(data.HourlyHeadcount, ZoneTelemetry.FirstShiftHour, peakIndices);
            peakChart.SetData(hourly, hourLabels);
            peakChart.SetHighlighted(peakIndices);

            // Up to the current hour, ending on the live count. Outside the shift, show the whole day.
            int now = DateTime.Now.Hour - ZoneTelemetry.FirstShiftHour;
            if (now > 0 && now < hourly.Count)
            {
                hourly.RemoveRange(now + 1, hourly.Count - now - 1);
                hourLabels.RemoveRange(now + 1, hourLabels.Count - now - 1);
                hourly[now] = data.Occupancy;
            }

            occupancyChart.LabelEvery = 2;
            occupancyChart.SetData(hourly, hourLabels);
        }
    }
}
