namespace Fanex.Data.Tests.Runner.VietnameseCultureInfo
{
    using System;
    using System.Collections.Generic;
    using AutoFixture;
    using Xunit;

    public class ParameterNameInVietnameseCultureInfoTests : IClassFixture<VietnameseCultureInfoFixture>
    {
        private const string ObservedParameterName = "@LogId";
        private const int InputValue = 2;
        private const int OutputValue = 1;

        private readonly DbCommandDefinition _commandDefinition;

        public ParameterNameInVietnameseCultureInfoTests()
        {
            var storedProcedureName = Faker.ThingsFaker.Create<string>();
            var parameters = Faker.FakeRandomParametersContainingSpecificOutputParameter(ObservedParameterName);

            _commandDefinition = Faker
                .FakeDbCommandDefinition(storedProcedureName, parameters)
                .FakeParameterValue(ObservedParameterName, OutputValue);
        }

        [Fact]
        public void AssignParameters_ParameterSetIsObjectWithLowercasePropertyName_ValueIsSetToAssociateParameter()
        {
            // Arrange.
            var parameterSet = new
            {
                logid = InputValue
            };

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(ObservedParameterName);

            Assert.Equal(InputValue, observedParameter.Value);
        }

        [Fact]
        public void AssignParameters_ParameterSetIsObjectWithPropertyNameMayCauseIncorrectComparison_AlwaysAddOutputsToParameterCollection()
        {
            // Arrange.
            var parameterSet = new
            {
                logid = InputValue
            };

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(ObservedParameterName);

            Assert.NotNull(observedParameter);
        }

        [Fact]
        public void AssignParameters_ParameterSetIsObjectWithCamelCasePropertyName_ValueIsSetToAssociateParameter()
        {
            // Arrange.
            var parameterSet = new
            {
                logId = InputValue
            };

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(ObservedParameterName);

            Assert.Equal(InputValue, observedParameter.Value);
        }

        [Theory]
        [InlineData("logid")]
        [InlineData("logId")]
        [InlineData("LogId")]
        [InlineData("LOGID")]
        public void AssignParameters_ParameterSetIsDictionaryWhichEntryNameMayCauseIncorrectComparison_AlwaysAddOutputToParameterCollection(
            string oddParameterName)
        {
            // Arrange.
            var parameterSet = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                [oddParameterName] = InputValue
            };

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(ObservedParameterName);

            Assert.NotNull(observedParameter);
        }

        [Theory]
        [InlineData("logid")]
        [InlineData("logId")]
        [InlineData("LogId")]
        [InlineData("LOGID")]
        public void AssignParameters_ParameterSetIsDictionaryWhichEntryNameMayCauseIncorrectComparison_ValuesAreSetToAssociateParameters(
            string oddParameterName)
        {
            // Arrange.
            var parameterSet = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                [oddParameterName] = InputValue
            };

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(ObservedParameterName);

            Assert.Equal(InputValue, observedParameter.Value);
        }

        [Theory]
        [InlineData("logid")]
        [InlineData("logId")]
        [InlineData("LogId")]
        [InlineData("LOGID")]
        public void SetParameter_PassedParameterNameMayCauseIncorrectComparison_ValueIsStillSetToAssociateParameter(string oddParameterName)
        {
            // Act.
            _commandDefinition.SetParameter(oddParameterName, InputValue);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(ObservedParameterName);

            Assert.Equal(InputValue, observedParameter.Value);
        }

        [Theory]
        [InlineData("logid")]
        [InlineData("logId")]
        [InlineData("LogId")]
        [InlineData("LOGID")]
        public void SetOutputParametersBackToDictionary_DictionaryContainsItemWhoseNameMayCauseAnIncorrectComparison_OutputOverwritesValueOfItem(
            string parameterName)
        {
            // Arrange.
            var dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                [parameterName] = 0
            };

            // Act.
            _commandDefinition.SetOutputParametersBackToObject(dictionary);

            // Assert.
            Assert.Equal(OutputValue, dictionary[parameterName]);
        }

        [Fact]
        public void SetOutputParametersBackToNonDictionaryObject_PropertyNameMayCauseAnIncorrectComparison_AssignOutputToAssociateProperty()
        {
            // Arrange.
            var objectTypedParameterSet = new
            {
                logid = 0
            };

            // Act.
            _commandDefinition.SetOutputParametersBackToObject(objectTypedParameterSet);

            // Assert.
            Assert.Equal(OutputValue, objectTypedParameterSet.logid);
        }

        [Fact]
        public void SetOutputParametersBackToNonDictionaryObject_PropertyNameHasDifferentCaseSensitiveWithParameterName_IgnoreCaseSensitive()
        {
            // Arrange.
            var objectTypedParameterSet = new
            {
                LogID = 0
            };

            // Act.
            _commandDefinition.SetOutputParametersBackToObject(objectTypedParameterSet);

            // Assert.
            Assert.Equal(OutputValue, objectTypedParameterSet.LogID);
        }
    }
}