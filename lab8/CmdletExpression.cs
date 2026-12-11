using System.Collections.Generic;

namespace PowerShellTerminal.Lab8
{
    public class CmdletExpression : IPipelineExpression
    {
        private readonly string _cmdletName;

        public CmdletExpression(string cmdletName)
        {
            _cmdletName = cmdletName;
        }

        public IEnumerable<PsObject> Interpret(PipelineContext context)
        {
            return context.InvokeCmdlet(_cmdletName);
        }

        public string ToSource() => _cmdletName;
    }
}
