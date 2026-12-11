using System;

namespace PowerShellTerminal.Lab8
{
    public class PipelineSyntaxException : Exception
    {
        public PipelineSyntaxException(string message) : base(message)
        {
        }
    }
}
