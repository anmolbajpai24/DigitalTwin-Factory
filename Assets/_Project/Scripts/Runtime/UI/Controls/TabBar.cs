using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    [UxmlElement]
    public sealed partial class TabBar : VisualElement
    {
        private readonly List<Button> buttons = new();
        private string tabs = "";
        private int selected;

        public event Action<int> SelectionChanged;

        public TabBar() => AddToClassList("tab-bar");

        // Comma separated tab names
        [UxmlAttribute]
        public string Tabs
        {
            get => tabs;
            set { tabs = value ?? ""; Build(); }
        }

        [UxmlAttribute]
        public int Selected
        {
            get => selected;
            set
            {
                bool changed = selected != value;
                selected = value;
                Highlight();
                if (changed) SelectionChanged?.Invoke(selected);
            }
        }

        private void Build()
        {
            Clear();
            buttons.Clear();
            string[] names = ChartParsing.Parts(tabs);
            for (int i = 0; i < names.Length; i++)
            {
                int index = i;
                var button = new Button(() => Selected = index) { name = $"tab-{index}", text = names[i], focusable = false };
                button.AddToClassList("tab-bar__tab");
                buttons.Add(button);
                Add(button);
            }

            Highlight();
        }

        private void Highlight()
        {
            for (int i = 0; i < buttons.Count; i++) buttons[i].EnableInClassList("tab-bar__tab--selected", i == selected);
        }
    }
}
