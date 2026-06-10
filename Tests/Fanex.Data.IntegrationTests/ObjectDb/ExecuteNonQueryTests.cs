namespace Fanex.Data.IntegrationTests.ObjectDb
{
    using System;
    using System.Collections;
    using System.Threading.Tasks;
    using Fanex.Data.IntegrationTests.ParameterSets;
    using Xunit;

    [Collection(nameof(IntegrationSetupCollection))]
    public class ExecuteNonQueryTests
    {
        private const string GettingEmployeeTerritorySettingKey = "GetEmployeeTerritory";
        private const string InsertingEmployeeTerritorySettingKey = "InsertEmployeeTerritory";
        private const string DeletingEmployeeTerritorySettingKey = "DeleteEmployeeTerritory";
        private const string EmployeeIdParameterName = "EmployeeId";
        private const string TerritoryIdParameterName = "TerritoryId";
        private const int TestedEmployeeId = 1;
        private const string TestedTerritoryId = "40222";

        [Fact]
        public void ExecuteNonQueryWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var reusedParameterSet = new
            {
                EmployeeId = TestedEmployeeId,
                TerritoryId = TestedTerritoryId
            };

            EnsureExpectedRecordHasNotBeenInserted(reusedParameterSet);

            // Act.
            NewEmployeeTerritory(reusedParameterSet);

            // Assert.
            var expectedData = GetEmployeeTerritory(reusedParameterSet);

            Assert.NotNull(expectedData);
        }

        [Fact]
        public void ExecuteNonQueryWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var reusedParameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [EmployeeIdParameterName] = TestedEmployeeId,
                [TerritoryIdParameterName] = TestedTerritoryId
            };

            EnsureExpectedRecordHasNotBeenInserted(reusedParameterSet);

            // Act.
            NewEmployeeTerritory(reusedParameterSet);

            // Assert.
            var expectedData = GetEmployeeTerritory(reusedParameterSet);

            Assert.NotNull(expectedData);
        }

        [Fact]
        public void ExecuteNonQueryWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var reusedParameterSet = new
            {
                EmployeeId = TestedEmployeeId,
                TerritoryId = TestedTerritoryId
            };

            EnsureExpectedRecordHasNotBeenInserted(reusedParameterSet);

            // Act.
            NewEmployeeTerritory(new EmployeeTerritoryInsert
            {
                EmployeeId = TestedEmployeeId,
                TerritoryId = TestedTerritoryId
            });

            // Assert.
            var expectedData = GetEmployeeTerritory(reusedParameterSet);

            Assert.NotNull(expectedData);
        }

        [Fact]
        public void ExecuteNonQueryWithParametersBeingAddedFromManySources()
        {
            // Arrange.
            var reusedParameterSet = new
            {
                EmployeeId = TestedEmployeeId,
                TerritoryId = TestedTerritoryId
            };

            EnsureExpectedRecordHasNotBeenInserted(reusedParameterSet);

            // Act.
            NewEmployeeTerritoryWithParametersAddedFromManySources(TestedEmployeeId, TestedTerritoryId);

            // Assert.
            var expectedData = GetEmployeeTerritory(reusedParameterSet);

            Assert.NotNull(expectedData);
        }

        [Fact]
        public void ExecuteNonQueryWhenRunningCommandsInBatch()
        {
            // Arrange.
            var reusedParameterSet = new
            {
                EmployeeId = TestedEmployeeId,
                TerritoryId = TestedTerritoryId
            };

            EnsureExpectedRecordHasNotBeenInserted(reusedParameterSet);

            // Act.
            InsertAndDeleteEmployeeTerritoryInOneTransaction(reusedParameterSet);

            // Assert.
            var observedRecord = GetEmployeeTerritory(reusedParameterSet);

            Assert.Null(observedRecord);
        }

        private static void DeleteEmployeeTerritory(object parameterSet)
            => Execute(parameterSet, DeletingEmployeeTerritorySettingKey);

        private static void NewEmployeeTerritory(object parameterSet)
            => Execute(parameterSet, InsertingEmployeeTerritorySettingKey);

        private static void NewEmployeeTerritoryWithParametersAddedFromManySources(int employeeId, string territoryId)
        {
            var objectDb = ObjectDbFactory.CreateInstance(InsertingEmployeeTerritorySettingKey);

            objectDb.SetParameterValue(EmployeeIdParameterName, employeeId);

            objectDb.ExecuteNonQuery(new
            {
                TerritoryId = territoryId
            });
        }

        private static void Execute(object parameterSet, string storedProcedureKey)
            => ObjectDbFactory
                .CreateInstance(storedProcedureKey)
                .ExecuteNonQuery(parameterSet);

        private static EmployeeTerritory GetEmployeeTerritory(object parameterSet)
            => ObjectDbFactory
                .CreateInstance(GettingEmployeeTerritorySettingKey)
                .QueryEntity<EmployeeTerritory>(parameterSet);

        private static void EnsureExpectedRecordHasNotBeenInserted(object parameterSet)
        {
            DeleteEmployeeTerritory(parameterSet);

            var unexpectedData = GetEmployeeTerritory(parameterSet);

            Assert.Null(unexpectedData);
        }

        private static void InsertAndDeleteEmployeeTerritoryInOneTransaction(object parameterSet)
        {
            var insertObjectDb = ObjectDbFactory.CreateInstance(InsertingEmployeeTerritorySettingKey);
            var deleteObjectDb = ObjectDbFactory.CreateInstance(DeletingEmployeeTerritorySettingKey);
            var connection = insertObjectDb.CreateDbConnection();

            connection.Open();
            var transaction = connection.BeginTransaction();

            try
            {
                insertObjectDb.ExecuteNonQuery(parameterSet, transaction);
                deleteObjectDb.ExecuteNonQuery(parameterSet, transaction);
                transaction.Commit();
            }
            finally
            {
                transaction.Dispose();
                insertObjectDb.Dispose();
                deleteObjectDb.Dispose();
                connection.Dispose();
            }
        }

        [Fact]
        public async Task ExecuteNonQueryAsyncWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var reusedParameterSet = new
            {
                EmployeeId = TestedEmployeeId,
                TerritoryId = TestedTerritoryId
            };

            EnsureExpectedRecordHasNotBeenInserted(reusedParameterSet);

            // Act.
            await NewEmployeeTerritoryAsync(reusedParameterSet);

            // Assert.
            var expectedData = GetEmployeeTerritory(reusedParameterSet);

            Assert.NotNull(expectedData);
        }

        [Fact]
        public async Task ExecuteNonQueryAsyncWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var reusedParameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [EmployeeIdParameterName] = TestedEmployeeId,
                [TerritoryIdParameterName] = TestedTerritoryId
            };

            EnsureExpectedRecordHasNotBeenInserted(reusedParameterSet);

            // Act.
            await NewEmployeeTerritoryAsync(reusedParameterSet);

            // Assert.
            var expectedData = GetEmployeeTerritory(reusedParameterSet);

            Assert.NotNull(expectedData);
        }

        [Fact]
        public async Task ExecuteNonQueryAsyncWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var reusedParameterSet = new
            {
                EmployeeId = TestedEmployeeId,
                TerritoryId = TestedTerritoryId
            };
            var parameterSet = new EmployeeTerritoryInsert
            {
                EmployeeId = TestedEmployeeId,
                TerritoryId = TestedTerritoryId
            };

            EnsureExpectedRecordHasNotBeenInserted(reusedParameterSet);

            // Act.
            await NewEmployeeTerritoryAsync(parameterSet);

            // Assert.
            var expectedData = GetEmployeeTerritory(reusedParameterSet);

            Assert.NotNull(expectedData);
        }

        [Fact]
        public async Task ExecuteNonQueryAsyncWithParametersBeingAddedFromManySources()
        {
            // Arrange.
            var reusedParameterSet = new
            {
                EmployeeId = TestedEmployeeId,
                TerritoryId = TestedTerritoryId
            };

            EnsureExpectedRecordHasNotBeenInserted(reusedParameterSet);

            // Act.
            await NewEmployeeTerritoryAsyncWithParametersAddedFromManySources(TestedEmployeeId, TestedTerritoryId);

            // Assert.
            var expectedData = GetEmployeeTerritory(reusedParameterSet);

            Assert.NotNull(expectedData);
        }

        [Fact]
        public async Task ExecuteNonQueryAsyncWhenRunningCommandsInBatch()
        {
            // Arrange.
            var reusedParameterSet = new
            {
                EmployeeId = TestedEmployeeId,
                TerritoryId = TestedTerritoryId
            };

            EnsureExpectedRecordHasNotBeenInserted(reusedParameterSet);

            // Act.
            await InsertAndDeleteEmployeeTerritoryInOneTransactionAsync(reusedParameterSet);

            // Assert.
            var observedRecord = GetEmployeeTerritory(reusedParameterSet);

            Assert.Null(observedRecord);
        }

        private static Task<int> NewEmployeeTerritoryAsync(object parameterSet)
            => ObjectDbFactory
                .CreateInstance(InsertingEmployeeTerritorySettingKey)
                .ExecuteNonQueryAsync(parameterSet);

        private static Task<int> NewEmployeeTerritoryAsyncWithParametersAddedFromManySources(int employeeId, string territoryId)
        {
            var objectDb = ObjectDbFactory.CreateInstance(InsertingEmployeeTerritorySettingKey);

            objectDb.SetParameterValue(EmployeeIdParameterName, employeeId);

            return objectDb.ExecuteNonQueryAsync(new
            {
                TerritoryId = territoryId
            });
        }

        private static async Task InsertAndDeleteEmployeeTerritoryInOneTransactionAsync(object parameterSet)
        {
            var insertObjectDb = ObjectDbFactory.CreateInstance(InsertingEmployeeTerritorySettingKey);
            var deleteObjectDb = ObjectDbFactory.CreateInstance(DeletingEmployeeTerritorySettingKey);
            var connection = insertObjectDb.CreateDbConnection();

            await connection.OpenAsync();
            var transaction = connection.BeginTransaction();

            try
            {
                await insertObjectDb.ExecuteNonQueryAsync(parameterSet, transaction);
                await deleteObjectDb.ExecuteNonQueryAsync(parameterSet, transaction);
                transaction.Commit();
            }
            finally
            {
                transaction.Dispose();
                insertObjectDb.Dispose();
                deleteObjectDb.Dispose();
                connection.Dispose();
            }
        }
    }
}