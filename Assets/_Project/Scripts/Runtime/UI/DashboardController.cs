using System;
using System.Collections.Generic;
using Kloudspot.DigitalTwin.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kloudspot.DigitalTwin.UI
{
    // Owns the UI tree and decides which panels each view shows. Panels fill themselves.
    // After the Cinemachine brain has moved the camera, so markers do not lag a frame.
    [DefaultExecutionOrder(100)]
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
        private ZoneUI zoneUi;
        private InteriorView interior;
        private MarkersView markers;
        private CctvOverlayView cctv;
        private UnityEngine.Camera mainCamera;
        private readonly List<IDisposable> panels = new();

        // Panels closed with their X stay closed until the view changes.
        private readonly HashSet<VisualElement> dismissed = new();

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

            panels.Add(new FactoryOverviewView(factoryPanel, app.Facility, () => Dismiss(factoryPanel)));

            zoneUi = new ZoneUI(zonePanel, app);
            panels.Add(zoneUi);
            panels.Add(new SiteStatusView(sitePanel, app, () => Dismiss(sitePanel)));
            interior = new InteriorView(interiorPanel, app, () => Dismiss(interiorPanel));
            panels.Add(interior);

            markers = new MarkersView(root.Q("marker-layer"), app);
            markers.SetObstacles(new[] { factoryPanel, sitePanel, interiorPanel, zonePanel, root.Q("top-bar") });
            panels.Add(markers);
            cctv = new CctvOverlayView(cctvOverlay, app);
            mainCamera = UnityEngine.Camera.main;

            app.Views.Changed += HandleViewChanged;
            app.SetPointerBlocker(IsPointerOverUi);
            Apply();
        }

        private void Update()
        {
            topBar?.Tick();
            interior?.Tick();
            cctv?.Tick();
        }

        private void LateUpdate() => markers?.Update(mainCamera);

        private void OnDestroy()
        {
            topBar?.Dispose();
            foreach (IDisposable panel in panels) panel.Dispose();
            if (app != null) app.Views.Changed -= HandleViewChanged;
        }

        private void HandleViewChanged(ViewChange change)
        {
            dismissed.Clear();
            Apply();
        }

        private void Dismiss(VisualElement panel)
        {
            dismissed.Add(panel);
            Apply();
        }

        private void Show(VisualElement panel, bool wanted) => UiTransitions.SetShown(panel, wanted && !dismissed.Contains(panel));

        private void Apply()
        {
            ViewState state = app.Views.State;
            if (state == ViewState.Zone) zoneUi.Show(app.Views.Zone);
            if (state == ViewState.Cctv) cctv.Show(app.CameraCatalog[app.Views.CctvIndex]);
            markers.SetView(state);
            Show(factoryPanel, state == ViewState.Overview || state == ViewState.Interior);
            Show(sitePanel, state == ViewState.Overview);
            Show(interiorPanel, state == ViewState.Interior);
            Show(zonePanel, state == ViewState.Zone);
            Show(cctvOverlay, state == ViewState.Cctv);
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
