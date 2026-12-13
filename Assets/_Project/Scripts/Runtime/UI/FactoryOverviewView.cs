using System;
using Kloudspot.DigitalTwin.Facility;
using Kloudspot.DigitalTwin.Telemetry;
using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    public sealed class FactoryOverviewView : IDisposable
    {
        private const float HealthyEfficiency = 85f;

        private readonly FacilityModel model;
        private readonly PanelHeader header;
        private readonly KpiTile production;
        private readonly KpiTile efficiency;
        private readonly KpiTile power;
        private readonly KpiTile alerts;
        private readonly Label progressText;
        private readonly OccupancySlider progressBar;
        private readonly DonutChart donut;
        private readonly Label running;
        private readonly Label idle;
        private readonly Label fault;
        private readonly Label offline;
        private readonly BarChart zoneChart;

        private readonly string[] zoneNames = Enum.GetNames(typeof(ZoneId));
        private readonly float[] zoneOutput;

        public FactoryOverviewView(VisualElement root, FacilityModel model, Action close)
        {
            this.model = model;
            header = root.Q<PanelHeader>("header");
            production = root.Q<KpiTile>("kpi-production");
            efficiency = root.Q<KpiTile>("kpi-efficiency");
            power = root.Q<KpiTile>("kpi-power");
            alerts = root.Q<KpiTile>("kpi-alerts");
            progressText = root.Q<Label>("progress-text");
            progressBar = root.Q<OccupancySlider>("progress-bar");
            donut = root.Q<DonutChart>("status-donut");
            running = root.Q<Label>("count-running");
            idle = root.Q<Label>("count-idle");
            fault = root.Q<Label>("count-fault");
            offline = root.Q<Label>("count-offline");
            zoneChart = root.Q<BarChart>("zone-chart");
            zoneOutput = new float[zoneNames.Length];

            header.CloseClicked += close;
            model.Changed += Refresh;
            Refresh();
        }

        public void Dispose() => model.Changed -= Refresh;

        private void Refresh()
        {
            TelemetrySnapshot data = model.Snapshot;

            header.Tone = data.EfficiencyPercent >= HealthyEfficiency ? StatusTone.Good : StatusTone.Warning;
            production.Value = $"{UiFormat.Whole(data.ProductionPcs)} pcs";
            efficiency.Value = $"{UiFormat.Whole(data.EfficiencyPercent)}%";
            power.Value = $"{UiFormat.Whole(data.PowerKw)} kW";
            alerts.Value = UiFormat.Whole(data.ActiveAlerts);

            float progress = data.TargetPcs > 0 ? (float)data.ProductionPcs / data.TargetPcs : 0f;
            progressText.text = $"Today: {UiFormat.Whole(data.ProductionPcs)} / {UiFormat.Whole(data.TargetPcs)} pcs ({UiFormat.Whole(progress * 100f)}%)";
            progressBar.Fill = progress;

            int runningCount = model.Count(MachineStatus.Running);
            int idleCount = model.Count(MachineStatus.Idle);
            int faultCount = model.Count(MachineStatus.Fault);
            int offlineCount = model.Count(MachineStatus.Offline);
            donut.SetValues(runningCount, idleCount, faultCount, offlineCount);
            donut.CentreValue = UiFormat.Whole(model.MachineCount);
            running.text = UiFormat.Whole(runningCount);
            idle.text = UiFormat.Whole(idleCount);
            fault.text = UiFormat.Whole(faultCount);
            offline.text = UiFormat.Whole(offlineCount);

            for (int i = 0; i < zoneOutput.Length; i++) zoneOutput[i] = data.Zone((ZoneId)i).OutputPerHour;
            zoneChart.SetData(zoneOutput, zoneNames);
        }
    }
}
