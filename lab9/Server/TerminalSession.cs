using System;
using System.Collections.Generic;

namespace PowerShellTerminal.Lab9.Server
{
    public class TerminalSession
    {
        private readonly List<string> _history = new List<string>();
        private readonly object _sync = new object();

        public string SessionId { get; }
        public string CurrentLocation { get; set; } = @"C:\Users\Dmytro";
        public DateTime CreatedAtUtc { get; } = DateTime.UtcNow;

        public TerminalSession(string sessionId)
        {
            SessionId = sessionId;
        }

        public void AddToHistory(string commandText)
        {
            lock (_sync)
            {
                _history.Add(commandText);
            }
        }

        public IReadOnlyList<string> GetHistory()
        {
            lock (_sync)
            {
                return _history.ToArray();
            }
        }
    }
}
