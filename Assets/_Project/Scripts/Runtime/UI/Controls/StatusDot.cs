using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    [UxmlElement]
    public sealed partial class StatusDot : VisualElement
    {
        private StatusTone tone;

        public StatusDot()
        {
            AddToClassList("status-dot");
            pickingMode = PickingMode.Ignore;
            Apply();
        }

        [UxmlAttribute]
        public StatusTone Tone
        {
            get => tone;
            set { tone = value; Apply(); }
        }

        private void Apply()
        {
            EnableInClassList("status-dot--good", tone == StatusTone.Good);
            EnableInClassList("status-dot--warning", tone == StatusTone.Warning);
            EnableInClassList("status-dot--bad", tone == StatusTone.Bad);
            EnableInClassList("status-dot--neutral", tone == StatusTone.Neutral);
        }
    }
}
