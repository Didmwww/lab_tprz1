using System;
using System.Linq;
using PowerShellTerminal.Lab9.Shared;

namespace PowerShellTerminal.Lab9.Server
{
    public class CommandProcessor
    {
        private readonly SessionStore _sessions;

        public CommandProcessor(SessionStore sessions)
        {
            _sessions = sessions ?? throw new ArgumentNullException(nameof(sessions));
        }

        public TerminalResponse Process(TerminalRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.SessionId))
            {
                return TerminalResponse.Fail(Guid.Empty, "Запит без ідентифікатора сесії відхилено", string.Empty);
            }

            TerminalSession session = _sessions.GetOrCreate(request.SessionId);

            switch (request.Type)
            {
                case RequestType.Ping:
                    return TerminalResponse.Ok(request.RequestId, "pong", session.CurrentLocation);
                case RequestType.GetHistory:
                    string history = string.Join(Environment.NewLine,
                        session.GetHistory().Select((cmd, i) => $"{i + 1,3}  {cmd}"));
                    return TerminalResponse.Ok(request.RequestId, history, session.CurrentLocation);
                case RequestType.Execute:
                    return Execute(request, session);
                default:
                    return TerminalResponse.Fail(request.RequestId, $"Невідомий тип запиту {request.Type}",
                        session.CurrentLocation);
            }
        }

        private static TerminalResponse Execute(TerminalRequest request, TerminalSession session)
        {
            string command = (request.CommandText ?? string.Empty).Trim();
            if (command.Length == 0)
            {
                return TerminalResponse.Fail(request.RequestId, "Порожня команда", session.CurrentLocation);
            }

            session.AddToHistory(command);
            string[] parts = command.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            string verb = parts[0];
            string argument = parts.Length > 1 ? parts[1].Trim().Trim('"', '\'') : string.Empty;

            switch (verb.ToLowerInvariant())
            {
                case "get-location":
                case "pwd":
                    return TerminalResponse.Ok(request.RequestId, session.CurrentLocation, session.CurrentLocation);
                case "set-location":
                case "cd":
                    if (argument.Length == 0)
                    {
                        return TerminalResponse.Fail(request.RequestId, "Set-Location: не вказано шлях",
                            session.CurrentLocation);
                    }

                    session.CurrentLocation = argument;
                    return TerminalResponse.Ok(request.RequestId, string.Empty, session.CurrentLocation);
                case "get-date":
                    return TerminalResponse.Ok(request.RequestId,
                        DateTime.Now.ToString("dddd, d MMMM yyyy HH:mm:ss"), session.CurrentLocation);
                case "write-output":
                case "echo":
                    return TerminalResponse.Ok(request.RequestId, argument, session.CurrentLocation);
                case "hostname":
                    return TerminalResponse.Ok(request.RequestId, Environment.MachineName, session.CurrentLocation);
                default:
                    return TerminalResponse.Fail(request.RequestId,
                        $"The term '{verb}' is not recognized as the name of a cmdlet, function, script file, or operable program.",
                        session.CurrentLocation);
            }
        }
    }
}
