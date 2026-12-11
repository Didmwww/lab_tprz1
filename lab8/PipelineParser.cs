using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace PowerShellTerminal.Lab8
{
    public class PipelineParser
    {
        private static readonly HashSet<string> ComparisonOperators =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "-eq", "-ne", "-gt", "-ge", "-lt", "-le", "-like"
            };

        public IPipelineExpression Parse(string commandLine)
        {
            if (string.IsNullOrWhiteSpace(commandLine))
            {
                throw new PipelineSyntaxException("Порожній конвеєр");
            }

            List<string> stages = SplitPipeline(commandLine);
            IPipelineExpression expression = new CmdletExpression(stages[0].Trim());

            foreach (string stage in stages.Skip(1))
            {
                List<string> tokens = Tokenize(stage);
                string cmdlet = tokens[0];
                List<string> args = tokens.Skip(1).ToList();

                switch (cmdlet.ToLowerInvariant())
                {
                    case "where-object":
                    case "where":
                    case "?":
                        expression = new WhereObjectExpression(expression, ParseCondition(args));
                        break;
                    case "sort-object":
                    case "sort":
                        expression = ParseSort(expression, args);
                        break;
                    case "select-object":
                    case "select":
                        expression = ParseSelect(expression, args);
                        break;
                    default:
                        throw new PipelineSyntaxException($"Командлет '{cmdlet}' не підтримується в конвеєрі");
                }
            }

            return expression;
        }

        private static IConditionExpression ParseCondition(List<string> args)
        {
            if (args.Count == 1 && args[0].StartsWith("{"))
            {
                args = Tokenize(args[0].Trim('{', '}'));
            }

            int position = 0;
            IConditionExpression result = ParseComparison(args, ref position);

            while (position < args.Count)
            {
                string logical = args[position++].ToLowerInvariant();
                IConditionExpression right = ParseComparison(args, ref position);
                switch (logical)
                {
                    case "-and":
                        result = new AndExpression(result, right);
                        break;
                    case "-or":
                        result = new OrExpression(result, right);
                        break;
                    default:
                        throw new PipelineSyntaxException($"Очікувався -and або -or, отримано '{logical}'");
                }
            }

            return result;
        }

        private static IConditionExpression ParseComparison(List<string> args, ref int position)
        {
            if (position + 2 >= args.Count)
            {
                throw new PipelineSyntaxException("Неповна умова Where-Object: очікується <Властивість> <оператор> <значення>");
            }

            string property = args[position];
            if (property.StartsWith("$_.", StringComparison.Ordinal))
            {
                property = property.Substring(3);
            }

            string op = args[position + 1];
            if (!ComparisonOperators.Contains(op))
            {
                throw new PipelineSyntaxException($"Невідомий оператор порівняння '{op}'");
            }

            string value = args[position + 2];
            position += 3;
            return new ComparisonExpression(property, op, value);
        }

        private static IPipelineExpression ParseSort(IPipelineExpression source, List<string> args)
        {
            bool descending = args.Any(a => a.Equals("-Descending", StringComparison.OrdinalIgnoreCase));
            string property = args.FirstOrDefault(a => !a.StartsWith("-"))
                ?? throw new PipelineSyntaxException("Sort-Object: не вказано властивість");
            return new SortObjectExpression(source, property, descending);
        }

        private static IPipelineExpression ParseSelect(IPipelineExpression source, List<string> args)
        {
            var properties = new List<string>();
            int? first = null;

            for (int i = 0; i < args.Count; i++)
            {
                if (args[i].Equals("-First", StringComparison.OrdinalIgnoreCase))
                {
                    if (i + 1 >= args.Count ||
                        !int.TryParse(args[i + 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int n))
                    {
                        throw new PipelineSyntaxException("Select-Object: після -First очікується число");
                    }

                    first = n;
                    i++;
                }
                else if (args[i].Equals("-Property", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                else
                {
                    properties.AddRange(args[i].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
                }
            }

            return new SelectObjectExpression(source, properties, first);
        }

        private static List<string> SplitPipeline(string commandLine)
        {
            var stages = new List<string>();
            var current = new StringBuilder();
            int braces = 0;
            bool inQuotes = false;

            foreach (char c in commandLine)
            {
                if (c == '"' || c == '\'') inQuotes = !inQuotes;
                if (!inQuotes && c == '{') braces++;
                if (!inQuotes && c == '}') braces--;

                if (c == '|' && braces == 0 && !inQuotes)
                {
                    stages.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            stages.Add(current.ToString());
            if (stages.Any(string.IsNullOrWhiteSpace))
            {
                throw new PipelineSyntaxException("Порожній елемент конвеєра біля символу '|'");
            }

            return stages;
        }

        private static List<string> Tokenize(string text)
        {
            var tokens = new List<string>();
            var current = new StringBuilder();
            int braces = 0;
            char quote = '\0';

            foreach (char c in text.Trim())
            {
                if (quote != '\0')
                {
                    if (c == quote) quote = '\0';
                    else current.Append(c);
                    continue;
                }

                if ((c == '"' || c == '\'') && braces == 0)
                {
                    quote = c;
                    continue;
                }

                if (c == '{') braces++;
                if (c == '}') braces--;

                if (char.IsWhiteSpace(c) && braces == 0)
                {
                    if (current.Length > 0)
                    {
                        tokens.Add(current.ToString());
                        current.Clear();
                    }
                }
                else
                {
                    current.Append(c);
                }
            }

            if (current.Length > 0) tokens.Add(current.ToString());
            return tokens;
        }
    }
}
