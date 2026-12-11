using System;
using System.Collections.Generic;

namespace PowerShellTerminal.Lab8
{
    public class PipelineContext
    {
        private readonly Dictionary<string, Func<IEnumerable<PsObject>>> _providers =
            new Dictionary<string, Func<IEnumerable<PsObject>>>(StringComparer.OrdinalIgnoreCase);

        public void RegisterCmdlet(string cmdletName, Func<IEnumerable<PsObject>> provider)
        {
            _providers[cmdletName] = provider ?? throw new ArgumentNullException(nameof(provider));
        }

        public IEnumerable<PsObject> InvokeCmdlet(string cmdletName)
        {
            if (!_providers.TryGetValue(cmdletName, out var provider))
            {
                throw new PipelineSyntaxException(
                    $"The term '{cmdletName}' is not recognized as the name of a cmdlet.");
            }

            return provider();
        }
    }
}
