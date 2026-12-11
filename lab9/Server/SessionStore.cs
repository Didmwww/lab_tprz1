using System.Collections.Concurrent;

namespace PowerShellTerminal.Lab9.Server
{
    public class SessionStore
    {
        private readonly ConcurrentDictionary<string, TerminalSession> _sessions =
            new ConcurrentDictionary<string, TerminalSession>();

        public int Count => _sessions.Count;

        public TerminalSession GetOrCreate(string sessionId)
        {
            return _sessions.GetOrAdd(sessionId, id => new TerminalSession(id));
        }
    }
}
