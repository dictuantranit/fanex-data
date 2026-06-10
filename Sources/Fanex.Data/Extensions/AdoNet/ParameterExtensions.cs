namespace Fanex.Data
{
    using System;
    using System.Data;

    public static class ParameterExtensions
    {
        public static bool IsOutput(this IDataParameter parameter)
            => parameter.Direction is ParameterDirection.Output or ParameterDirection.InputOutput;

        public static string GetOriginalName(this IDataParameter parameter)
            => GetOriginalParameterName(parameter?.ParameterName);

        public static object GetOriginalValue(this IDataParameter parameter)
            => parameter.Value is DBNull ? null : parameter.Value;

        public static void SetValue(this IDataParameter parameter, object value)
            => parameter.Value = value ?? DBNull.Value;

        internal static string GetOriginalParameterName(string parameterName)
        {
            if (!string.IsNullOrEmpty(parameterName))
            {
                switch (parameterName[0])
                {
                    case '@':
                    case ':':
                    case '?':
                        return parameterName.Substring(1);
                }
            }

            return parameterName;
        }
    }
}