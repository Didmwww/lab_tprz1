using System;
using System.Collections.Generic;
using System.Linq;

namespace PowerShellTerminal.Lab8
{
    public class SortObjectExpression : IPipelineExpression
    {
        private readonly IPipelineExpression _source;
        private readonly string _propertyName;
        private readonly bool _descending;

        public SortObjectExpression(IPipelineExpression source, string propertyName, bool descending)
        {
            _source = source;
            _propertyName = propertyName;
            _descending = descending;
        }

        public IEnumerable<PsObject> Interpret(PipelineContext context)
        {
            IEnumerable<PsObject> items = _source.Interpret(context);
            Func<PsObject, IComparable> key = item => (IComparable)item[_propertyName];
            return _descending ? items.OrderByDescending(key) : items.OrderBy(key);
        }

        public string ToSource() =>
            $"{_source.ToSource()} | Sort-Object {_propertyName}{(_descending ? " -Descending" : string.Empty)}";
    }
}
