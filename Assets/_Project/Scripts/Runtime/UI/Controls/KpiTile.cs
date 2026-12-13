using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    [UxmlElement]
    public sealed partial class KpiTile : VisualElement
    {
        private readonly IconElement icon = new();
        private readonly Label value = new();
        private readonly Label caption = new();

        public KpiTile()
        {
            AddToClassList("kpi");
            icon.AddToClassList("kpi__icon");
            value.AddToClassList("kpi__value");
            value.AddToClassList("w-600");
            caption.AddToClassList("kpi__caption");
            Add(icon);
            Add(value);
            Add(caption);
        }

        [UxmlAttribute]
        public string Icon
        {
            get => icon.Icon;
            set => icon.Icon = value;
        }

        [UxmlAttribute]
        public string Value
        {
            get => value.text;
            set => this.value.text = value;
        }

        [UxmlAttribute]
        public string Caption
        {
            get => caption.text;
            set => caption.text = value;
        }
    }
}
