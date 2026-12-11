namespace PowerShellTerminal.Lab8
{
    public class AndExpression : IConditionExpression
    {
        private readonly IConditionExpression _left;
        private readonly IConditionExpression _right;

        public AndExpression(IConditionExpression left, IConditionExpression right)
        {
            _left = left;
            _right = right;
        }

        public bool Interpret(PsObject item) => _left.Interpret(item) && _right.Interpret(item);

        public string ToSource() => $"{_left.ToSource()} -and {_right.ToSource()}";
    }
}
