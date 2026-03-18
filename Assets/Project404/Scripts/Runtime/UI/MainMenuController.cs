using Project404.Runtime.Core;
using UnityEngine;

namespace Project404.Runtime.UI
{
    public class MainMenuController : MonoBehaviour
    {
        public void StartNewGame()
        {
            GameFlowManager.Instance?.StartNewGame();
        }

        public void LoadExistingGame()
        {
            if (GameFlowManager.Instance != null && GameFlowManager.Instance.Database != null)
            {
                // The bootstrap scene already auto-loads saves, so this simply resumes.
                GameFlowManager.Instance.LoadChapterById(
                    GameFlowManager.Instance.GetComponent<CheckpointSaveService>().CurrentData.currentChapterId);
            }
        }

        public void QuitGame()
        {
            Application.Quit();
        }
    }
}
