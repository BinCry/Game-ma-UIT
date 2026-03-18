using System;
using UnityEngine;
using Project404.Core;

namespace Project404.Data
{
    public abstract class Project404Definition : ScriptableObject
    {
        [SerializeField] private string id = string.Empty;

        public string Id => string.IsNullOrWhiteSpace(id) ? name : id.Trim();
    }

    [CreateAssetMenu(menuName = "Project 404/Chapter Definition", fileName = "ChapterDefinition")]
    public sealed class ChapterDefinition : Project404Definition
    {
        public string title = string.Empty;
        [TextArea(2, 8)] public string summary = string.Empty;
        public string sceneName = string.Empty;
        public string nextChapterId = string.Empty;
        public string[] activeObjectiveIds = Array.Empty<string>();
        public string[] unlockLoreIds = Array.Empty<string>();
        public string[] requiredLoreIds = Array.Empty<string>();
        public bool isCheckpointChapter = true;
    }

    [CreateAssetMenu(menuName = "Project 404/Objective Definition", fileName = "ObjectiveDefinition")]
    public sealed class ObjectiveDefinition : Project404Definition
    {
        public string title = string.Empty;
        [TextArea(2, 6)] public string description = string.Empty;
        public string[] prerequisiteObjectiveIds = Array.Empty<string>();
        public string[] rewardLoreIds = Array.Empty<string>();
        public string puzzleId = string.Empty;
        public bool isCritical = true;
    }

    [CreateAssetMenu(menuName = "Project 404/Puzzle Definition", fileName = "PuzzleDefinition")]
    public sealed class PuzzleDefinition : Project404Definition
    {
        public string title = string.Empty;
        [TextArea(2, 6)] public string description = string.Empty;
        public string[] acceptedCommandIds = Array.Empty<string>();
        public string[] prerequisiteLoreIds = Array.Empty<string>();
        public string successMessage = string.Empty;
        public string failureMessage = string.Empty;
        public PuzzleStatus defaultStatus = PuzzleStatus.Locked;
        public float sanityCost = 0.1f;
        public bool consumesTerminalBattery;
    }

    [CreateAssetMenu(menuName = "Project 404/Terminal Command Definition", fileName = "TerminalCommandDefinition")]
    public sealed class TerminalCommandDefinition : Project404Definition
    {
        public string title = string.Empty;
        [TextArea(2, 6)] public string description = string.Empty;
        public string[] aliases = Array.Empty<string>();
        public string usage = string.Empty;
        public string defaultResponse = string.Empty;
        public TerminalAccessLevel requiredAccess = TerminalAccessLevel.Student;
        public bool consumesBattery;
        public bool isHidden;
    }

    [CreateAssetMenu(menuName = "Project 404/Encounter Definition", fileName = "EncounterDefinition")]
    public sealed class EncounterDefinition : Project404Definition
    {
        public string title = string.Empty;
        [TextArea(2, 6)] public string description = string.Empty;
        public EnemyAlertState startingAlertState = EnemyAlertState.Patrol;
        public float detectionRadius = 10f;
        public float patrolRadius = 15f;
        public float chaseDuration = 12f;
        public string ambientCue = string.Empty;
        public string[] triggerChapterIds = Array.Empty<string>();
        public string[] triggerObjectiveIds = Array.Empty<string>();
    }

    [CreateAssetMenu(menuName = "Project 404/Lore Entry Definition", fileName = "LoreEntryDefinition")]
    public sealed class LoreEntryDefinition : Project404Definition
    {
        public string title = string.Empty;
        [TextArea(3, 10)] public string body = string.Empty;
        public string unlockChapterId = string.Empty;
        public string[] prerequisiteLoreIds = Array.Empty<string>();
        public bool isMissable;
    }

    [CreateAssetMenu(menuName = "Project 404/Ending Condition Definition", fileName = "EndingConditionDefinition")]
    public sealed class EndingConditionDefinition : Project404Definition
    {
        public string title = string.Empty;
        [TextArea(2, 6)] public string summary = string.Empty;
        public string sceneName = string.Empty;
        public EndingPathType endingPath = EndingPathType.None;
        public string[] requiredChapterIds = Array.Empty<string>();
        public string[] requiredLoreIds = Array.Empty<string>();
        public float minimumMentalState = 0.2f;
        public bool consumesPlayerMemory = true;
    }

    public enum TerminalAccessLevel
    {
        Guest = 0,
        Student = 1,
        Admin = 2,
        Root = 3
    }

    public enum EnemyAlertState
    {
        Dormant = 0,
        Patrol = 1,
        Investigate = 2,
        Chase = 3,
        Stunned = 4
    }
}
