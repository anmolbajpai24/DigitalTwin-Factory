using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    // An icon chosen by name. The picture itself is a USS class, so the build picks up the texture.
    [UxmlElement]
    public sealed partial class IconElement : VisualElement
    {
        private string icon;

        public IconElement()
        {
            AddToClassList("icon");
            pickingMode = PickingMode.Ignore;
        }

        [UxmlAttribute]
        public string Icon
        {
            get => icon;
            set
            {
                if (icon == value) return;
                if (!string.IsNullOrEmpty(icon)) RemoveFromClassList("icon--" + icon);
                icon = value;
                if (!string.IsNullOrEmpty(icon)) AddToClassList("icon--" + icon);
            }
        }
    }
}
