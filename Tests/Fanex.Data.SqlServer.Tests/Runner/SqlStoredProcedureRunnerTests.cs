namespace Fanex.Data.SqlServer.Tests.Runner
{
    using Xunit;

    public class SqlStoredProcedureRunnerTests
    {
        private readonly SqlStoredProcedureRunner _runner;

        public SqlStoredProcedureRunnerTests()
        {
            const string ConnectionAlias = "SQL Server connection alias";
            const string ConnectionString = "SQL Server connection string";

            _runner = new SqlStoredProcedureRunner(ConnectionAlias, ConnectionString);
        }

        [Fact]
        public void ImplicitlyAddReturnAsParameter()
        {
            // Act.
            var parameterIndexShift = _runner.ParameterIndexShift;

            // Assert.
            const int expectedParameterIndexShift = 1;

            Assert.Equal(expectedParameterIndexShift, parameterIndexShift);
        }

        [Fact]
        public void SupportOptionalParameters()
        {
            // Act.
            var optionalParameterSupported = _runner.OptionalParameterSupported;

            // Assert.
            Assert.True(optionalParameterSupported);
        }
    }
}