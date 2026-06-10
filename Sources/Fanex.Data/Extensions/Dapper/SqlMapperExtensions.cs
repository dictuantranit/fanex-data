namespace Fanex.Data
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using Dapper;

    public delegate void SetTypeMapStrategyDelegate(IDictionary<string, string> columnMaps, Type type);

    public static class SqlMapperExtensions
    {
        private static readonly ConcurrentDictionary<Type, CustomTypeMap> TypeMapCache = new ConcurrentDictionary<Type, CustomTypeMap>();

        public static void SetTypeMaps(IDictionary<string, string> columnMaps, params Type[] types)
        {
            if (types == null)
            {
                throw new ArgumentNullException(nameof(types));
            }

            if (columnMaps == null || columnMaps.Count == 0 || types.Length == 0)
            {
                return;
            }

            foreach (var type in types)
            {
                if (TypeMapCache.TryGetValue(type, out var cachedTypeMap))
                {
                    cachedTypeMap.ExtendCustomMapping(columnMaps);
                }
                else
                {
                    var typeMap = new CustomTypeMap(type, columnMaps);

                    SqlMapper.SetTypeMap(type, typeMap);
                    TypeMapCache.TryAdd(type, typeMap);
                }
            }
        }
    }
}