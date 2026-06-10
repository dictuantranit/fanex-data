namespace Fanex.Data.Tests.Runner
{
    using System;
    using System.Collections.Generic;
    using AutoFixture;
    using Fanex.Data.Tests.ParameterSets;
    using Xunit;

    public partial class DbCommandDefinitionTests
    {
        [Fact]
        public void AssignParametersWithParameterSetIsDictionary_DictionaryIsEmptyAndCommandHasNoOutput_AddedParametersIsEmpty()
        {
            // Arrange.
            var parameterSet = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

            ArrangeDbCommandDefinitionWithoutOutputParameter();

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            Assert.Empty(_commandDefinition.GetAddedParameters());
        }

        [Fact]
        public void AssignParametersWithParameterSetIsDictionary_DictionaryEntriesMatchCommandParameters_ValuesAreSetToAssociateParameters()
        {
            // Arrange.
            var parameterName = ArrangeDbCommandDefinitionContainingSpecificParameter();
            var parameterValue = Faker.ThingsFaker.Create<object>();
            var parameterSet = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                [parameterName] = parameterValue
            };

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(parameterName);

            Assert.Equal(parameterValue, observedParameter.GetOriginalValue());
        }

        [Fact]
        public void AssignParametersWithParameterSetIsDictionary_AtLeastOneEntryDoesNotMatchAnyParameterAndIgnoreRedundantParametersIsFalse_ThrowInvalidOperationException()
        {
            // Arrange.
            var existingParameterName = ArrangeDbCommandDefinitionContainingSpecificParameter(ignoreRedundantParameters: false);
            var doesNotExistParameterName = Faker.ThingsFaker.Create<string>();
            var parameterSet = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                [existingParameterName] = Faker.ThingsFaker.Create<object>(),
                [doesNotExistParameterName] = Faker.ThingsFaker.Create<object>()
            };

            // Act.
            var exception = Record.Exception(() => _commandDefinition.AssignParameters(parameterSet));

            // Assert.
            Assert.IsType<InvalidOperationException>(exception);
        }

        [Fact]
        public void AssignParametersWithParameterSetIsDictionary_AtLeastOneEntryDoesNotMatchAnyParameterAndIgnoreRedundantParametersIsTrue_NeededParametersGetTheirValues()
        {
            // Arrange.
            var existingParameterName = ArrangeDbCommandDefinitionContainingSpecificParameter(ignoreRedundantParameters: true);
            var doesNotExistParameterName = Faker.ThingsFaker.Create<string>();
            var parameterSet = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                [existingParameterName] = Faker.ThingsFaker.Create<object>(),
                [doesNotExistParameterName] = Faker.ThingsFaker.Create<object>()
            };

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(existingParameterName);

            Assert.NotNull(observedParameter);
        }

        [Fact]
        public void AssignParametersWithParameterSetIsDictionary_AtLeastOneEntryDoesNotMatchAnyParameterAndIgnoreRedundantParametersIsTrue_RedundantIsNotInAddedParameters()
        {
            // Arrange.
            var existingParameterName = ArrangeDbCommandDefinitionContainingSpecificParameter(ignoreRedundantParameters: true);
            var doesNotExistParameterName = Faker.ThingsFaker.Create<string>();
            var parameterSet = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                [existingParameterName] = Faker.ThingsFaker.Create<object>(),
                [doesNotExistParameterName] = Faker.ThingsFaker.Create<object>()
            };

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(doesNotExistParameterName);

            Assert.Null(observedParameter);
        }

        [Fact]
        public void AssignParametersWithParameterSetIsDictionary_DictionaryDoesNotHaveEntryForOutput_AddMissingOutputsToCommand()
        {
            // Arrange.
            var (inputParameterName, outputParameterName) = ArrangeDbCommandDefinitionContainingBothInputAndOutputParameters();
            var parameterSet = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                [inputParameterName] = Faker.ThingsFaker.Create<object>()
            };

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(outputParameterName);

            Assert.NotNull(observedParameter);
        }

        [Fact]
        public void AssignParametersWithParameterSetIsDictionary_DictionaryMissesEntryForAParameter_MissingParameterIsNotAddedToCommand()
        {
            // Arrange.
            var (firstParameterName, secondParameterName) = ArrangeDbCommandDefinitionContainingTwoSpecificParameters();
            var parameterSet = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                [firstParameterName] = Faker.ThingsFaker.Create<object>()
            };

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(secondParameterName);

            Assert.Null(observedParameter);
        }

        [Fact]
        public void AssignParametersWithParameterSetIsObject_ObjectContainsOnlyPropertiesMatchParameters_ValuesAreSetToAssociateParameters()
        {
            // Arrange.
            const string parameterName = "FirstInputParameter";

            var parameterValue = Faker.ThingsFaker.Create<object>();
            var parameterSet = new
            {
                FirstInputParameter = parameterValue
            };

            ArrangeDbCommandDefinitionContainingSpecificParameter(parameterName);

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(parameterName);

            Assert.Equal(parameterValue, observedParameter.GetOriginalValue());
        }

        [Fact]
        public void AssignParametersWithParameterSetIsObject_AtLeastOnePropertyDoesNotMatchAnyParametersAndIgnoreRedundantParametersIsFalse_ThrowInvalidOperationException()
        {
            // Arrange.
            const string matchedParameterName = "MatchedInputParameter";

            var parameterSet = new
            {
                MatchedInputParameter = Faker.ThingsFaker.Create<object>(),
                UnmatchedParameter = Faker.ThingsFaker.Create<object>()
            };

            ArrangeDbCommandDefinitionContainingSpecificParameter(matchedParameterName, ignoreRedundantParameters: false);

            // Act.
            var exception = Record.Exception(() => _commandDefinition.AssignParameters(parameterSet));

            // Assert.
            Assert.IsType<InvalidOperationException>(exception);
        }

        [Fact]
        public void AssignParametersWithParameterSetIsObject_AtLeastOnePropertyDoesNotMatchAnyParametersAndIgnoreRedundantParametersIsTrue_NeededParametersGetTheirValues()
        {
            // Arrange.
            const string matchedParameterName = "MatchedInputParameter";

            var matchedParameterValue = Faker.ThingsFaker.Create<object>();
            var unmatchedParameterValue = Faker.ThingsFaker.Create<object>();
            var parameterSet = new
            {
                MatchedInputParameter = matchedParameterValue,
                UnmatchedParameter = unmatchedParameterValue
            };

            ArrangeDbCommandDefinitionContainingSpecificParameter(matchedParameterName, ignoreRedundantParameters: true);

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(matchedParameterName);

            Assert.Equal(matchedParameterValue, observedParameter.GetOriginalValue());
        }

        [Fact]
        public void AssignParametersWithParameterSetIsObject_AtLeastOnePropertyDoesNotMatchAnyParametersAndIgnoreRedundantParametersIsTrue_RedundantIsNotAddedToCommand()
        {
            // Arrange.
            const string matchedParameterName = "MatchedInputParameter";

            var parameterSet = new
            {
                MatchedInputParameter = Faker.ThingsFaker.Create<object>(),
                UnmatchedParameter = Faker.ThingsFaker.Create<object>()
            };

            ArrangeDbCommandDefinitionContainingSpecificParameter(matchedParameterName, ignoreRedundantParameters: true);

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            const string unmatchedParameterName = "UnmatchedParameter";

            var observedParameter = _commandDefinition.ObserveDbParameter(unmatchedParameterName);

            Assert.Null(observedParameter);
        }

        [Fact]
        public void AssignParametersWithParameterSetIsObject_ObjectMissedPropertyForAInputParameter_MissingParameterIsNotAddedToCommand()
        {
            // Arrange.
            const string setParameterName = "SetParameterName";
            const string unsetParameterName = "UnsetParameterName";

            var parameterSet = new
            {
                SetParameterName = Faker.ThingsFaker.Create<object>()
            };

            ArrangeDbCommandDefinitionContainingTwoSpecificParameters(setParameterName, unsetParameterName);

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(unsetParameterName);

            Assert.Null(observedParameter);
        }

        [Fact]
        public void AssignParametersWithParameterSetIsObject_ObjectHasPropertyMarkedIgnoredBySpParamAttribute_IgnoredPropertyValueIsNotSetToParameter()
        {
            // Arrange.
            const string ignoredParameterName = nameof(SpParamMappedParameterSet.IgnoredProperty);
            var parameterSet = new SpParamMappedParameterSet
            {
                IgnoredProperty = Faker.ThingsFaker.Create<bool>()
            };

            ArrangeDbCommandDefinitionContainingSpecificParameter(ignoredParameterName, true);

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(ignoredParameterName);

            Assert.Null(observedParameter);
        }

        [Fact]
        public void AssignParametersWithParameterSetIsObject_ObjectHasPropertyMappedWithOtherNameBySpParamAttribute_UseMappedNameToFindParameter()
        {
            // Arrange.
            const string mappedParameterName = "Number";

            var parameterValue = Faker.ThingsFaker.Create<int>();
            var parameterSet = new SpParamMappedParameterSet
            {
                NumericProperty = parameterValue
            };

            ArrangeDbCommandDefinitionContainingSpecificParameter(mappedParameterName, true);

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(mappedParameterName);

            Assert.Equal(parameterValue, (int)observedParameter.GetOriginalValue());
        }

        [Fact]
        public void AssignParametersWithParameterSetIsObject_ObjectHasPropertyAllowedToPassNullBySpParamAttribute_AddNullAsParameterValue()
        {
            // Arrange.
            const string nullableParameterName = nameof(SpParamMappedParameterSet.NullableProperty);
            var parameterSet = new SpParamMappedParameterSet
            {
                NullableProperty = null
            };

            ArrangeDbCommandDefinitionContainingSpecificParameter(nullableParameterName, true);

            // Act.
            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(nullableParameterName);

            Assert.NotNull(observedParameter);
            Assert.Null(observedParameter.GetOriginalValue());
        }

        private string ArrangeDbCommandDefinitionContainingSpecificParameter(bool ignoreRedundantParameters)
        {
            var parameterName = Faker.ThingsFaker.Create<string>();

            ArrangeDbCommandDefinitionContainingSpecificParameter(parameterName, ignoreRedundantParameters);

            return parameterName;
        }
    }
}