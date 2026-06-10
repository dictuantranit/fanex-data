namespace Fanex.Data.IntegrationTests.SqlServer
{
    using System;
    using System.Data;
    using Fanex.Data.SampleData.Models;
    using Xunit;

    [Collection(nameof(IntegrationSetupCollection))]
    public class SqlServerSpecialDataTypesTests
    {
        private const string TestedSettingKey = "SpecialDataTypeTesting";
        private const string TestedCustomerId = "ALFKI";
        private const string TestedContactName = "Alfreds Futterkiste";

        private static readonly DateTime TestedDateTime = new DateTime(1990, 10, 10);
        private static readonly TimeSpan TestedTimeSpan = new TimeSpan(10, 10, 10);

        private readonly object _parameterSet;

        public SqlServerSpecialDataTypesTests()
        {
            var customerInfo = new DataTable();

            customerInfo.Columns.Add("CustomerId", typeof(string));
            customerInfo.Columns.Add("ContactName", typeof(string));
            customerInfo.Rows.Add(TestedCustomerId, TestedContactName);

            _parameterSet = new
            {
                CustomerInfo = customerInfo,
                InTime = TestedTimeSpan,
                InDate = TestedDateTime,
                InDateTime2 = TestedDateTime,
                InDateTimeOffset = new DateTimeOffset(TestedDateTime)
            };
        }

        [Fact]
        public void ParameterIsTypeOfDataTable_Always_SpReceivesCorrectType()
        {
            // Act.
            var objectDb = ObjectDbFactory.CreateInstance(TestedSettingKey);
            Customer customer;

            using (var multiReader = objectDb.QueryMultiple(_parameterSet))
            {
                customer = multiReader.ReadFirstOrDefault<Customer>();
            }

            // Assert.
            Assert.Equal(TestedCustomerId, customer?.Id);
            Assert.Equal(TestedContactName, customer?.ContactName);
        }

        [Fact]
        public void ParameterIsTypeOfTime_Always_SpReceivesCorrectType()
        {
            // Act.
            var objectDb = ObjectDbFactory.CreateInstance(TestedSettingKey);
            TimeSpan actualResult;

            using (var multiReader = objectDb.QueryMultiple(_parameterSet))
            {
                multiReader.ReadFirstOrDefault<Customer>();

                actualResult = multiReader.ReadFirstOrDefault<TimeSpan>();
            }

            // Assert.
            Assert.Equal(TestedTimeSpan, actualResult);
        }

        [Fact]
        public void ParameterIsTypeOfDate_Always_SpReceivesCorrectType()
        {
            // Act.
            var objectDb = ObjectDbFactory.CreateInstance(TestedSettingKey);
            DateTime actualResult;

            using (var multiReader = objectDb.QueryMultiple(_parameterSet))
            {
                multiReader.ReadFirstOrDefault<Customer>();
                multiReader.ReadFirstOrDefault<TimeSpan>();

                actualResult = multiReader.ReadFirstOrDefault<DateTime>();
            }

            // Assert.
            Assert.Equal(TestedDateTime, actualResult);
        }

        [Fact]
        public void ParameterIsTypeOfDateTime2_Always_SpReceivesCorrectType()
        {
            // Act.
            var objectDb = ObjectDbFactory.CreateInstance(TestedSettingKey);
            DateTime actualResult;

            using (var multiReader = objectDb.QueryMultiple(_parameterSet))
            {
                multiReader.ReadFirstOrDefault<Customer>();
                multiReader.ReadFirstOrDefault<TimeSpan>();
                multiReader.ReadFirstOrDefault<DateTime>();

                actualResult = multiReader.ReadFirstOrDefault<DateTime>();
            }

            // Assert.
            Assert.Equal(TestedDateTime, actualResult);
        }

        [Fact]
        public void ParameterIsTypeOfDateTimeOffset_Always_SpReceivesCorrectType()
        {
            // Act.
            var objectDb = ObjectDbFactory.CreateInstance(TestedSettingKey);
            DateTimeOffset actualResult;

            using (var multiReader = objectDb.QueryMultiple(_parameterSet))
            {
                multiReader.ReadFirstOrDefault<Customer>();
                multiReader.ReadFirstOrDefault<TimeSpan>();
                multiReader.ReadFirstOrDefault<DateTime>();
                multiReader.ReadFirstOrDefault<DateTime>();

                actualResult = multiReader.ReadFirstOrDefault<DateTimeOffset>();
            }

            // Assert.
            var expectation = new DateTimeOffset(TestedDateTime);

            Assert.Equal(expectation, actualResult);
        }
    }
}