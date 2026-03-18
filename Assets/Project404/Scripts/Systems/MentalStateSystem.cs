using System;
using UnityEngine;

namespace Project404.Systems
{
    public sealed class MentalStateSystem : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float startingMentalState = 1f;
        [SerializeField, Range(0f, 1f)] private float criticalThreshold = 0.25f;
        [SerializeField, Range(0f, 1f)] private float warningThreshold = 0.55f;
        [SerializeField] private float recoverySpeed = 1f;

        public float CurrentNormalized { get; private set; }
        public float TargetNormalized { get; private set; }
        public bool IsCritical => CurrentNormalized <= criticalThreshold;
        public bool IsWarning => CurrentNormalized <= warningThreshold;
        public event Action<float> MentalStateChanged;
        public event Action<bool> CriticalStateChanged;

        private bool lastCriticalState;

        private void Awake()
        {
            CurrentNormalized = Mathf.Clamp01(startingMentalState);
            TargetNormalized = CurrentNormalized;
            lastCriticalState = IsCritical;
        }

        private void Update()
        {
            if (Mathf.Approximately(CurrentNormalized, TargetNormalized))
            {
                return;
            }

            CurrentNormalized = Mathf.MoveTowards(CurrentNormalized, TargetNormalized, recoverySpeed * Time.deltaTime);
            EmitStateChanged();
        }

        public void SetNormalized(float value)
        {
            TargetNormalized = Mathf.Clamp01(value);
            CurrentNormalized = Mathf.Clamp01(value);
            EmitStateChanged();
        }

        public void AddStress(float amount)
        {
            SetNormalized(CurrentNormalized - Mathf.Abs(amount));
        }

        public void Recover(float amount)
        {
            SetNormalized(CurrentNormalized + Mathf.Abs(amount));
        }

        public void ApplySaveState(float normalized)
        {
            CurrentNormalized = Mathf.Clamp01(normalized);
            TargetNormalized = CurrentNormalized;
            EmitStateChanged();
        }

        public void ResetState()
        {
            SetNormalized(startingMentalState);
        }

        private void EmitStateChanged()
        {
            MentalStateChanged?.Invoke(CurrentNormalized);

            var criticalNow = IsCritical;
            if (criticalNow != lastCriticalState)
            {
                lastCriticalState = criticalNow;
                CriticalStateChanged?.Invoke(criticalNow);
            }
        }
    }
}
