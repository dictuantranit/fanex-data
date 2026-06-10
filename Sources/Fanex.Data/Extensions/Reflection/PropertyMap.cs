namespace Fanex.Data
{
    using System.Reflection;

    public class PropertyMap
    {
        public PropertyMap(PropertyInfo property, bool? forcePassingNull)
        {
            Property = property;
            ForcePassingNull = forcePassingNull;
        }

        public PropertyInfo Property { get; }

        public bool? ForcePassingNull { get; }
    }
}