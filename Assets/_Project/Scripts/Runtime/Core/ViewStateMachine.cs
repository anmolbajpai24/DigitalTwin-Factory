using System;
using Kloudspot.DigitalTwin.Facility;

namespace Kloudspot.DigitalTwin.Core
{
    // Plain C#, so every transition rule can be tested without a scene.
    public sealed class ViewStateMachine
    {
        private ViewState returnState = ViewState.Overview;

        public ViewState State { get; private set; } = ViewState.Overview;
        public ZoneId Zone { get; private set; }
        public int CctvIndex { get; private set; } = -1;
        public bool IsRoofOpen => State != ViewState.Overview;

        public event Action<ViewChange> Changed;

        public void GoHome() => MoveTo(ViewState.Overview, Zone, -1);

        public void ShowInterior() => MoveTo(ViewState.Interior, Zone, -1);

        public void ToggleRoof()
        {
            if (IsRoofOpen) GoHome();
            else ShowInterior();
        }

        public void ShowZone(ZoneId zone) => MoveTo(ViewState.Zone, zone, -1);

        public void ShowCctv(int index)
        {
            if (index < 0) return;
            if (State != ViewState.Cctv) returnState = State;
            MoveTo(ViewState.Cctv, Zone, index);
        }

        public void CycleCctv(int cameraCount)
        {
            if (cameraCount <= 0) return;
            ShowCctv((CctvIndex + 1) % cameraCount);
        }

        public void Back()
        {
            switch (State)
            {
                case ViewState.Cctv:
                    MoveTo(returnState, Zone, -1);
                    break;
                case ViewState.Zone:
                    ShowInterior();
                    break;
                case ViewState.Interior:
                    GoHome();
                    break;
            }
        }

        private void MoveTo(ViewState state, ZoneId zone, int cctvIndex)
        {
            if (state == State && zone == Zone && cctvIndex == CctvIndex) return;

            ViewState previous = State;
            State = state;
            Zone = zone;
            CctvIndex = cctvIndex;
            Changed?.Invoke(new ViewChange(previous, state, zone, cctvIndex));
        }
    }
}
