namespace Fanex.Data.Tests.Extensions.AdoNet
{
    using System;
    using System.Data;
    using AutoFixture;
    using Xunit;

    public class ParameterExtensionsTests
    {
        [Fact]
        public void IsOutput_ParameterDirectionIsInput_ReturnFalse()
        {
            // Arrange.
            var parameter = Faker.FakeDbParameter(ParameterDirection.Input);

            // Act.
            var isOutput = parameter.IsOutput();

            // Assert.
            Assert.False(isOutput);
        }

        [Fact]
        public void IsOutput_ParameterDirectionIsReturnValue_ReturnFalse()
        {
            // Arrange.
            var parameter = Faker.FakeDbParameter(ParameterDirection.ReturnValue);

            // Act.
            var isOutput = parameter.IsOutput();

            // Assert.
            Assert.False(isOutput);
        }

        [Fact]
        public void IsOutput_ParameterDirectionIsOutput_ReturnTrue()
        {
            // Arrange.
            var parameter = Faker.FakeDbParameter(ParameterDirection.Output);

            // Act.
            var isOutput = parameter.IsOutput();

            // Assert.
            Assert.True(isOutput);
        }

        [Fact]
        public void IsOutput_ParameterDirectionIsInputOutput_ReturnTrue()
        {
            // Arrange.
            var parameter = Faker.FakeDbParameter(ParameterDirection.InputOutput);

            // Act.
            var isOutput = parameter.IsOutput();

            // Assert.
            Assert.True(isOutput);
        }

        [Theory]
        [InlineData("@Name")]
        [InlineData(":Name")]
        [InlineData("?Name")]
        public void GetOriginalName_ParameterNameStartWithAPrefix_ReturnOriginalNameWithoutPrefix(string parameterName)
        {
            // Arrange.
            var parameter = Faker.FakeDbParameter(parameterName);

            // Act.
            var originalName = parameter.GetOriginalName();

            // Assert.
            const string expectedOriginalName = "Name";

            Assert.Equal(expectedOriginalName, originalName);
        }

        [Fact]
        public void GetOriginalName_ParameterNameStartWithoutAnyPrefix_ReturnAsWhatItIs()
        {
            // Arrange.
            const string parameterName = "NameWithoutPrefix";

            var parameter = Faker.FakeDbParameter(parameterName);

            // Act.
            var originalName = parameter.GetOriginalName();

            // Assert.
            Assert.Equal(parameterName, originalName);
        }

        [Fact]
        public void GetOriginalValue_ParameterValueIsDBNull_ReturnNull()
        {
            // Arrange.
            var parameter = Faker.FakeDbParameter(DBNull.Value);

            // Act.
            var originalValue = parameter.GetOriginalValue();

            // Assert.
            Assert.Null(originalValue);
        }

        [Fact]
        public void GetOriginalValue_ParameterValueIsNotDBNull_ReturnItsValue()
        {
            // Arrange.
            var value = Faker.ThingsFaker.Create<object>();
            var parameter = Faker.FakeDbParameter(value);

            // Act.
            var originalValue = parameter.GetOriginalValue();

            // Assert.
            Assert.Equal(value, originalValue);
        }

        [Fact]
        public void SetValue_ValueIsNull_AssignDBNullToParameterValue()
        {
            // Arrange.
            var parameter = Faker.FakeDbParameter();

            // Act.
            parameter.SetValue(null);

            // Assert.
            Assert.Equal(DBNull.Value, parameter.Value);
        }

        [Fact]
        public void SetValue_ValueIsNotNull_AssignItDirectlyToParameterValue()
        {
            // Arrange.
            var value = Faker.ThingsFaker.Create<object>();
            var parameter = Faker.FakeDbParameter();

            // Act.
            parameter.SetValue(value);

            // Assert.
            Assert.Equal(value, parameter.Value);
        }
    }
}