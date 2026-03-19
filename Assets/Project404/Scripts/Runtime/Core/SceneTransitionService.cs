using System;
using System.Collections;
using Project404.Runtime.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project404.Runtime.Core
{
    public class SceneTransitionService : MonoBehaviour
    {
        public event Action<string> SceneLoaded;

        public void LoadScene(string sceneName, string spawnPointId = "Default", bool forceReload = false)
        {
            StartCoroutine(LoadSceneRoutine(sceneName, spawnPointId, forceReload));
        }

        private IEnumerator LoadSceneRoutine(string sceneName, string spawnPointId, bool forceReload)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                yield break;
            }

            if (forceReload || SceneManager.GetActiveScene().name != sceneName)
            {
                var asyncOp = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
                while (!asyncOp.isDone)
                {
                    yield return null;
                }
            }

            yield return null;
            PlacePlayerAtSpawn(spawnPointId);
            SceneLoaded?.Invoke(sceneName);
        }

        public void PlacePlayerAtSpawn(string spawnPointId)
        {
            var player = FindFirstObjectByType<PlayerController>();
            if (player == null)
            {
                return;
            }

            var spawnPoints = FindObjectsByType<SceneSpawnPoint>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (var spawnPoint in spawnPoints)
            {
                if (spawnPoint != null && spawnPoint.SpawnPointId == spawnPointId)
                {
                    player.Teleport(spawnPoint.transform.position, spawnPoint.transform.rotation);
                    var flow = GameFlowManager.Instance;
                    if (flow != null)
                    {
                        flow.GetComponent<GlitchDirector>()?.Bind(flow.GetComponent<MentalStateSystem>(), player.PlayerCamera);
                    }
                    return;
                }
            }
        }
    }
}
