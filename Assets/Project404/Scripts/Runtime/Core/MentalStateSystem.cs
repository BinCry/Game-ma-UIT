using System;
using UnityEngine;

namespace Project404.Runtime.Core
{
    public class MentalStateSystem : MonoBehaviour
    {
        [SerializeField] private float maxStability = 100f;
        [SerializeField] private float recoveryPerSecond = 1.5f;

        public event Action<float> StabilityChanged;

        public float CurrentStability { get; private set; } = 100f;

        private void Update()
        {
            if (CurrentStability < maxStability)
            {
                Recover(recoveryPerSecond * Time.deltaTime);
            }
        }

        public void Restore(float value)
        {
            CurrentStability = Mathf.Clamp(value, 0f, maxStability);
            StabilityChanged?.Invoke(CurrentStability);
        }

        public void ApplyStress(float amount)
        {
            if (amount <= 0f)
            {
                return;
            }

            CurrentStability = Mathf.Clamp(CurrentStability - amount, 0f, maxStability);
            StabilityChanged?.Invoke(CurrentStability);
        }

        public void Recover(float amount)
        {
            if (amount <= 0f)
            {
                return;
            }

            var previous = CurrentStability;
            CurrentStability = Mathf.Clamp(CurrentStability + amount, 0f, maxStability);
            if (!Mathf.Approximately(previous, CurrentStability))
            {
                StabilityChanged?.Invoke(CurrentStability);
            }
        }

        public float GetStress01()
        {
            return 1f - (CurrentStability / maxStability);
        }
    }
}
