using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project404.Systems
{
    public sealed class SceneTransitionService : MonoBehaviour
    {
        [SerializeField] private bool autoFocusLoadedScene = true;

        public bool IsTransitioning { get; private set; }
        public string CurrentSceneName => SceneManager.GetActiveScene().name;
        public event Action<string> SceneLoadStarted;
        public event Action<string> SceneLoadCompleted;

        public void LoadScene(string sceneName, LoadSceneMode mode = LoadSceneMode.Single, Action onCompleted = null)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogWarning("SceneTransitionService: scene name is empty.");
                onCompleted?.Invoke();
                return;
            }

            StartCoroutine(LoadSceneRoutine(sceneName, mode, onCompleted));
        }

        public void LoadScene(string sceneName, Action onCompleted)
        {
            LoadScene(sceneName, LoadSceneMode.Single, onCompleted);
        }

        public void UnloadScene(string sceneName, Action onCompleted = null)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                onCompleted?.Invoke();
                return;
            }

            StartCoroutine(UnloadSceneRoutine(sceneName, onCompleted));
        }

        private IEnumerator LoadSceneRoutine(string sceneName, LoadSceneMode mode, Action onCompleted)
        {
            IsTransitioning = true;
            SceneLoadStarted?.Invoke(sceneName);

            var asyncOperation = SceneManager.LoadSceneAsync(sceneName, mode);
            if (asyncOperation == null)
            {
                Debug.LogWarning($"SceneTransitionService: unable to load scene '{sceneName}'.");
                IsTransitioning = false;
                onCompleted?.Invoke();
                yield break;
            }

            while (!asyncOperation.isDone)
            {
                yield return null;
            }

            if (autoFocusLoadedScene)
            {
                var loadedScene = SceneManager.GetSceneByName(sceneName);
                if (loadedScene.IsValid())
                {
                    SceneManager.SetActiveScene(loadedScene);
                }
            }

            IsTransitioning = false;
            SceneLoadCompleted?.Invoke(sceneName);
            onCompleted?.Invoke();
        }

        private IEnumerator UnloadSceneRoutine(string sceneName, Action onCompleted)
        {
            IsTransitioning = true;

            var asyncOperation = SceneManager.UnloadSceneAsync(sceneName);
            if (asyncOperation == null)
            {
                IsTransitioning = false;
                onCompleted?.Invoke();
                yield break;
            }

            while (!asyncOperation.isDone)
            {
                yield return null;
            }

            IsTransitioning = false;
            onCompleted?.Invoke();
        }
    }
}
