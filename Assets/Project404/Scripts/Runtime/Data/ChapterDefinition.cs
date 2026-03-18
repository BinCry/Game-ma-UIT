using System;
using UnityEngine;

namespace Project404.Runtime.Data
{
    [CreateAssetMenu(fileName = "ChapterDefinition", menuName = "Project404/Definitions/Chapter")]
    public class ChapterDefinition : Project404Definition
    {
        [Serializable]
        public struct CheckpointDefinition
        {
            public string checkpointId;
            public string label;
            public string spawnPointId;
            public bool autosave;
        }

        [SerializeField] private string chapterName;
        [SerializeField] [TextArea(2, 6)] private string synopsis;
        [SerializeField] private string sceneName;
        [SerializeField] private string nextChapterId;
        [SerializeField] private ObjectiveDefinition[] objectives = Array.Empty<ObjectiveDefinition>();
        [SerializeField] private CheckpointDefinition[] checkpoints = Array.Empty<CheckpointDefinition>();

        public string ChapterName => chapterName;
        public string Synopsis => synopsis;
        public string SceneName => sceneName;
        public string NextChapterId => nextChapterId;
        public ObjectiveDefinition[] Objectives => objectives;
        public CheckpointDefinition[] Checkpoints => checkpoints;
    }
}
