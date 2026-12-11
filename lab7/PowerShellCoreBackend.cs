using System;

namespace PowerShellTerminal.Lab7
{
    public class PowerShellCoreBackend : IShellBackend
    {
        private string _currentLocation = @"C:\Users\Dmytro";

        public string EngineName => "PowerShell 7 (pwsh.exe)";
        public string Version => "7.4.6";

        public ShellOutput Execute(string commandLine)
        {
            if (string.IsNullOrWhiteSpace(commandLine))
            {
                return ShellOutput.Fail("Порожня команда");
            }

            string command = commandLine.Trim();

            if (command.Contains("&&"))
            {
                string[] parts = command.Split(new[] { "&&" }, StringSplitOptions.RemoveEmptyEntries);
                string combined = string.Empty;
                foreach (string part in parts)
                {
                    ShellOutput partResult = Execute(part);
                    if (partResult.Text.Length > 0)
                    {
                        combined += partResult.Text + Environment.NewLine;
                    }

                    if (!partResult.IsSuccess)
                    {
                        return ShellOutput.Fail(combined.TrimEnd());
                    }
                }

                return ShellOutput.Ok(combined.TrimEnd());
            }

            if (command.Equals("$PSVersionTable.PSVersion", StringComparison.OrdinalIgnoreCase))
            {
                return ShellOutput.Ok("Major  Minor  Patch  PreReleaseLabel BuildLabel\n-----  -----  -----  --------------- ----------\n7      4      6");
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
                return ShellOutput.Ok($"Запущено процес {command} (Core edition, .NET 8)");
            }

            return ShellOutput.Ok($"[Core 7.4] {command} — виконано");
        }
    }
}
