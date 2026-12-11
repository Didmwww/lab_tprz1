using System;

namespace PowerShellTerminal.Lab7
{
    public class Lab7BridgeDemo
    {
        public static void Run()
        {
            IShellBackend desktopEngine = new WindowsPowerShellBackend();
            IShellBackend coreEngine = new PowerShellCoreBackend();

            TerminalView mainTab = new TabTerminalView("Main", coreEngine);
            mainTab.RunCommand("$PSVersionTable.PSVersion");
            mainTab.RunCommand("Set-Location C:\\Projects && Get-Location");

            TerminalView legacyTab = new TabTerminalView("Legacy scripts", desktopEngine);
            legacyTab.RunCommand("Set-Location C:\\Projects && Get-Location");

            var split = new SplitTerminalView(SplitOrientation.Vertical, desktopEngine);
            split.RunCommand("notepad.exe");
            split.FocusPane(2);
            split.SwitchBackend(coreEngine);
            split.RunCommand("$PSVersionTable.PSVersion");
        }
    }
}
