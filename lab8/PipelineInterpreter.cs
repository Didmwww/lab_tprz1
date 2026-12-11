using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace PowerShellTerminal.Lab8
{
    public class PipelineInterpreter
    {
        private readonly PipelineParser _parser = new PipelineParser();
        private readonly PipelineContext _context;

        public PipelineInterpreter(PipelineContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public string Execute(string commandLine)
        {
            try
            {
                IPipelineExpression expression = _parser.Parse(commandLine);
                List<PsObject> result = expression.Interpret(_context).ToList();
                return FormatTable(result);
            }
            catch (PipelineSyntaxException ex)
            {
                return $"ПОМИЛКА: {ex.Message}";
            }
        }

        private static string FormatTable(IReadOnlyList<PsObject> items)
        {
            if (items.Count == 0)
            {
                return "(немає об'єктів)";
            }

            IReadOnlyList<string> columns = items[0].PropertyNames;
            int[] widths = columns
                .Select(c => Math.Max(c.Length, items.Max(i => FormatValue(i[c]).Length)))
                .ToArray();

            var sb = new StringBuilder();
            sb.AppendLine(string.Join(" ", columns.Select((c, i) => c.PadRight(widths[i]))).TrimEnd());
            sb.AppendLine(string.Join(" ", columns.Select((c, i) => new string('-', widths[i]))));
            foreach (PsObject item in items)
            {
                sb.AppendLine(string.Join(" ", columns.Select((c, i) => FormatValue(item[c]).PadRight(widths[i]))).TrimEnd());
            }

            return sb.ToString().TrimEnd();
        }

        private static string FormatValue(object value)
        {
            return value is double d
                ? d.ToString("0.00", CultureInfo.InvariantCulture)
                : Convert.ToString(value, CultureInfo.InvariantCulture);
        }
    }
}
