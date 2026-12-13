using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    // Fades and slides with the USS transition, then removes the element from layout and picking.
    public static class UiTransitions
    {
        private const string Wanted = "panel--wanted";
        private const string Hidden = "panel--hidden";
        private const int DurationMs = 220;

        public static void SetShown(VisualElement element, bool shown)
        {
            if (element.ClassListContains(Wanted) == shown) return;

            element.EnableInClassList(Wanted, shown);
            if (shown)
            {
                element.style.display = DisplayStyle.Flex;
                // One frame later, so there is a hidden style to transition from
                element.schedule.Execute(() =>
                {
                    if (element.ClassListContains(Wanted)) element.RemoveFromClassList(Hidden);
                }).ExecuteLater(16);
            }
            else
            {
                element.AddToClassList(Hidden);
                element.schedule.Execute(() =>
                {
                    if (!element.ClassListContains(Wanted)) element.style.display = DisplayStyle.None;
                }).ExecuteLater(DurationMs);
            }
        }

        public static void StartHidden(VisualElement element)
        {
            element.RemoveFromClassList(Wanted);
            element.AddToClassList(Hidden);
            element.style.display = DisplayStyle.None;
        }
    }
}
