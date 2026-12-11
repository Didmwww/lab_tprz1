using System;

namespace PowerShellTerminal.Lab9.Shared
{
    public class TerminalRequest
    {
        public Guid RequestId { get; set; } = Guid.NewGuid();
        public string SessionId { get; set; } = string.Empty;
        public RequestType Type { get; set; }
        public string CommandText { get; set; } = string.Empty;
    }
}
