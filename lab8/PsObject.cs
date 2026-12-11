using System;
using System.Collections.Generic;
using System.Linq;

namespace PowerShellTerminal.Lab8
{
    public class PsObject
    {
        private readonly Dictionary<string, object> _properties =
            new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

        public IReadOnlyList<string> PropertyNames { get; }

        public PsObject(params (string Name, object Value)[] properties)
        {
            foreach (var property in properties)
            {
                _properties[property.Name] = property.Value;
            }

            PropertyNames = properties.Select(p => p.Name).ToList();
        }

        public object this[string propertyName]
        {
            get
            {
                if (!_properties.TryGetValue(propertyName, out object value))
                {
                    throw new PipelineSyntaxException($"Властивість '{propertyName}' не знайдена в об'єкті");
                }

                return value;
            }
        }

        public bool HasProperty(string propertyName) => _properties.ContainsKey(propertyName);

        public PsObject Project(IEnumerable<string> propertyNames)
        {
            return new PsObject(propertyNames.Select(name => (name, this[name])).ToArray());
        }
    }
}
