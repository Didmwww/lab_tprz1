using System;
using System.Net;
using System.Threading.Tasks;
using PowerShellTerminal.Lab9.Client;
using PowerShellTerminal.Lab9.Server;

namespace PowerShellTerminal.Lab9
{
    public class Lab9ClientServerDemo
    {
        public static async Task RunAsync()
        {
            var server = new TerminalServer(IPAddress.Loopback, 5055, new CommandProcessor(new SessionStore()));
            server.Start();

            using (var mainClient = new TerminalClient("tab-main"))
            using (var buildClient = new TerminalClient("tab-build"))
            {
                await mainClient.ConnectAsync("127.0.0.1", server.Port);
                await buildClient.ConnectAsync("127.0.0.1", server.Port);

                var mainTab = new ClientConsoleView(mainClient, "Main");
                var buildTab = new ClientConsoleView(buildClient, "Build");

                await mainTab.InitializeAsync();
                await buildTab.InitializeAsync();

                await mainTab.RunAsync("Set-Location C:\\Projects\\PowerShellTerminal");
                await buildTab.RunAsync("cd D:\\Builds");
                await mainTab.RunAsync("Get-Location");
                await buildTab.RunAsync("Get-Location");
                await buildTab.RunAsync("Write-Output \"Build started\"");
                await mainTab.RunAsync("Remove-Everything -Force");
                await mainTab.ShowHistoryAsync();
            }

            await Task.Delay(100);
            await server.StopAsync();
        }

        public static void Run()
        {
            RunAsync().GetAwaiter().GetResult();
        }
    }
}
