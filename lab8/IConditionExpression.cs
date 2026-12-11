namespace PowerShellTerminal.Lab8
{
    public interface IConditionExpression
    {
        bool Interpret(PsObject item);
        string ToSource();
    }
}
