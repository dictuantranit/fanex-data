namespace Fanex.Data.Tests.Runner
{
    using System;
    using System.Data.Common;
    using AutoFixture;
    using Xunit;

    public class DbParameterDefinitionTests
    {
        private readonly DbParameter _parameter;

        public DbParameterDefinitionTests()
            => _parameter = Faker.FakeDbParameter();

        [Fact]
        public void Constructor_InputParameterIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var inputParameter = default(DbParameter);

            // Act.
            var exception = Record.Exception(() => new DbParameterDefinition(inputParameter));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public void ConfigureToParameter_InputParameterIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var parameterDefinition = new DbParameterDefinition(_parameter);

            // Act.
            var inputParameter = default(DbParameter);
            var value = Faker.ThingsFaker.Create<object>();
            var exception = Record.Exception(() => parameterDefinition.ConfigureToParameter(inputParameter, value));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public void ConfigureToParameter_InputParameterIsNotNull_ConfigureParameterMetadataCorrectly()
        {
            // Arrange.
            var value = Faker.ThingsFaker.Create<object>();
            var parameterDefinition = new DbParameterDefinition(_parameter);

            // Act.
            var inputParameter = Faker.FakeEmptyDbParameter();

            parameterDefinition.ConfigureToParameter(inputParameter, value);

            // Assert.
            var assertedParameter = _parameter.Clone();

            assertedParameter.SetValue(value);

            Assert.True(assertedParameter.DeeplyEqualTo(inputParameter));
        }
    }
}