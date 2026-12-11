using System;

namespace PowerShellTerminal.Lab7
{
    public class WindowsPowerShellBackend : IShellBackend
    {
        private string _currentLocation = @"C:\Users\Dmytro";

        public string EngineName => "Windows PowerShell (powershell.exe)";
        public string Version => "5.1.22621";

        public ShellOutput Execute(string commandLine)
        {
            if (string.IsNullOrWhiteSpace(commandLine))
            {
                return ShellOutput.Fail("Порожня команда");
            }

            string command = commandLine.Trim();

            if (command.Contains("&&") || command.Contains("||"))
            {
                return ShellOutput.Fail(
                    "The token '&&' is not a valid statement separator in this version.");
            }

            if (command.Equals("$PSVersionTable.PSVersion", StringComparison.OrdinalIgnoreCase))
            {
                return ShellOutput.Ok("Major Minor Build Revision\n----- ----- ----- --------\n5     1     22621 4249");
            }

            if (command.Equals("Get-Location", StringComparison.OrdinalIgnoreCase))
            {
                return ShellOutput.Ok(_currentLocation);
            }

            if (command.StartsWith("Set-Location ", StringComparison.OrdinalIgnoreCase))
            {
                _currentLocation = command.Substring("Set-Location ".Length).Trim().Trim('"');
                return ShellOutput.Ok(string.Empty);
            }

            if (command.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            {
                return ShellOutput.Ok($"Запущено процес {command} через Start-Process (Desktop edition)");
            }

            return ShellOutput.Ok($"[Desktop 5.1] {command} — виконано");
        }
    }
}
