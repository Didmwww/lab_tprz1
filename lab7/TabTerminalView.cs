using System;

namespace PowerShellTerminal.Lab7
{
    public class TabTerminalView : TerminalView
    {
        private readonly string _tabTitle;

        public TabTerminalView(string tabTitle, IShellBackend backend) : base(backend)
        {
            _tabTitle = string.IsNullOrWhiteSpace(tabTitle) ? "PowerShell" : tabTitle;
        }

        protected override string Header() => $"[Вкладка '{_tabTitle}']";

        protected override void Render(string commandLine, ShellOutput output)
        {
            Console.WriteLine($"{Header()} ({Backend.EngineName} {Backend.Version})");
            Console.WriteLine($"PS> {commandLine}");
            Console.WriteLine(output.IsSuccess ? output.Text : $"ПОМИЛКА: {output.Text}");
            Console.WriteLine();
        }
    }
}
