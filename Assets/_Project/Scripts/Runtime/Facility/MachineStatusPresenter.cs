using System.Collections.Generic;
using Kloudspot.DigitalTwin.Telemetry;
using UnityEngine;

namespace Kloudspot.DigitalTwin.Facility
{
    public sealed class MachineStatusPresenter : MonoBehaviour
    {
        private readonly List<MachineStatusLamp> lamps = new();
        private FacilityModel model;

        public IReadOnlyList<MachineStatusLamp> Lamps => lamps;

        public void Bind(FacilityModel facilityModel, IReadOnlyList<Transform> machines)
        {
            Unbind();
            model = facilityModel;

            foreach (Transform machine in machines)
            {
                if (!machine.TryGetComponent(out MachineStatusLamp lamp)) lamp = machine.gameObject.AddComponent<MachineStatusLamp>();
                if (lamp.HasLamp) lamps.Add(lamp);
            }

            model.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy() => Unbind();

        private void Unbind()
        {
            if (model != null) model.Changed -= Refresh;
            model = null;
            lamps.Clear();
        }

        private void Refresh()
        {
            foreach (MachineStatusLamp lamp in lamps) lamp.Show(model.StatusOf(lamp.name));
        }
    }
}
