using System;
using UnityEngine;

namespace Project404.Runtime.Data
{
    [CreateAssetMenu(fileName = "EndingConditionDefinition", menuName = "Project404/Definitions/Ending Condition")]
    public class EndingConditionDefinition : Project404Definition
    {
        [SerializeField] private string title;
        [SerializeField] [TextArea(2, 6)] private string description;
        [SerializeField] private string resultSceneName;
        [SerializeField] private string[] requiredCompletedObjectiveIds = Array.Empty<string>();

        public string Title => title;
        public string Description => description;
        public string ResultSceneName => resultSceneName;
        public string[] RequiredCompletedObjectiveIds => requiredCompletedObjectiveIds;
    }
}
