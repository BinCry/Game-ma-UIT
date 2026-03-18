using UnityEngine;

namespace Project404.Runtime.Data
{
    [CreateAssetMenu(fileName = "ObjectiveDefinition", menuName = "Project404/Definitions/Objective")]
    public class ObjectiveDefinition : Project404Definition
    {
        [SerializeField] private string title;
        [SerializeField] [TextArea(2, 4)] private string description;
        [SerializeField] private bool optional;
        [SerializeField] private bool hiddenUntilActivated;
        [SerializeField] private bool autoActivate = true;

        public string Title => title;
        public string Description => description;
        public bool Optional => optional;
        public bool HiddenUntilActivated => hiddenUntilActivated;
        public bool AutoActivate => autoActivate;
    }
}
