using System;
using UnityEngine;

namespace Project404.Systems
{
    public sealed class GlitchDirector : MonoBehaviour
    {
        [SerializeField] private MentalStateSystem mentalStateSystem;
        [SerializeField, Range(0f, 1f)] private float maxGlitchIntensity = 1f;
        [SerializeField, Range(0.1f, 20f)] private float smoothingSpeed = 5f;

        public float CurrentGlitchIntensity { get; private set; }
        public float TargetGlitchIntensity { get; private set; }
        public event Action<float> GlitchIntensityChanged;

        private void Awake()
        {
            if (mentalStateSystem == null)
            {
                mentalStateSystem = FindFirstObjectByType<MentalStateSystem>();
            }
        }

        private void OnEnable()
        {
            if (mentalStateSystem != null)
            {
                mentalStateSystem.MentalStateChanged += HandleMentalStateChanged;
                HandleMentalStateChanged(mentalStateSystem.CurrentNormalized);
            }
        }

        private void OnDisable()
        {
            if (mentalStateSystem != null)
            {
                mentalStateSystem.MentalStateChanged -= HandleMentalStateChanged;
            }
        }

        private void Update()
        {
            if (Mathf.Approximately(CurrentGlitchIntensity, TargetGlitchIntensity))
            {
                return;
            }

            CurrentGlitchIntensity = Mathf.MoveTowards(CurrentGlitchIntensity, TargetGlitchIntensity, smoothingSpeed * Time.deltaTime);
            GlitchIntensityChanged?.Invoke(CurrentGlitchIntensity);
        }

        public void ApplyPulse(float amount)
        {
            TargetGlitchIntensity = Mathf.Clamp01(TargetGlitchIntensity + Mathf.Abs(amount));
            GlitchIntensityChanged?.Invoke(TargetGlitchIntensity);
        }

        public void ResetGlitch()
        {
            TargetGlitchIntensity = 0f;
            CurrentGlitchIntensity = 0f;
            GlitchIntensityChanged?.Invoke(0f);
        }

        private void HandleMentalStateChanged(float normalizedMentalState)
        {
            TargetGlitchIntensity = Mathf.Clamp01(Mathf.InverseLerp(1f, 0f, normalizedMentalState) * maxGlitchIntensity);
            GlitchIntensityChanged?.Invoke(TargetGlitchIntensity);
        }
    }
}
