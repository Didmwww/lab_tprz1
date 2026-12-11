using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace PowerShellTerminal.Lab8
{
    public class ComparisonExpression : IConditionExpression
    {
        private readonly string _propertyName;
        private readonly string _operator;
        private readonly string _value;

        public ComparisonExpression(string propertyName, string comparisonOperator, string value)
        {
            _propertyName = propertyName;
            _operator = comparisonOperator.ToLowerInvariant();
            _value = value;
        }

        public bool Interpret(PsObject item)
        {
            object actual = item[_propertyName];

            if (_operator == "-like")
            {
                string pattern = "^" + Regex.Escape(_value).Replace("\\*", ".*").Replace("\\?", ".") + "$";
                return Regex.IsMatch(Convert.ToString(actual, CultureInfo.InvariantCulture), pattern,
                    RegexOptions.IgnoreCase);
            }

            int comparison = Compare(actual, _value);
            switch (_operator)
            {
                case "-eq": return comparison == 0;
                case "-ne": return comparison != 0;
                case "-gt": return comparison > 0;
                case "-ge": return comparison >= 0;
                case "-lt": return comparison < 0;
                case "-le": return comparison <= 0;
                default:
                    throw new PipelineSyntaxException($"Невідомий оператор порівняння '{_operator}'");
            }
        }

        private static int Compare(object actual, string expected)
        {
            if (actual is IConvertible && !(actual is string) &&
                double.TryParse(expected, NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
            {
                return Convert.ToDouble(actual, CultureInfo.InvariantCulture).CompareTo(number);
            }

            return string.Compare(Convert.ToString(actual, CultureInfo.InvariantCulture), expected,
                StringComparison.OrdinalIgnoreCase);
        }

        public string ToSource() => $"$_.{_propertyName} {_operator} '{_value}'";
    }
}
