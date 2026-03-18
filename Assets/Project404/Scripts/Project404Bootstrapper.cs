using UnityEngine;
using Project404.Systems;

namespace Project404
{
    public sealed class Project404Bootstrapper : MonoBehaviour
    {
        [SerializeField] private bool persistAcrossScenes = true;
        [SerializeField] private GameFlowManager gameFlowManager;

        private void Awake()
        {
            if (persistAcrossScenes)
            {
                DontDestroyOnLoad(gameObject);
            }

            if (gameFlowManager == null)
            {
                gameFlowManager = GetComponentInChildren<GameFlowManager>(true) ?? FindFirstObjectByType<GameFlowManager>();
            }
        }

        public void StartGame()
        {
            gameFlowManager?.StartNewGame();
        }

        public void LoadLatestCheckpoint()
        {
            gameFlowManager?.RestoreFromLatestCheckpoint();
        }

        public void BeginChapter(string chapterId)
        {
            if (gameFlowManager != null)
            {
                gameFlowManager.TryBeginChapter(chapterId);
            }
        }
    }
}
