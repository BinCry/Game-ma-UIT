using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Project404.Data;

namespace Project404.Systems
{
    public readonly struct TerminalCommandContext
    {
        public TerminalCommandContext(PhoneTerminalSystem terminal, TerminalCommandDefinition definition, string rawInput, string[] arguments, GameObject user)
        {
            Terminal = terminal;
            Definition = definition;
            RawInput = rawInput;
            Arguments = arguments ?? Array.Empty<string>();
            User = user;
        }

        public PhoneTerminalSystem Terminal { get; }
        public TerminalCommandDefinition Definition { get; }
        public string RawInput { get; }
        public string[] Arguments { get; }
        public GameObject User { get; }
    }

    public readonly struct TerminalCommandResult
    {
        public TerminalCommandResult(bool success, string message, string commandId, string[] arguments)
        {
            Success = success;
            Message = message ?? string.Empty;
            CommandId = commandId ?? string.Empty;
            Arguments = arguments ?? Array.Empty<string>();
        }

        public bool Success { get; }
        public string Message { get; }
        public string CommandId { get; }
        public string[] Arguments { get; }

        public static TerminalCommandResult SuccessResult(string commandId, string message, string[] arguments)
        {
            return new TerminalCommandResult(true, message, commandId, arguments);
        }

        public static TerminalCommandResult Fail(string message, string commandId = "", string[] arguments = null)
        {
            return new TerminalCommandResult(false, message, commandId, arguments);
        }
    }

    public sealed class PhoneTerminalSystem : MonoBehaviour
    {
        private sealed class RegisteredCommand
        {
            public TerminalCommandDefinition Definition;
            public Func<TerminalCommandContext, TerminalCommandResult> Handler;
        }

        private readonly Dictionary<string, RegisteredCommand> commands = new Dictionary<string, RegisteredCommand>(StringComparer.OrdinalIgnoreCase);

        public TerminalAccessLevel CurrentAccessLevel { get; private set; } = TerminalAccessLevel.Student;
        public event Action<TerminalCommandResult> CommandExecuted;

        public void RegisterDefinitions(IEnumerable<TerminalCommandDefinition> commandDefinitions)
        {
            if (commandDefinitions == null)
            {
                return;
            }

            foreach (var definition in commandDefinitions)
            {
                RegisterCommand(definition);
            }
        }

        public void RegisterCommand(TerminalCommandDefinition definition, Func<TerminalCommandContext, TerminalCommandResult> handler = null)
        {
            if (definition == null || string.IsNullOrWhiteSpace(definition.Id))
            {
                return;
            }

            var entry = new RegisteredCommand
            {
                Definition = definition,
                Handler = handler
            };

            RegisterKey(definition.Id, entry);

            if (definition.aliases == null)
            {
                return;
            }

            for (var index = 0; index < definition.aliases.Length; index++)
            {
                RegisterKey(definition.aliases[index], entry);
            }
        }

        public void ClearCommands()
        {
            commands.Clear();
        }

        public void SetAccessLevel(TerminalAccessLevel accessLevel)
        {
            CurrentAccessLevel = accessLevel;
        }

        public bool TryExecute(string rawInput, GameObject user, out TerminalCommandResult result)
        {
            result = TerminalCommandResult.Fail("Empty command.");
            if (string.IsNullOrWhiteSpace(rawInput))
            {
                return false;
            }

            var tokens = SplitArguments(rawInput);
            if (tokens.Length == 0)
            {
                result = TerminalCommandResult.Fail("Empty command.");
                return false;
            }

            var commandName = NormalizeToken(tokens[0]);
            if (!commands.TryGetValue(commandName, out var entry) || entry.Definition == null)
            {
                result = TerminalCommandResult.Fail($"Unknown command: {tokens[0]}");
                CommandExecuted?.Invoke(result);
                return false;
            }

            if (CurrentAccessLevel < entry.Definition.requiredAccess)
            {
                result = TerminalCommandResult.Fail("Access denied.", entry.Definition.Id, tokens.Skip(1).ToArray());
                CommandExecuted?.Invoke(result);
                return false;
            }

            var context = new TerminalCommandContext(
                this,
                entry.Definition,
                rawInput,
                tokens.Skip(1).ToArray(),
                user);

            if (entry.Handler != null)
            {
                result = entry.Handler(context);
            }
            else
            {
                result = TerminalCommandResult.SuccessResult(entry.Definition.Id, entry.Definition.defaultResponse, context.Arguments);
            }

            CommandExecuted?.Invoke(result);
            return result.Success;
        }

        public TerminalCommandResult Execute(string rawInput, GameObject user = null)
        {
            TryExecute(rawInput, user, out var result);
            return result;
        }

        private void RegisterKey(string key, RegisteredCommand entry)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return;
            }

            commands[NormalizeToken(key)] = entry;
        }

        private static string NormalizeToken(string token)
        {
            return string.IsNullOrWhiteSpace(token) ? string.Empty : token.Trim().ToLowerInvariant();
        }

        private static string[] SplitArguments(string rawInput)
        {
            var arguments = new List<string>();
            var current = new System.Text.StringBuilder();
            var inQuotes = false;

            for (var index = 0; index < rawInput.Length; index++)
            {
                var character = rawInput[index];
                if (character == '"')
                {
                    inQuotes = !inQuotes;
                    continue;
                }

                if (char.IsWhiteSpace(character) && !inQuotes)
                {
                    if (current.Length > 0)
                    {
                        arguments.Add(current.ToString());
                        current.Clear();
                    }

                    continue;
                }

                current.Append(character);
            }

            if (current.Length > 0)
            {
                arguments.Add(current.ToString());
            }

            return arguments.ToArray();
        }
    }
}
