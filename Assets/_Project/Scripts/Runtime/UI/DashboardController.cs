using Kloudspot.DigitalTwin.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    // Owns the UI tree and decides which panels each view shows. Panels fill themselves.
    [RequireComponent(typeof(UIDocument))]
    public sealed class DashboardController : MonoBehaviour
    {
        [SerializeField] private AppRoot app;

        private VisualElement root;
        private VisualElement factoryPanel;
        private VisualElement sitePanel;
        private VisualElement interiorPanel;
        private VisualElement zonePanel;
        private VisualElement cctvOverlay;
        private TopBarView topBar;

        // Start, not OnEnable: AppRoot has built the model and the UIDocument has built its tree by now.
        private void Start()
        {
            root = GetComponent<UIDocument>().rootVisualElement;
            root.pickingMode = PickingMode.Ignore;
            root.Query<TemplateContainer>().ForEach(container => container.pickingMode = PickingMode.Ignore);

            factoryPanel = root.Q("factory-panel");
            sitePanel = root.Q("site-panel");
            interiorPanel = root.Q("interior-panel");
            zonePanel = root.Q("zone-panel");
            cctvOverlay = root.Q("cctv-overlay");
            foreach (VisualElement panel in new[] { factoryPanel, sitePanel, interiorPanel, zonePanel, cctvOverlay })
            {
                UiTransitions.StartHidden(panel);
            }

            topBar = new TopBarView(root.Q("top-bar"), app);

            app.Views.Changed += HandleViewChanged;
            app.SetPointerBlocker(IsPointerOverUi);
            Apply();
        }

        private void Update() => topBar?.Tick();

        private void OnDestroy()
        {
            topBar?.Dispose();
            if (app != null) app.Views.Changed -= HandleViewChanged;
        }

        private void HandleViewChanged(ViewChange change) => Apply();

        private void Apply()
        {
            ViewState state = app.Views.State;
            UiTransitions.SetShown(factoryPanel, state == ViewState.Overview || state == ViewState.Interior);
            UiTransitions.SetShown(sitePanel, state == ViewState.Overview);
            UiTransitions.SetShown(interiorPanel, state == ViewState.Interior);
            UiTransitions.SetShown(zonePanel, state == ViewState.Zone);
            UiTransitions.SetShown(cctvOverlay, state == ViewState.Cctv);
            topBar.Refresh();
        }

        // Screen space has its origin bottom left, panels top left.
        private bool IsPointerOverUi(Vector2 screenPosition)
        {
            if (root?.panel == null) return false;

            var flipped = new Vector2(screenPosition.x, Screen.height - screenPosition.y);
            return root.panel.Pick(RuntimePanelUtils.ScreenToPanel(root.panel, flipped)) != null;
        }
    }
}
