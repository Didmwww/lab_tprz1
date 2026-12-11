using System.Collections.Generic;
using System.Linq;

namespace PowerShellTerminal.Lab8
{
    public class SelectObjectExpression : IPipelineExpression
    {
        private readonly IPipelineExpression _source;
        private readonly IReadOnlyList<string> _properties;
        private readonly int? _first;

        public SelectObjectExpression(IPipelineExpression source, IReadOnlyList<string> properties, int? first)
        {
            _source = source;
            _properties = properties ?? new List<string>();
            _first = first;
        }

        public IEnumerable<PsObject> Interpret(PipelineContext context)
        {
            IEnumerable<PsObject> items = _source.Interpret(context);
            if (_first.HasValue)
            {
                items = items.Take(_first.Value);
            }

            return _properties.Count == 0 ? items : items.Select(item => item.Project(_properties));
        }

        public string ToSource()
        {
            string props = _properties.Count > 0 ? " " + string.Join(",", _properties) : string.Empty;
            string first = _first.HasValue ? $" -First {_first}" : string.Empty;
            return $"{_source.ToSource()} | Select-Object{props}{first}";
        }
    }
}
