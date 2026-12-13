using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Kloudspot.DigitalTwin.Camera
{
    [RequireComponent(typeof(CinemachineOrbitalFollow))]
    public sealed class OverviewOrbitInput : MonoBehaviour
    {
        [SerializeField] private float degreesPerPixel = 0.25f;
        [SerializeField] private float zoomStep = 5f;
        [SerializeField] private float minRadius = 45f;
        [SerializeField] private float maxRadius = 120f;

        private CinemachineOrbitalFollow orbit;
        private bool dragging;

        // Set by the UI, so drags and scrolls that start on a panel leave the camera alone.
        public Func<Vector2, bool> IsPointerOverUi { get; set; }

        private void OnDisable() => dragging = false;

        private bool OverUi(Vector2 position) => IsPointerOverUi != null && IsPointerOverUi(position);

        private void Awake() => orbit = GetComponent<CinemachineOrbitalFollow>();

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;

            if (mouse.leftButton.wasPressedThisFrame) dragging = !OverUi(mouse.position.ReadValue());
            else if (!mouse.leftButton.isPressed) dragging = false;

            if (dragging)
            {
                Vector2 delta = mouse.delta.ReadValue();
                orbit.HorizontalAxis.Value = Mathf.Repeat(orbit.HorizontalAxis.Value + delta.x * degreesPerPixel + 180f, 360f) - 180f;
                orbit.VerticalAxis.Value = Mathf.Clamp(orbit.VerticalAxis.Value - delta.y * degreesPerPixel,
                    orbit.VerticalAxis.Range.x, orbit.VerticalAxis.Range.y);
            }

            // Only the direction is used: scroll magnitude differs a lot between browsers and desktop
            float scroll = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f && !OverUi(mouse.position.ReadValue()))
            {
                orbit.Radius = Mathf.Clamp(orbit.Radius - Mathf.Sign(scroll) * zoomStep, minRadius, maxRadius);
            }
        }
    }
}
