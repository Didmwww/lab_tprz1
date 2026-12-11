using System;

namespace PowerShellTerminal.Lab7
{
    public abstract class TerminalView
    {
        protected IShellBackend Backend;

        protected TerminalView(IShellBackend backend)
        {
            Backend = backend ?? throw new ArgumentNullException(nameof(backend));
        }

        public void SwitchBackend(IShellBackend backend)
        {
            Backend = backend ?? throw new ArgumentNullException(nameof(backend));
            Console.WriteLine($"{Header()} рушій змінено на {Backend.EngineName} {Backend.Version}");
        }

        public void RunCommand(string commandLine)
        {
            ShellOutput output = Backend.Execute(commandLine);
            Render(commandLine, output);
        }

        protected abstract string Header();

        protected abstract void Render(string commandLine, ShellOutput output);
    }
}
