using Project404.Runtime.Core;
using UnityEngine;

namespace Project404.Runtime.Gameplay
{
    public class StressZone : MonoBehaviour
    {
        [SerializeField] private float stressPerSecond = 7.5f;

        private MentalStateSystem mentalStateSystem;
        private bool playerInside;

        private void Awake()
        {
            mentalStateSystem = FindAnyObjectByType<MentalStateSystem>();
        }

        private void Update()
        {
            if (playerInside && mentalStateSystem != null)
            {
                mentalStateSystem.ApplyStress(stressPerSecond * Time.deltaTime);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                playerInside = true;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                playerInside = false;
            }
        }
    }
}
