using Kloudspot.DigitalTwin.Facility;

namespace Kloudspot.DigitalTwin.Core
{
    public readonly struct ViewChange
    {
        public ViewChange(ViewState previous, ViewState current, ZoneId zone, int cctvIndex)
        {
            Previous = previous;
            Current = current;
            Zone = zone;
            CctvIndex = cctvIndex;
        }

        public ViewState Previous { get; }
        public ViewState Current { get; }

        // Only meaningful when Current is Zone.
        public ZoneId Zone { get; }

        // -1 unless Current is Cctv.
        public int CctvIndex { get; }
    }
}
