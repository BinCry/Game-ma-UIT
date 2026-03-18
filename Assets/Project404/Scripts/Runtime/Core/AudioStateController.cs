using UnityEngine;
using UnityEngine.Audio;

namespace Project404.Runtime.Core
{
    public class AudioStateController : MonoBehaviour
    {
        public enum MixState
        {
            Calm = 0,
            Suspense = 1,
            Chase = 2
        }

        [SerializeField] private AudioMixerSnapshot calmSnapshot;
        [SerializeField] private AudioMixerSnapshot suspenseSnapshot;
        [SerializeField] private AudioMixerSnapshot chaseSnapshot;
        [SerializeField] private float transitionSeconds = 0.5f;

        public MixState CurrentState { get; private set; } = MixState.Calm;

        public void SetState(MixState state)
        {
            CurrentState = state;

            var snapshot = state switch
            {
                MixState.Suspense => suspenseSnapshot,
                MixState.Chase => chaseSnapshot,
                _ => calmSnapshot
            };

            if (snapshot != null)
            {
                snapshot.TransitionTo(transitionSeconds);
            }
        }
    }
}
