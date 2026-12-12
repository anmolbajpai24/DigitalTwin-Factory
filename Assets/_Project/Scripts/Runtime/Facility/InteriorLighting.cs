using UnityEngine;

namespace Kloudspot.DigitalTwin.Facility
{
    public sealed class InteriorLighting : MonoBehaviour
    {
        [SerializeField] private float fadeDuration = 0.8f;

        private Light[] lights;
        private float[] fullIntensities;
        private float level;
        private float targetLevel;

        public bool IsOn => targetLevel > 0f;
        public float Level => level;

        private void Awake() => Initialise();

        // Name comes from the brief. Calling it again with the same value changes nothing.
        public void lightSwitch(bool on)
        {
            Initialise();
            targetLevel = on ? 1f : 0f;
        }

        private void Update()
        {
            if (Mathf.Approximately(level, targetLevel)) return;
            level = Mathf.MoveTowards(level, targetLevel, Time.deltaTime / fadeDuration);
            Apply();
        }

        private void Initialise()
        {
            if (lights != null) return;

            lights = GetComponentsInChildren<Light>(true);
            fullIntensities = new float[lights.Length];
            for (int i = 0; i < lights.Length; i++) fullIntensities[i] = lights[i].intensity;
            Apply();
        }

        private void Apply()
        {
            for (int i = 0; i < lights.Length; i++)
            {
                lights[i].intensity = fullIntensities[i] * level;
                lights[i].enabled = level > 0f;
            }
        }
    }
}
