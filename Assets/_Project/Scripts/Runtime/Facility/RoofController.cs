using UnityEngine;
using UnityEngine.Playables;

namespace Kloudspot.DigitalTwin.Facility
{
    public sealed class RoofController : MonoBehaviour
    {
        private const double EndTolerance = 0.001;

        [SerializeField] private PlayableDirector director;
        [SerializeField] private PlayableAsset openTimeline;
        [SerializeField] private PlayableAsset closeTimeline;
        [SerializeField] private InteriorLighting lighting;

        private bool reversing;

        public RoofState State { get; private set; } = RoofState.Closed;

        public bool LightsOn => lighting.IsOn;

        public void Open()
        {
            if (State == RoofState.Open || State == RoofState.Opening) return;

            if (State == RoofState.Closed) PlayFromStart(openTimeline);
            else TurnAround(true);

            State = RoofState.Opening;
        }

        public void Close()
        {
            if (State == RoofState.Closed || State == RoofState.Closing) return;

            if (State == RoofState.Open) PlayFromStart(closeTimeline);
            else TurnAround(false);

            State = RoofState.Closing;
        }

        private void Update()
        {
            if (State == RoofState.Open || State == RoofState.Closed) return;

            if (reversing) StepBackwards();
            else if (director.time >= director.duration - EndTolerance) Finish(State == RoofState.Opening);
        }

        private void PlayFromStart(PlayableAsset timeline)
        {
            reversing = false;
            director.Stop();
            director.playableAsset = timeline;
            director.time = 0;
            director.Play();
            director.Evaluate();
        }

        // Mid-animation: keep the current timeline and flip its direction, so the roof never jumps.
        private void TurnAround(bool opening)
        {
            reversing = !reversing;
            if (reversing) director.Pause();
            else director.Play();

            // Signals do not fire while we scrub by hand
            lighting.lightSwitch(opening);
        }

        private void StepBackwards()
        {
            double time = director.time - Time.deltaTime;
            director.time = time > 0 ? time : 0;
            director.Evaluate();

            // Rewinding the open timeline ends closed; rewinding the close timeline ends open.
            if (time <= 0) Finish(State == RoofState.Opening);
        }

        private void Finish(bool open)
        {
            reversing = false;
            State = open ? RoofState.Open : RoofState.Closed;
            // Covers a signal skipped by a long frame
            lighting.lightSwitch(open);
        }
    }
}
