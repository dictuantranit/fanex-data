namespace Fanex.Data.IntegrationTests.ObjectDb
{
    using System;
    using System.Data;
    using System.Data.Common;
    using System.Linq;
    using Fanex.Data.IntegrationTests.ParameterSets;
    using Xunit;

    [Collection(nameof(IntegrationSetupCollection))]
    public class QueryWithFirmParametersTests
    {
        private const string FirstFirmParameterName = "EmployeeId";
        private const string SecondFirmParameterName = "TerritoryId";

        private readonly IObjectDb _objectDb;

        public QueryWithFirmParametersTests()
        {
            const string settingKey = "GetEmployeeTerritoryWithFirmParameters";

            _objectDb = ObjectDbFactory.CreateInstance(settingKey);
        }

        [Fact]
        public void QueryWithParametersConfiguredInXmlFile()
        {
            // Act.
            var actualResult = _objectDb.QueryEntity<EmployeeTerritory>();

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public void NumberOfAddParametersMeetsNumberOfFirmParameters()
        {
            // Assert.
            const int numberOfFirmParameters = 2;

            var commandParameters = _objectDb.GetAddedParameters();

            Assert.Equal(numberOfFirmParameters, commandParameters.Length);
        }

        [Fact]
        public void NamesOfParametersInCommandMeetNamesOfFirmParameters()
        {
            // Assert.
            var commandParameters = _objectDb.GetAddedParameters();

            Assert.True(Contains(commandParameters, FirstFirmParameterName));
            Assert.True(Contains(commandParameters, SecondFirmParameterName));
        }

        [Fact]
        public void DataTypesOfParametersInCommandMeetDataTypesOfParametersDefinedInStoredProcedure()
        {
            // Assert.
            var commandParameters = _objectDb.GetAddedParameters();

            Assert.Equal(DbType.Int32, GetParameter(commandParameters, FirstFirmParameterName).DbType);
            Assert.Equal(DbType.String, GetParameter(commandParameters, SecondFirmParameterName).DbType);
        }

        [Fact]
        public void ValuesOfParametersInCommandMeetConfiguredValuesOfFirmParameters()
        {
            // Assert.
            const string expectedFirstParameterValue = "1";
            const string expectedSecondParameterValue = "06897";

            var commandParameters = _objectDb.GetAddedParameters();

            Assert.Equal(expectedFirstParameterValue, GetParameter(commandParameters, FirstFirmParameterName).Value);
            Assert.Equal(expectedSecondParameterValue, GetParameter(commandParameters, SecondFirmParameterName).Value);
        }

        private static bool Contains(DbParameter[] parameters, string parameterName)
            => parameters.Any(parameter => string.Equals(parameter.GetOriginalName(), parameterName, StringComparison.OrdinalIgnoreCase));

        private static DbParameter GetParameter(DbParameter[] parameters, string parameterName)
            => parameters.FirstOrDefault(parameter => string.Equals(parameter.GetOriginalName(), parameterName, StringComparison.OrdinalIgnoreCase));
    }
}