namespace Fanex.Data
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Reflection;

    public static class ObjectExtensions
    {
        private static readonly ConcurrentDictionary<Type, Dictionary<string, PropertyMap>> PropertyMapsCache
            = new ConcurrentDictionary<Type, Dictionary<string, PropertyMap>>();

        public static Dictionary<string, PropertyMap> GetPropertyMaps(this Type type)
        {
            if (!PropertyMapsCache.TryGetValue(type, out var propertyMaps))
            {
                propertyMaps = FilterPropertyMaps(type);
                PropertyMapsCache[type] = propertyMaps;
            }

            return propertyMaps;
        }

#pragma warning disable S4225 // Extension methods should not extend "object"

        public static object GetPropertyValue(this object target, PropertyInfo property)
            => property.GetValue(target, BindingFlags.Default, null, null, CultureInfo.InvariantCulture);

        public static void SetPropertyValue(
            this object target,
            PropertyInfo property,
            object value,
            Type targetType = null)
        {
            var propertySetter = property.GetSetMethod(true);

            if (propertySetter != null)
            {
                propertySetter.Invoke(
                    target,
                    BindingFlags.Default,
                    null,
                    new[] { value },
                    CultureInfo.InvariantCulture);
            }
            else
            {
                var fieldName = $"<{property.Name}>i__Field";
                var type = targetType ?? target.GetType();
                var fieldInfo = type.GetField(fieldName, BindingFlags.IgnoreCase | BindingFlags.NonPublic | BindingFlags.Instance);
                var fieldSetter = fieldInfo.GetSetter();

                fieldSetter(target, value);
            }
        }

#pragma warning restore S4225 // Extension methods should not extend "object"

        private static Dictionary<string, PropertyMap> FilterPropertyMaps(IReflect type)
        {
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var propertyMaps = new Dictionary<string, PropertyMap>(StringComparer.OrdinalIgnoreCase);

            foreach (var property in properties)
            {
                var map = Attribute.GetCustomAttribute(property, typeof(SpParamAttribute)) as SpParamAttribute;

                if (map?.Ignored != true)
                {
                    var mappedName = string.IsNullOrWhiteSpace(map?.SqlParamName) ? property.Name : map.SqlParamName;

                    propertyMaps.Add(mappedName, new PropertyMap(property, map?.ForcePassingNull));
                }
            }

            return propertyMaps;
        }
    }
}