using System;
using System.Collections.Generic;
using UnityEngine;
using Project404.Data;

namespace Project404.Systems
{
    public sealed class LoreArchive : MonoBehaviour
    {
        private readonly Dictionary<string, LoreEntryDefinition> loreEntries = new Dictionary<string, LoreEntryDefinition>();
        private readonly HashSet<string> unlockedLoreIds = new HashSet<string>();

        public event Action<string> LoreUnlocked;

        public void RegisterDefinitions(IEnumerable<LoreEntryDefinition> entries)
        {
            if (entries == null)
            {
                return;
            }

            foreach (var entry in entries)
            {
                if (entry == null)
                {
                    continue;
                }

                loreEntries[entry.Id] = entry;
            }
        }

        public bool Unlock(string loreId)
        {
            if (string.IsNullOrWhiteSpace(loreId))
            {
                return false;
            }

            if (unlockedLoreIds.Add(loreId))
            {
                LoreUnlocked?.Invoke(loreId);
            }

            return true;
        }

        public bool UnlockForChapter(string chapterId)
        {
            if (string.IsNullOrWhiteSpace(chapterId))
            {
                return false;
            }

            var unlockedAny = false;
            foreach (var lore in loreEntries.Values)
            {
                if (string.Equals(lore.unlockChapterId, chapterId, StringComparison.OrdinalIgnoreCase) && Unlock(lore.Id))
                {
                    unlockedAny = true;
                }
            }

            return unlockedAny;
        }

        public bool IsUnlocked(string loreId)
        {
            return unlockedLoreIds.Contains(loreId);
        }

        public string[] GetUnlockedLoreIds()
        {
            var ids = new string[unlockedLoreIds.Count];
            var index = 0;
            foreach (var loreId in unlockedLoreIds)
            {
                ids[index++] = loreId;
            }

            return ids;
        }

        public void ApplyUnlockedLore(IEnumerable<string> loreIds)
        {
            unlockedLoreIds.Clear();
            if (loreIds == null)
            {
                return;
            }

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
