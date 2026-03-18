using System;
using System.Collections.Generic;
using Project404.Runtime.Data;

namespace Project404.Runtime.Core
{
    public interface ITerminalExecutionContext
    {
        bool IsObjectiveCompleted(string objectiveId);
        bool IsObjectiveActive(string objectiveId);
        bool TrySolvePuzzle(string puzzleId, string commandId, string[] arguments, out string output);
        void CompleteObjective(string objectiveId);
        void UnlockLore(string loreId);
        void TriggerEnding(string endingId);
    }

    public sealed class TerminalCommandProcessor
    {
        private readonly Dictionary<string, TerminalCommandDefinition> lookup =
            new Dictionary<string, TerminalCommandDefinition>(StringComparer.OrdinalIgnoreCase);

        public TerminalCommandProcessor(IEnumerable<TerminalCommandDefinition> definitions)
        {
            foreach (var definition in definitions)
            {
                if (definition == null)
                {
                    continue;
                }

                Register(definition.CommandText, definition);
                foreach (var alias in definition.Aliases)
                {
                    Register(alias, definition);
                }
            }
        }

        public TerminalExecutionResult Execute(string rawInput, ITerminalExecutionContext context)
        {
            if (string.IsNullOrWhiteSpace(rawInput))
            {
                return new TerminalExecutionResult
                {
                    success = false,
                    output = "No command entered."
                };
            }

            var tokens = rawInput.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var commandText = tokens[0].Trim();
            if (!lookup.TryGetValue(commandText, out var definition))
            {
                return new TerminalExecutionResult
                {
                    success = false,
                    normalizedCommand = commandText,
                    output = $"Unknown command: {commandText}"
                };
            }

            if (!string.IsNullOrWhiteSpace(definition.RequiredObjectiveId) &&
                !context.IsObjectiveActive(definition.RequiredObjectiveId) &&
                !context.IsObjectiveCompleted(definition.RequiredObjectiveId))
            {
                return BuildFailure(definition, "Command unavailable in the current context.");
            }

            var arguments = new string[Math.Max(0, tokens.Length - 1)];
            if (tokens.Length > 1)
            {
                Array.Copy(tokens, 1, arguments, 0, arguments.Length);
            }

            var output = definition.SuccessResponse;
            var success = true;

            if (!string.IsNullOrWhiteSpace(definition.TargetPuzzleId))
            {
                success = context.TrySolvePuzzle(
                    definition.TargetPuzzleId,
                    definition.DefinitionId,
                    arguments,
                    out output);
            }

            if (!success)
            {
                return BuildFailure(definition, string.IsNullOrWhiteSpace(output) ? definition.FailureResponse : output);
            }

            if (!string.IsNullOrWhiteSpace(definition.CompletesObjectiveId))
            {
                context.CompleteObjective(definition.CompletesObjectiveId);
            }

            if (!string.IsNullOrWhiteSpace(definition.RevealsLoreId))
            {
                context.UnlockLore(definition.RevealsLoreId);
            }

            if (!string.IsNullOrWhiteSpace(definition.TriggerEndingId))
            {
                context.TriggerEnding(definition.TriggerEndingId);
            }

            return new TerminalExecutionResult
            {
                success = true,
                commandId = definition.DefinitionId,
                normalizedCommand = definition.CommandText,
                output = string.IsNullOrWhiteSpace(output) ? definition.SuccessResponse : output
            };
        }

        private static TerminalExecutionResult BuildFailure(TerminalCommandDefinition definition, string output)
        {
            return new TerminalExecutionResult
            {
                success = false,
                commandId = definition.DefinitionId,
                normalizedCommand = definition.CommandText,
                output = output
            };
        }

        private void Register(string command, TerminalCommandDefinition definition)
        {
            if (string.IsNullOrWhiteSpace(command))
            {
                return;
            }

            lookup[command.Trim()] = definition;
        }
    }
}
