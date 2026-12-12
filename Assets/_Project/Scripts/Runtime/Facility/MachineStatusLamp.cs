using Kloudspot.DigitalTwin.Telemetry;
using UnityEngine;

namespace Kloudspot.DigitalTwin.Facility
{
    public sealed class MachineStatusLamp : MonoBehaviour
    {
        private const string LampMaterial = "Lamp_Green";
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private Color running = new(0.30f, 0.80f, 0.30f);
        [SerializeField] private Color idle = new(0.96f, 0.72f, 0f);
        [SerializeField] private Color fault = new(0.94f, 0.26f, 0.23f);
        [SerializeField] private Color offline = new(0.65f, 0.67f, 0.69f);
        [SerializeField] private float glow = 2f;

        private Renderer lampRenderer;
        private int lampSlot = -1;
        private MaterialPropertyBlock block;

        public bool HasLamp
        {
            get { Find(); return lampSlot >= 0; }
        }

        public void Show(MachineStatus status)
        {
            if (!HasLamp) return;

            Color color = status switch
            {
                MachineStatus.Running => running,
                MachineStatus.Idle => idle,
                MachineStatus.Fault => fault,
                _ => offline
            };

            // A property block on one slot tints this lamp only; the shared material is never touched.
            lampRenderer.GetPropertyBlock(block, lampSlot);
            block.SetColor(BaseColor, color);
            block.SetColor(EmissionColor, status == MachineStatus.Offline ? Color.black : color.linear * glow);
            lampRenderer.SetPropertyBlock(block, lampSlot);
        }

        private void Find()
        {
            if (block != null) return;
            block = new MaterialPropertyBlock();

            foreach (Renderer candidate in GetComponentsInChildren<Renderer>(true))
            {
                Material[] materials = candidate.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    if (materials[i] == null || materials[i].name != LampMaterial) continue;
                    lampRenderer = candidate;
                    lampSlot = i;
                    return;
                }
            }
        }
    }
}
