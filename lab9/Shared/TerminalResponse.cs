using System;

namespace PowerShellTerminal.Lab9.Shared
{
    public class TerminalResponse
    {
        public Guid RequestId { get; set; }
        public bool IsSuccess { get; set; }
        public string Output { get; set; } = string.Empty;
        public string Error { get; set; } = string.Empty;
        public string CurrentLocation { get; set; } = string.Empty;
        public DateTime ServerTimeUtc { get; set; } = DateTime.UtcNow;

        public static TerminalResponse Ok(Guid requestId, string output, string location) =>
            new TerminalResponse { RequestId = requestId, IsSuccess = true, Output = output, CurrentLocation = location };

        public static TerminalResponse Fail(Guid requestId, string error, string location) =>
            new TerminalResponse { RequestId = requestId, IsSuccess = false, Error = error, CurrentLocation = location };
    }
}
