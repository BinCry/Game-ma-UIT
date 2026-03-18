using System;
using UnityEngine;

namespace Project404.Runtime.Data
{
    [CreateAssetMenu(fileName = "TerminalCommandDefinition", menuName = "Project404/Definitions/Terminal Command")]
    public class TerminalCommandDefinition : Project404Definition
    {
        [SerializeField] private string commandText = "help";
        [SerializeField] private string[] aliases = Array.Empty<string>();
        [SerializeField] [TextArea(2, 4)] private string description;
        [SerializeField] private string requiredObjectiveId;
        [SerializeField] private string targetPuzzleId;
        [SerializeField] private string completesObjectiveId;
        [SerializeField] private string revealsLoreId;
        [SerializeField] private string triggerEndingId;
        [SerializeField] private string successResponse = "OK";
        [SerializeField] private string failureResponse = "Command failed.";

        public string CommandText => commandText;
        public string[] Aliases => aliases;
        public string Description => description;
        public string RequiredObjectiveId => requiredObjectiveId;
        public string TargetPuzzleId => targetPuzzleId;
        public string CompletesObjectiveId => completesObjectiveId;
        public string RevealsLoreId => revealsLoreId;
        public string TriggerEndingId => triggerEndingId;
        public string SuccessResponse => successResponse;
        public string FailureResponse => failureResponse;
    }
}
