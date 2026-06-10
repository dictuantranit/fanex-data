namespace Fanex.Data
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;

    internal static class DbParameterDefinitionCache
    {
        private static readonly ConcurrentDictionary<string, DbParameterDefinitionList> CachingStorage
            = new ConcurrentDictionary<string, DbParameterDefinitionList>(StringComparer.OrdinalIgnoreCase);

        public static void Clear()
            => CachingStorage.Clear();

        public static bool IsCached(DbCommandDefinition commandDefinition)
            => CachingStorage.ContainsKey(CreateHashKey(commandDefinition));

        public static DbParameterDefinitionList Retrieve(DbCommandDefinition commandDefinition)
        {
            CachingStorage.TryGetValue(CreateHashKey(commandDefinition), out var parameterDefinition);

            return parameterDefinition;
        }

        public static void Cache(DbCommandDefinition commandDefinition, IDictionary<string, DbParameterDefinition> parameterDefinitions)
            => CachingStorage[CreateHashKey(commandDefinition)] = new DbParameterDefinitionList(parameterDefinitions);

        internal static bool Remove(DbCommandDefinition commandDefinition)
            => CachingStorage.TryRemove(CreateHashKey(commandDefinition), out _);

        private static string CreateHashKey(DbCommandDefinition commandDefinition)
            => $"{commandDefinition.ReferenceRunner.ConnectionString}:{commandDefinition.StoredProcedureName}";
    }
}