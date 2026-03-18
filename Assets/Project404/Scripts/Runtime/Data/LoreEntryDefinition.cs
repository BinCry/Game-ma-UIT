using UnityEngine;

namespace Project404.Runtime.Data
{
    [CreateAssetMenu(fileName = "LoreEntryDefinition", menuName = "Project404/Definitions/Lore Entry")]
    public class LoreEntryDefinition : Project404Definition
    {
        [SerializeField] private string title;
        [SerializeField] [TextArea(5, 12)] private string body;
        [SerializeField] private string chapterId;

        public string Title => title;
        public string Body => body;
        public string ChapterId => chapterId;
    }
}
