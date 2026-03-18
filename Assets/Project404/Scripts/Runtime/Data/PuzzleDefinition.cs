using System;
using UnityEngine;

namespace Project404.Runtime.Data
{
    [CreateAssetMenu(fileName = "PuzzleDefinition", menuName = "Project404/Definitions/Puzzle")]
    public class PuzzleDefinition : Project404Definition
    {
        [SerializeField] private string title;
        [SerializeField] [TextArea(2, 6)] private string prompt;
        [SerializeField] private string[] acceptedCommandIds = Array.Empty<string>();
        [SerializeField] private string completionObjectiveId;
        [SerializeField] private string successLoreId;
        [SerializeField] private string successResponse = "Command accepted.";
        [SerializeField] private string failureResponse = "Access denied.";
        [SerializeField] private float failureMentalPenalty = 4f;
        [SerializeField] private int maxAttempts = 3;
        [SerializeField] private bool availableAtStart = true;

        public string Title => title;
        public string Prompt => prompt;
        public string[] AcceptedCommandIds => acceptedCommandIds;
        public string CompletionObjectiveId => completionObjectiveId;
        public string SuccessLoreId => successLoreId;
        public string SuccessResponse => successResponse;
        public string FailureResponse => failureResponse;
        public float FailureMentalPenalty => failureMentalPenalty;
        public int MaxAttempts => maxAttempts;
        public bool AvailableAtStart => availableAtStart;
    }
}
