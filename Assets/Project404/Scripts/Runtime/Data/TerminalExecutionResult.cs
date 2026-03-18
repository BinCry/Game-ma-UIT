using System;

namespace Project404.Runtime.Data
{
    [Serializable]
    public struct TerminalExecutionResult
    {
        public bool success;
        public string commandId;
        public string normalizedCommand;
        public string output;
    }
}
