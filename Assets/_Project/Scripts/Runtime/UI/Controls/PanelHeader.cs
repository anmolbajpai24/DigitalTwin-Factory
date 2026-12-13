using System;
using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    [UxmlElement]
    public sealed partial class PanelHeader : VisualElement
    {
        private readonly IconElement icon = new();
        private readonly StatusDot dot = new();
        private readonly Label title = new();

        public event Action CloseClicked;

        public PanelHeader()
        {
            AddToClassList("panel-header");
            icon.AddToClassList("panel-header__icon");
            title.AddToClassList("panel-header__title");
            title.AddToClassList("w-600");

            var close = new Button(() => CloseClicked?.Invoke()) { name = "close-button", focusable = false };
            close.AddToClassList("panel-header__close");
            close.Add(new IconElement { Icon = "x" });

            Add(icon);
            Add(dot);
            Add(title);
            Add(close);
        }

        [UxmlAttribute]
        public string Title
        {
            get => title.text;
            set => title.text = value;
        }

        [UxmlAttribute]
        public string Icon
        {
            get => icon.Icon;
            set => icon.Icon = value;
        }

        [UxmlAttribute]
        public StatusTone Tone
        {
            get => dot.Tone;
            set => dot.Tone = value;
        }
    }
}
