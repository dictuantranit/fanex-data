namespace Fanex.Data.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Linq;
    using AutoFixture;
    using Fanex.Data.Tests.Mocks;
    using NSubstitute;
    using static Dapper.SqlMapper;

    internal static class Faker
    {
        public const string SplitOnColumn = "Id";

        public static readonly Fixture ThingsFaker = new Fixture();
        public static readonly string FakeConnectionAlias = ThingsFaker.Create<string>();
        public static readonly string FakeConnectionString = ThingsFaker.Create<string>();
        public static readonly string FakeSettingKey = ThingsFaker.Create<string>();
        public static readonly string FakeStoredProcedureName = ThingsFaker.Create<string>();
        public static readonly int FakeCommandTimeout = ThingsFaker.Create<int>();
        public static readonly bool FakeIgnoreRedundantParameters = ThingsFaker.Create<bool>();

        public static byte FakePositiveByte(int min = 1)
        {
            var random = new Random();
            return (byte)random.Next(min, 255);
        }

        public static Identity FakeIdentity()
            => FakeIdentity(
                FakeStoredProcedureName,
                FakeConnectionString,
                null,
                null,
                null,
                1);

        public static Identity FakeIdentity(
            string storedProcedureName,
            string connectionString,
            Type type,
            Type parametersType,
            Type[] otherTypes,
            int gridIndex)
            => CommonExtensions.Construct<Identity>(
                storedProcedureName,
                CommandType.StoredProcedure,
                connectionString,
                type,
                parametersType,
                otherTypes,
                gridIndex);

        public static DbConnection FakeConnection()
            => Substitute.ForPartsOf<DbConnection>();

        public static DbParameter FakeEmptyDbParameter()
            => Substitute.ForPartsOf<DbParameter>();

        public static DbParameter FakeDbParameter()
            => FakeDbParameter(
                ThingsFaker.Create<string>(),
                ThingsFaker.Create<DbType>(),
                ThingsFaker.Create<ParameterDirection>());

        public static DbParameter FakeDbParameter(string name)
            => FakeDbParameter(
                name,
                ThingsFaker.Create<DbType>(),
                ThingsFaker.Create<ParameterDirection>());

        public static DbParameter FakeDbParameter(ParameterDirection direction)
            => FakeDbParameter(
                ThingsFaker.Create<string>(),
                ThingsFaker.Create<DbType>(),
                direction);

        public static DbParameter FakeDbParameter(object value)
            => FakeDbParameter(
                ThingsFaker.Create<string>(),
                ThingsFaker.Create<DbType>(),
                ThingsFaker.Create<ParameterDirection>(),
                value);

        public static DbParameter FakeDbParameter(
            string name,
            DbType type,
            ParameterDirection direction,
            object value = null)
        {
            var parameter = Substitute.ForPartsOf<DbParameter>();

            parameter.ParameterName = name.StandardizeParameterName();
            parameter.DbType = type;
            parameter.Direction = direction;
            parameter.Value = value ?? DBNull.Value;

            return parameter;
        }

        public static DbParameter[] FakeRandomParametersContainingSpecificParameter(string parameterName)
        {
            var parameter = FakeDbParameter(
                parameterName,
                ThingsFaker.Create<DbType>(),
                ParameterDirection.Input);
            var randomCreatedParameters = FakeRandomParameters(null);

            randomCreatedParameters.Add(parameter);

            return randomCreatedParameters.ToArray();
        }

        public static DbParameter[] FakeRandomParametersContainingSpecificOutputParameter(string outputParameterName)
        {
            var outputParameter = FakeDbParameter(
                outputParameterName,
                ThingsFaker.Create<DbType>(),
                ParameterDirection.Output);
            var randomCreatedParameters = FakeRandomParameters(ParameterDirection.Input);

            randomCreatedParameters.Add(outputParameter);

            return randomCreatedParameters.ToArray();
        }

        public static DbParameter[] FakeRandomParametersWithoutOutputParameter()
            => FakeRandomParameters(ParameterDirection.Input).ToArray();

        public static DbParameter[] FakeRandomParameters()
            => FakeRandomParameters(null).ToArray();

        public static List<DbParameter> FakeRandomParameters(ParameterDirection? direction)
        {
            var randomNumberOfParameters = FakePositiveByte(10);
            var parameters = new List<DbParameter>();

            for (var index = 0; index < randomNumberOfParameters; index++)
            {
                parameters.Add(FakeDbParameter(
                    ThingsFaker.Create<string>(),
                    ThingsFaker.Create<DbType>(),
                    direction ?? ThingsFaker.Create<ParameterDirection>()));
            }

            return parameters;
        }

        public static DbCommand FakeStoredProcedureCommand(string storedProcedureName)
        {
            var command = Substitute.For<DbCommand>();

            command.CommandText = storedProcedureName;
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Returns(Substitute.ForPartsOf<DbParameterCollectionMock>());

            return command;
        }

        public static IStoredProcedureRunner FakeRunner()
            => FakeRunner(FakeConnectionAlias, FakeConnectionString);

        public static IStoredProcedureRunner FakeRunner(string connectionAlias, string connectionString)
        {
            const int parameterIndexShift = 1;

            var runner = Substitute.For<IStoredProcedureRunner>();

            runner.ConnectionAlias.Returns(connectionAlias);
            runner.ConnectionString.Returns(connectionString);

            runner.CreateParameter().Returns(_ => Substitute.ForPartsOf<DbParameter>());
            runner.GetStoredProcedureCommand(Arg.Any<string>()).Returns(callInfo => FakeStoredProcedureCommand(callInfo.ArgAt<string>(0)));
            runner.ParameterIndexShift.Returns(parameterIndexShift);
            runner.OptionalParameterSupported.Returns(true);

            return runner;
        }

#pragma warning disable CS0618 // Type or member is obsolete

        public static DbCommandDefinition FakeDbCommandDefinition(IStoredProcedureRunner runner)
            => new DbCommandDefinition(runner, FakeStoredProcedureName);

#pragma warning restore CS0618 // Type or member is obsolete

        public static DbCommandDefinition FakeDbCommandDefinition(string storedProcedureName)
            => FakeDbCommandDefinition(
                FakeConnectionAlias,
                FakeConnectionString,
                storedProcedureName,
                FakeCommandTimeout);

        public static DbCommandDefinition FakeDbCommandDefinition(string storedProcedureName, params DbParameter[] parameters)
            => FakeDbCommandDefinition(
                FakeConnectionAlias,
                FakeConnectionString,
                storedProcedureName,
                FakeCommandTimeout,
                parameters);

        public static DbCommandDefinition FakeDbCommandDefinition(
            string connectionAlias,
            string connectionString,
            string storedProcedureName,
            int commandTimeout)
        {
            var parameters = FakeRandomParameters();

            return FakeDbCommandDefinition(
                connectionAlias,
                connectionString,
                storedProcedureName,
                commandTimeout,
                parameters);
        }

        public static DbCommandDefinition FakeDbCommandDefinition(
            string connectionAlias,
            string connectionString,
            string storedProcedureName,
            int commandTimeout,
            params DbParameter[] parameters)
        {
            var randomNumberOfColumnMaps = FakePositiveByte();
            var columnMaps = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            for (var index = 0; index < randomNumberOfColumnMaps; index++)
            {
                columnMaps[ThingsFaker.Create<string>()] = ThingsFaker.Create<string>();
            }

            return FakeDbCommandDefinition(
                connectionAlias,
                connectionString,
                storedProcedureName,
                commandTimeout,
                columnMaps,
                parameters);
        }

        public static DbCommandDefinition FakeDbCommandDefinition(
            string connectionAlias,
            string connectionString,
            string storedProcedureName,
            int commandTimeout,
            IDictionary<string, string> columnMaps,
            params DbParameter[] parameters)
        {
            var derivedParameterDefinitions = FakeDbParameterDefinitions(parameters);

            return FakeDbCommandDefinition(
                connectionAlias,
                connectionString,
                storedProcedureName,
                commandTimeout,
                derivedParameterDefinitions,
                false,
                columnMaps);
        }

        public static DbCommandDefinition FakeDbCommandDefinition(
            string connectionAlias,
            string connectionString,
            string storedProcedureName,
            int commandTimeout,
            Dictionary<string, DbParameterDefinition> derivedParameterDefinitions,
            bool ignoreRedundantParameters,
            IDictionary<string, string> columnMaps)
        {
            var runner = FakeRunner(connectionAlias, connectionString);

            runner
                .DeriveParameterDefinitions(Arg.Is(storedProcedureName))
                .Returns(derivedParameterDefinitions);

            var commandDefinition = new DbCommandDefinition(
                runner,
                storedProcedureName,
                commandTimeout,
                ignoreRedundantParameters,
                columnMaps);

            if (DbParameterDefinitionCache.IsCached(commandDefinition))
            {
                DbParameterDefinitionCache.Remove(commandDefinition);
            }

            return commandDefinition;
        }

        public static Dictionary<string, DbParameterDefinition> FakeDbParameterDefinitionsWithoutOutputParameter()
            => FakeDbParameterDefinitions(FakeRandomParametersWithoutOutputParameter());

        public static Dictionary<string, DbParameterDefinition> FakeDbParameterDefinitions()
            => FakeDbParameterDefinitions(FakeRandomParameters());

        public static Dictionary<string, DbParameterDefinition> FakeDbParameterDefinitions(params DbParameter[] parameters)
        {
            var parameterDefinitions = new Dictionary<string, DbParameterDefinition>(StringComparer.OrdinalIgnoreCase);

            foreach (var parameter in parameters)
            {
                if (parameter != null)
                {
                    parameterDefinitions[parameter.GetOriginalName()] = new DbParameterDefinition(parameter);
                }
            }

            return parameterDefinitions;
        }

        public static (DbDataReader DataReader, string[] ColumnNames) FakeDataReader(int numberOfColumns)
        {
            var dataReader = Substitute.ForPartsOf<DbDataReader>();
            var columnNames = ThingsFaker.CreateMany<string>(numberOfColumns).ToArray();

            dataReader.FieldCount.Returns(numberOfColumns);
            dataReader.GetName(Arg.Any<int>()).Returns(callInfo => columnNames[callInfo.ArgAt<int>(0)]);

            return (dataReader, columnNames);
        }

        public static IDbSetting FakeDbSetting(string settingKey)
            => FakeDbSetting(
                settingKey,
                FakeConnectionAlias,
                FakeConnectionString,
                FakeStoredProcedureName,
                FakeCommandTimeout);

        public static IDbSetting FakeDbSetting()
            => FakeDbSetting(
                FakeSettingKey,
                FakeConnectionAlias,
                FakeConnectionString,
                FakeStoredProcedureName,
                FakeCommandTimeout);

        public static IDbSetting FakeDbSetting(
            string settingKey,
            string connectionAlias,
            string connectionString,
            string storedProcedureName,
            int commandTimeout)
            => FakeDbSetting(
                settingKey,
                connectionAlias,
                connectionString,
                storedProcedureName,
                commandTimeout,
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase));

        public static IDbSetting FakeDbSetting(
            string settingKey,
            string connectionAlias,
            string connectionString,
            string storedProcedureName,
            int commandTimeout,
            IDictionary<string, string> columnMaps,
            IDictionary<string, object> firmParameters)
            => new DbSetting(
                settingKey,
                connectionAlias,
                connectionString,
                storedProcedureName,
                commandTimeout,
                columnMaps,
                firmParameters);

        public static Exception FakeException()
            => FakeException(ThingsFaker.Create<string>());

        public static Exception FakeException(string message)
            => new Exception(message);

        public static ObjectDbException FakeObjectDbException()
            => FakeObjectDbException(ThingsFaker.Create<string>());

        public static ObjectDbException FakeObjectDbException(string message)
            => new ObjectDbException(message, FakeException());

        public static ObjectDbException FakeObjectDbException(string settingKey, DbCommandDefinition commandDefinition)
            => new ObjectDbException(FakeException(), settingKey, commandDefinition);

        public static ObjectDbException FakeObjectDbExceptionWithCustomInfo()
            => new ObjectDbException(
                FakeException(),
                FakeSettingKey,
                FakeStoredProcedureName,
                FakeConnectionAlias,
                FakeConnectionString,
                FakeCommandTimeout,
                ThingsFaker.Create<IDictionary<string, string>>());
    }
}