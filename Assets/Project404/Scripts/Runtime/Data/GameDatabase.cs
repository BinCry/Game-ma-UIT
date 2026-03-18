using System.Collections.Generic;
using UnityEngine;

namespace Project404.Runtime.Data
{
    [CreateAssetMenu(fileName = "GameDatabase", menuName = "Project404/Definitions/Game Database")]
    public class GameDatabase : ScriptableObject
    {
        [SerializeField] private ChapterDefinition[] chapters;
        [SerializeField] private PuzzleDefinition[] puzzles;
        [SerializeField] private TerminalCommandDefinition[] terminalCommands;
        [SerializeField] private EncounterDefinition[] encounters;
        [SerializeField] private LoreEntryDefinition[] loreEntries;
        [SerializeField] private EndingConditionDefinition[] endings;

        private Dictionary<string, ChapterDefinition> chapterLookup;
        private Dictionary<string, PuzzleDefinition> puzzleLookup;
        private Dictionary<string, TerminalCommandDefinition> commandLookup;
        private Dictionary<string, LoreEntryDefinition> loreLookup;
        private Dictionary<string, EndingConditionDefinition> endingLookup;

        public IReadOnlyList<ChapterDefinition> Chapters => chapters;
        public IReadOnlyList<PuzzleDefinition> Puzzles => puzzles;
        public IReadOnlyList<TerminalCommandDefinition> TerminalCommands => terminalCommands;
        public IReadOnlyList<EncounterDefinition> Encounters => encounters;
        public IReadOnlyList<LoreEntryDefinition> LoreEntries => loreEntries;
        public IReadOnlyList<EndingConditionDefinition> Endings => endings;

        public ChapterDefinition GetChapter(string definitionId)
        {
            EnsureLookups();
            chapterLookup.TryGetValue(definitionId, out var definition);
            return definition;
        }

        public PuzzleDefinition GetPuzzle(string definitionId)
        {
            EnsureLookups();
            puzzleLookup.TryGetValue(definitionId, out var definition);
            return definition;
        }

        public TerminalCommandDefinition GetCommand(string definitionId)
        {
            EnsureLookups();
            commandLookup.TryGetValue(definitionId, out var definition);
            return definition;
        }

        public LoreEntryDefinition GetLore(string definitionId)
        {
            EnsureLookups();
            loreLookup.TryGetValue(definitionId, out var definition);
            return definition;
        }

        public EndingConditionDefinition GetEnding(string definitionId)
        {
            EnsureLookups();
            endingLookup.TryGetValue(definitionId, out var definition);
            return definition;
        }

        private void OnValidate()
        {
            ClearLookups();
        }

        private void EnsureLookups()
        {
            if (chapterLookup != null)
            {
                return;
            }

            chapterLookup = BuildLookup(chapters);
            puzzleLookup = BuildLookup(puzzles);
            commandLookup = BuildLookup(terminalCommands);
            loreLookup = BuildLookup(loreEntries);
            endingLookup = BuildLookup(endings);
        }

        private static Dictionary<string, T> BuildLookup<T>(IEnumerable<T> definitions) where T : Project404Definition
        {
            var lookup = new Dictionary<string, T>();
            foreach (var definition in definitions)
            {
                if (definition == null || string.IsNullOrWhiteSpace(definition.DefinitionId))
                {
                    continue;
                }

                lookup[definition.DefinitionId] = definition;
            }

            return lookup;
        }

        private void ClearLookups()
        {
            chapterLookup = null;
            puzzleLookup = null;
            commandLookup = null;
            loreLookup = null;
            endingLookup = null;
        }
    }
}
