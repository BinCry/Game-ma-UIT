using System;
using UnityEngine;

namespace Project404.Runtime.Core
{
    public class MentalStateSystem : MonoBehaviour
    {
        [SerializeField] private float maxStability = 100f;
        [SerializeField] private float recoveryPerSecond = 1.5f;

        public event Action<float> StabilityChanged;
        public event Action StabilityDepleted;

        public float CurrentStability { get; private set; } = 100f;

        private bool collapseRaised;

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
            collapseRaised = CurrentStability <= 0f;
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

            if (CurrentStability <= 0f && !collapseRaised)
            {
                collapseRaised = true;
                StabilityDepleted?.Invoke();
            }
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
                if (CurrentStability > 0f)
                {
                    collapseRaised = false;
                }

                StabilityChanged?.Invoke(CurrentStability);
            }
        }

        public float GetStress01()
        {
            return 1f - (CurrentStability / maxStability);
        }
    }
}
