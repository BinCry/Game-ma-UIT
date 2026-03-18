using UnityEngine;

namespace Project404.Runtime.Data
{
    [CreateAssetMenu(fileName = "EncounterDefinition", menuName = "Project404/Definitions/Encounter")]
    public class EncounterDefinition : Project404Definition
    {
        [SerializeField] private string title;
        [SerializeField] private string sceneName;
        [SerializeField] private string triggerObjectiveId;
        [SerializeField] private GameObject enemyPrefab;
        [SerializeField] private string[] spawnPointIds;
        [SerializeField] private float chaseDuration = 20f;
        [SerializeField] private float mentalDrainRate = 8f;

        public string Title => title;
        public string SceneName => sceneName;
        public string TriggerObjectiveId => triggerObjectiveId;
        public GameObject EnemyPrefab => enemyPrefab;
        public string[] SpawnPointIds => spawnPointIds;
        public float ChaseDuration => chaseDuration;
        public float MentalDrainRate => mentalDrainRate;
    }
}
