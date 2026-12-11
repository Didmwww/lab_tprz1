namespace PowerShellTerminal.Lab7
{
    public class ShellOutput
    {
        public string Text { get; }
        public int ExitCode { get; }
        public bool IsSuccess => ExitCode == 0;

        public ShellOutput(string text, int exitCode = 0)
        {
            Text = text ?? string.Empty;
            ExitCode = exitCode;
        }

        public static ShellOutput Ok(string text) => new ShellOutput(text, 0);

        public static ShellOutput Fail(string text) => new ShellOutput(text, 1);
    }
}
