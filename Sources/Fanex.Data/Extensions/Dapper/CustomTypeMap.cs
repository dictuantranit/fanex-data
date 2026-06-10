namespace Fanex.Data
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Threading;
    using Dapper;
    using static Dapper.SqlMapper;

    internal class CustomTypeMap : ITypeMap
    {
        private readonly object lockObject = new object();
        private readonly List<IDictionary<string, string>> _pairedCustomMappings;
        private readonly DefaultTypeMap _baseTypeMap;
        private readonly Type _type;

        private Dictionary<string, string> _customMapping;

        public CustomTypeMap(Type type, IDictionary<string, string> customMapping)
        {
            _type = type;
            _baseTypeMap = new DefaultTypeMap(_type);
            _customMapping = FilterTypeSpecificCustomMapping(customMapping);
            _pairedCustomMappings = new List<IDictionary<string, string>> { customMapping };
        }

        public void ExtendCustomMapping(IDictionary<string, string> customMapping)
        {
            const int maxNumberOfRetries = 5;

            lock (lockObject)
            {
                if (_pairedCustomMappings.Any(pairedMapping => Equals(pairedMapping, customMapping)))
                {
                    return;
                }

                _pairedCustomMappings.Add(customMapping);
            }

            var filteredMapping = FilterTypeSpecificCustomMapping(customMapping);

            if (filteredMapping.All(entry => _customMapping.ContainsKey(entry.Key)))
            {
                return;
            }

            Dictionary<string, string> capturedCustomMapping;
            Dictionary<string, string> customMappingBeforeMerging;
            var retryCounter = 0;

            do
            {
                capturedCustomMapping = _customMapping;
                var mergedCustomMapping = capturedCustomMapping
                    .Concat(filteredMapping)
                    .GroupBy(entry => entry.Key, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(group => group.Key, group => group.First().Value, StringComparer.OrdinalIgnoreCase);
                customMappingBeforeMerging = Interlocked.CompareExchange(
                    ref _customMapping,
                    mergedCustomMapping,
                    capturedCustomMapping);
                retryCounter++;
            }
            while (customMappingBeforeMerging != capturedCustomMapping && retryCounter <= maxNumberOfRetries);
        }

        public ConstructorInfo FindConstructor(string[] names, Type[] types)
        {
            var mappedNames = new string[names.Length];

            for (var index = 0; index < names.Length; index++)
            {
                var columnName = names[index];

                mappedNames[index] = GetMappedName(columnName);
            }

            return _baseTypeMap.FindConstructor(mappedNames, types);
        }

        public ConstructorInfo FindExplicitConstructor()
            => _baseTypeMap.FindExplicitConstructor();

        public IMemberMap GetConstructorParameter(ConstructorInfo constructor, string columnName)
        {
            var mappedName = GetMappedName(columnName);

            return _baseTypeMap.GetConstructorParameter(constructor, mappedName);
        }

        public IMemberMap GetMember(string columnName)
        {
            var mappedName = GetMappedName(columnName);
            var memberMap = _baseTypeMap.GetMember(mappedName);

            return memberMap;
        }

        private string GetMappedName(string columnName)
        {
            _customMapping.TryGetValue(columnName, out var mappedName);

            return mappedName ?? columnName;
        }

        private Dictionary<string, string> FilterTypeSpecificCustomMapping(IDictionary<string, string> customMapping)
        {
            var filteredMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var typeName = _type.Name;

            foreach (var mappedKey in customMapping.Keys)
            {
                var typeNameSeparatorIndex = mappedKey.IndexOf(';');
                var matchedColumnName = mappedKey;

                if (typeNameSeparatorIndex >= 0)
                {
                    var mappedTypeName = mappedKey.Substring(typeNameSeparatorIndex + 1);

                    matchedColumnName = typeName == mappedTypeName ? mappedKey.Substring(0, typeNameSeparatorIndex) : null;
                }

                if (!string.IsNullOrEmpty(matchedColumnName))
                {
                    filteredMappings.Add(matchedColumnName, customMapping[mappedKey]);
                }
            }

            return filteredMappings;
        }
    }
}