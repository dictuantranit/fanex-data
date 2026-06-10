namespace Fanex.Data.MySql.Tests.Runner
{
    using Xunit;

    public class MySqlStoredProcedureRunnerTests
    {
        private readonly MySqlStoredProcedureRunner _runner;

        public MySqlStoredProcedureRunnerTests()
        {
            const string ConnectionAlias = "MySQL connection alias";
            const string ConnectionString = "MySQL connection string";

            _runner = new MySqlStoredProcedureRunner(ConnectionAlias, ConnectionString);
        }

        [Fact]
        public void DoNotImplicitlyAddReturnAsParameter()
        {
            // Act.
            var parameterIndexShift = _runner.ParameterIndexShift;

            // Assert.
            Assert.Equal(0, parameterIndexShift);
        }

        [Fact]
        public void DoNotSupportOptionalParameters()
        {
            // Act.
            var optionalParameterSupported = _runner.OptionalParameterSupported;

            // Assert.
            Assert.False(optionalParameterSupported);
        }
    }
}