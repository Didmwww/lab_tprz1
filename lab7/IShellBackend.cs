namespace PowerShellTerminal.Lab7
{
    public interface IShellBackend
    {
        string EngineName { get; }
        string Version { get; }
        ShellOutput Execute(string commandLine);
    }
}
