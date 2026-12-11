using System.Collections.Generic;
using System.Linq;

namespace PowerShellTerminal.Lab8
{
    public class WhereObjectExpression : IPipelineExpression
    {
        private readonly IPipelineExpression _source;
        private readonly IConditionExpression _condition;

        public WhereObjectExpression(IPipelineExpression source, IConditionExpression condition)
        {
            _source = source;
            _condition = condition;
        }

        public IEnumerable<PsObject> Interpret(PipelineContext context)
        {
            return _source.Interpret(context).Where(_condition.Interpret);
        }

        public string ToSource() => $"{_source.ToSource()} | Where-Object {{ {_condition.ToSource()} }}";
    }
}
