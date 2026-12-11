using System;
using System.Threading.Tasks;
using PowerShellTerminal.Lab9.Shared;

namespace PowerShellTerminal.Lab9.Client
{
    public class ClientConsoleView
    {
        private readonly TerminalClient _client;
        private readonly string _tabTitle;
        private string _location = "~";

        public ClientConsoleView(TerminalClient client, string tabTitle)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
            _tabTitle = tabTitle;
        }

        public async Task InitializeAsync()
        {
            TerminalResponse response = await _client.PingAsync();
            _location = response.CurrentLocation;
            Console.WriteLine($"[{_tabTitle}] Сесію '{_client.SessionId}' відкрито, відповідь сервера: {response.Output}");
        }

        public async Task RunAsync(string commandText)
        {
            TerminalResponse response = await _client.ExecuteAsync(commandText);
            Print(commandText, response);
        }

        public async Task ShowHistoryAsync()
        {
            TerminalResponse response = await _client.GetHistoryAsync();
            Print("Get-History", response);
        }

        private void Print(string commandText, TerminalResponse response)
        {
            lock (Console.Out)
            {
                Console.WriteLine($"[{_tabTitle}] PS {_location}> {commandText}");
                if (response.IsSuccess)
                {
                    if (response.Output.Length > 0)
                    {
                        Console.WriteLine(response.Output);
                    }
                }
                else
                {
                    Console.WriteLine($"ПОМИЛКА: {response.Error}");
                }

                _location = response.CurrentLocation;
            }
        }
    }
}
