using System.Linq;
using Kloudspot.DigitalTwin.Facility;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Kloudspot.DigitalTwin.Editor
{
    // Catches a renamed model object or a lost timeline binding before it shows up in a build.
    public static class SceneValidator
    {
        private const int ExpectedMachines = 22;

        [MenuItem("Tools/Digital Twin/Validate Scene")]
        public static void ValidateFromMenu()
        {
            string problems = Validate();
            if (problems.Length == 0) Debug.Log("Digital Twin scene check passed.");
            else Debug.LogError("Digital Twin scene check failed:\n" + problems);
        }

        public static string Validate()
        {
            var director = Object.FindAnyObjectByType<PlayableDirector>();
            if (director == null) return "No PlayableDirector in the scene.";

            string problems = "";
            Transform[] parts = director.transform.Cast<Transform>().ToArray();

            int machines = parts.Count(p => FacilityNaming.IsMachine(p.name));
            if (machines != ExpectedMachines) problems += $"Expected {ExpectedMachines} machines, found {machines}.\n";

            foreach (ZoneId id in System.Enum.GetValues(typeof(ZoneId)))
            {
                if (!parts.Any(p => FacilityNaming.TryGetZone(p.name, out ZoneId zone) && zone == id))
                    problems += $"Zone {id} has no objects.\n";
            }

            foreach (string name in new[] { "RoofOpen", "RoofClose" })
            {
                var timeline = AssetDatabase.LoadAssetAtPath<TimelineAsset>($"Assets/_Project/Timeline/{name}.playable");
                if (timeline == null)
                {
                    problems += $"{name}.playable is missing.\n";
                    continue;
                }

                foreach (TrackAsset track in timeline.GetOutputTracks())
                {
                    if (director.GetGenericBinding(track) == null) problems += $"{name}: track '{track.name}' is not bound.\n";
                }
            }

            return problems;
        }
    }
}
