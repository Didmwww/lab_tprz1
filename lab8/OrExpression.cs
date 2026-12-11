namespace PowerShellTerminal.Lab8
{
    public class OrExpression : IConditionExpression
    {
        private readonly IConditionExpression _left;
        private readonly IConditionExpression _right;

        public OrExpression(IConditionExpression left, IConditionExpression right)
        {
            _left = left;
            _right = right;
        }

        public bool Interpret(PsObject item) => _left.Interpret(item) || _right.Interpret(item);

        public string ToSource() => $"{_left.ToSource()} -or {_right.ToSource()}";
    }
}
