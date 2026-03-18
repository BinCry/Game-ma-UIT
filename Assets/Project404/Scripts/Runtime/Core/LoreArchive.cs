using System.Collections.Generic;
using Project404.Runtime.Data;
using UnityEngine;

namespace Project404.Runtime.Core
{
    public class LoreArchive : MonoBehaviour
    {
        private readonly HashSet<string> unlockedLoreIds = new HashSet<string>();

        public IReadOnlyCollection<string> UnlockedLoreIds => unlockedLoreIds;

        public void Unlock(string loreId)
        {
            if (!string.IsNullOrWhiteSpace(loreId))
            {
                unlockedLoreIds.Add(loreId);
            }
        }

        public bool IsUnlocked(string loreId)
        {
            return unlockedLoreIds.Contains(loreId);
        }

        public void RestoreState(IEnumerable<string> loreIds)
        {
            unlockedLoreIds.Clear();
            foreach (var loreId in loreIds)
            {
                if (!string.IsNullOrWhiteSpace(loreId))
                {
                    unlockedLoreIds.Add(loreId);
                }
            }
        }
    }
}
