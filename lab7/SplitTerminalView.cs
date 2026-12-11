using System;

namespace PowerShellTerminal.Lab7
{
    public enum SplitOrientation
    {
        Vertical,
        Horizontal
    }

    public class SplitTerminalView : TerminalView
    {
        private readonly SplitOrientation _orientation;
        private int _activePane = 1;

        public SplitTerminalView(SplitOrientation orientation, IShellBackend backend) : base(backend)
        {
            _orientation = orientation;
        }

        public void FocusPane(int paneNumber)
        {
            if (paneNumber != 1 && paneNumber != 2)
            {
                throw new ArgumentOutOfRangeException(nameof(paneNumber), "Доступні лише панелі 1 та 2");
            }

            _activePane = paneNumber;
        }

        protected override string Header()
        {
            string layout = _orientation == SplitOrientation.Vertical ? "ліва|права" : "верхня/нижня";
            return $"[Split {layout}, панель {_activePane}]";
        }

        protected override void Render(string commandLine, ShellOutput output)
        {
            string indent = _activePane == 1 ? string.Empty : new string(' ', 4);
            Console.WriteLine($"{indent}{Header()} ({Backend.EngineName})");
            Console.WriteLine($"{indent}PS> {commandLine}");
            foreach (string line in output.Text.Split('\n'))
            {
                Console.WriteLine($"{indent}{(output.IsSuccess ? line : "ПОМИЛКА: " + line)}");
            }

            Console.WriteLine();
        }
    }
}
