namespace Fanex.Data.Tests
{
    using System;
    using System.Data.Common;
    using System.Globalization;
    using System.Linq;
    using System.Reflection;

    internal static class CommonExtensions
    {
        public static FieldInfo LookForPrivateField(this IReflect type, string fieldName)
            => type.GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);

        public static PropertyInfo SearchForNonPublicProperty(this IReflect type, string propertyName)
            => type.GetProperty(propertyName, BindingFlags.NonPublic | BindingFlags.Instance);

        public static T Construct<T>(params object[] parameters)
        {
            var constructors = typeof(T).GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance);

            return (T)constructors
                .First(constructor => constructor.GetParameters().Length == parameters.Length)
                .Invoke(BindingFlags.Default, null, parameters, CultureInfo.InvariantCulture);
        }

        public static DbCommandDefinition FakeParameterValue(this DbCommandDefinition commandDefinition, string parameterName, object value)
        {
            commandDefinition.SetParameter(parameterName, value);

            return commandDefinition;
        }

        public static DbParameter ObserveDbParameter(this DbCommandDefinition commandDefinition, string parameterName)
        {
            var addedParameters = commandDefinition.GetAddedParameters();

            return ObserveDbParameter(addedParameters, parameterName);
        }

        public static DbParameter ObserveDbParameter(this DbCommand command, string parameterName)
        {
            var parameters = new DbParameter[command.Parameters.Count];

            command.Parameters.CopyTo(parameters, 0);

            return ObserveDbParameter(parameters, parameterName);
        }

        public static DbParameter ObserveDbParameter(this DbParameter[] parameters, string parameterName)
        {
            var comparingParameterName = StandardizeParameterName(parameterName);

            return parameters.FirstOrDefault(parameter => string.Equals(comparingParameterName, parameter.ParameterName, StringComparison.OrdinalIgnoreCase));
        }

        public static DbParameter Clone(this DbParameter originalParameter)
        {
            var clonedParameter = Faker.FakeEmptyDbParameter();

            clonedParameter.ParameterName = originalParameter.ParameterName;
            clonedParameter.Value = originalParameter.Value;
            clonedParameter.DbType = originalParameter.DbType;
            clonedParameter.Direction = originalParameter.Direction;

            return clonedParameter;
        }

        public static bool DeeplyEqualTo(this DbParameter thisParameter, DbParameter otherParameter)
        {
            if (otherParameter == null)
            {
                return false;
            }

            if (ReferenceEquals(thisParameter, otherParameter))
            {
                return true;
            }

            return thisParameter.ParameterName.Equals(otherParameter.ParameterName, StringComparison.OrdinalIgnoreCase)
                && thisParameter.Direction == otherParameter.Direction
                && Equals(thisParameter.Value, otherParameter.Value)
                && thisParameter.DbType == otherParameter.DbType;
        }

        public static bool DeeplyEqualTo(this DbParameter[] thisParameters, DbParameter[] otherParameters)
        {
            if (otherParameters == null)
            {
                return false;
            }

            if (ReferenceEquals(thisParameters, otherParameters))
            {
                return true;
            }

            if (thisParameters.Length != otherParameters.Length)
            {
                return false;
            }

            var numberOfParameters = thisParameters.Length;

            for (var index = 0; index < numberOfParameters; index++)
            {
                var thisParameter = thisParameters[index];
                var otherParameter = otherParameters[index];

                if (!thisParameter.DeeplyEqualTo(otherParameter))
                {
                    return false;
                }
            }

            return true;
        }

        public static string StandardizeParameterName(this string parameterName)
        {
            switch (parameterName[0])
            {
                case '@':
                case ':':
                case '?':
                    return parameterName;

                default:
                    return '@' + parameterName;
            }
        }
    }
}