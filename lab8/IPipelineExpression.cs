using System.Collections.Generic;

namespace PowerShellTerminal.Lab8
{
    public interface IPipelineExpression
    {
        IEnumerable<PsObject> Interpret(PipelineContext context);
        string ToSource();
    }
}
