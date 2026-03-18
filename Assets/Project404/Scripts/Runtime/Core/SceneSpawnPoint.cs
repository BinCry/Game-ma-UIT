using UnityEngine;

namespace Project404.Runtime.Core
{
    public class SceneSpawnPoint : MonoBehaviour
    {
        [SerializeField] private string spawnPointId = "Default";

        public string SpawnPointId => spawnPointId;
    }
}
