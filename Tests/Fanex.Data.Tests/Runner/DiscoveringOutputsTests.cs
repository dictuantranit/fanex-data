namespace Fanex.Data.Tests.Runner
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using AutoFixture;
    using Fanex.Data.Tests.ParameterSets;
    using Xunit;

    public partial class DbCommandDefinitionTests
    {
        [Fact]
        public void SetOutputParametersBackToDictionary_ParameterSetIsNull_DoNothing()
        {
            // Arrange.
            var dictionaryTypedParameterSet = default(IDictionary);

            ArrangeDbCommandDefinition();

            // Act.
            _commandDefinition.SetOutputParametersBackToObject(dictionaryTypedParameterSet);

            // Assert.
            Assert.Equal(default, dictionaryTypedParameterSet);
        }

        [Fact]
        public void SetOutputParametersBackToDictionary_StoredProcedureDoesNotHaveAnyParameters_DictionaryIsStillEmpty()
        {
            // Arrange.
            var dictionaryTypedParameterSet = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

            ArrangeDbCommandDefinitionWithEmptyParameterDefinitions();

            // Act.
            _commandDefinition.SetOutputParametersBackToObject(dictionaryTypedParameterSet);

            // Assert.
            Assert.Empty(dictionaryTypedParameterSet);
        }

        [Fact]
        public void SetOutputParametersBackToDictionary_StoredProcedureDoesNotHaveAnyOutputs_DictionaryRemainsWithWhatItHas()
        {
            // Arrange.
            var dictionaryTypedParameterSet = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

            ArrangeDbCommandDefinitionWithoutOutputParameter();

            // Act.
            _commandDefinition.SetOutputParametersBackToObject(dictionaryTypedParameterSet);

            // Assert.
            Assert.Empty(dictionaryTypedParameterSet);
        }

        [Fact]
        public void SetOutputParametersBackToDictionary_DictionaryContainsItemWhoseNameIsMappedToTheOutput_OutputIsSetToAssociateItem()
        {
            // Arrange.
            var expectedOutputParameterValue = Faker.ThingsFaker.Create<int>();
            var outputParameterName = ArrangeDbCommandDefinitionContainingSpecificOutputParameter();
            var dictionaryTypedParameterSet = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                [outputParameterName] = expectedOutputParameterValue
            };

            _commandDefinition.FakeParameterValue(outputParameterName, expectedOutputParameterValue);

            // Act.
            _commandDefinition.SetOutputParametersBackToObject(dictionaryTypedParameterSet);

            // Assert.
            Assert.Equal(expectedOutputParameterValue, dictionaryTypedParameterSet[outputParameterName]);
        }

        [Fact]
        public void SetOutputParametersBackToDictionary_DictionaryDoesNotHaveItemWhoseNameIsMappedToTheOutput_OutputIsAddedToDictionaryWithAUppercaseKey()
        {
            // Arrange.
            var expectedOutputParameterValue = Faker.ThingsFaker.Create<int>();
            var outputParameterName = ArrangeDbCommandDefinitionContainingSpecificOutputParameter();
            var dictionaryTypedParameterSet = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

            _commandDefinition.FakeParameterValue(outputParameterName, expectedOutputParameterValue);

            // Act.
            _commandDefinition.SetOutputParametersBackToObject(dictionaryTypedParameterSet);

            // Assert.
            Assert.Equal(expectedOutputParameterValue, dictionaryTypedParameterSet[outputParameterName]);
        }

        [Fact]
        public void SetOutputParametersBackToNonDictionaryObject_ObjectIsNull_DoNothing()
        {
            // Arrange.
            var parameterSet = default(object);

            ArrangeDbCommandDefinition();

            // Act.
            _commandDefinition.SetOutputParametersBackToObject(parameterSet);

            // Assert.
            Assert.Equal(default, parameterSet);
        }

        [Fact]
        public void SetOutputParametersBackToNonDictionaryObject_StoredProcedureDoesNotHaveAnyParameters_ObjectIsStillWithWhatItHas()
        {
            // Arrange.
            var anyParameter = Faker.ThingsFaker.Create<int>();
            var parameterSet = new
            {
                anyParameter
            };

            ArrangeDbCommandDefinitionWithEmptyParameterDefinitions();

            // Act.
            _commandDefinition.SetOutputParametersBackToObject(parameterSet);

            // Assert.
            Assert.Equal(anyParameter, parameterSet.anyParameter);
        }

        [Fact]
        public void SetOutputParametersBackToNonDictionaryObject_StoredProcedureDoesNotHaveAnyOutputs_ObjectStaysTheSame()
        {
            // Arrange.
            var anyInputParameter = Faker.ThingsFaker.Create<string>();
            var parameterSet = new
            {
                anyInputParameter
            };

            ArrangeDbCommandDefinitionWithoutOutputParameter();

            // Act.
            _commandDefinition.SetOutputParametersBackToObject(parameterSet);

            // Assert.
            Assert.Equal(anyInputParameter, parameterSet.anyInputParameter);
        }

        [Fact]
        public void SetOutputParametersBackToNonDictionaryObject_ObjectIsAnonymousAndDoesNotContainPropertyToMapOutput_DoNothing()
        {
            // Arrange.
            var anyParameter = Faker.ThingsFaker.Create<string>();
            var parameterSet = new
            {
                anyParameter
            };
            var outputParameterName = ArrangeDbCommandDefinitionContainingSpecificOutputParameter();

            // Act.
            _commandDefinition.SetOutputParametersBackToObject(parameterSet);

            // Assert.
            Assert.Null(parameterSet.GetType().GetProperty(outputParameterName));
        }

        [Fact]
        public void SetOutputParametersBackToNonDictionaryObject_ObjectIsAnonymous_AssignOutputsToAnonymousObject()
        {
            // Arrange.
            const string outputParameterName = "OutputParameter";

            var parameterSet = new
            {
                OutputParameter = 0
            };
            var outputParameterValue = Faker.ThingsFaker.Create<int>();

            ArrangeDbCommandDefinitionContainingSpecificOutputParameter(outputParameterName);
            _commandDefinition.FakeParameterValue(outputParameterName, outputParameterValue);

            // Act.
            _commandDefinition.SetOutputParametersBackToObject(parameterSet);

            // Assert.
            Assert.Equal(outputParameterValue, parameterSet.OutputParameter);
        }

        [Fact]
        public void SetOutputParametersBackToNonDictionaryObject_ObjectIsStrongTypedAndDoesNotContainPropertyToMapOutput_DoNothing()
        {
            // Arrange.
            var parameterSet = new SimpleParameterSet
            {
                NumericProperty = Faker.ThingsFaker.Create<int>()
            };
            var outputParameterName = ArrangeDbCommandDefinitionContainingSpecificOutputParameter();

            // Act.
            _commandDefinition.SetOutputParametersBackToObject(parameterSet);

            // Assert.
            Assert.Null(parameterSet.GetType().GetProperty(outputParameterName));
        }

        [Fact]
        public void SetOutputParametersBackToObject_ObjectIsStrongTypedAndOutputIsMappedToAnotherName_AssignOutputsToAssociateProperty()
        {
            // Arrange.
            const string outputParameterName = "Number";

            var outputParameterValue = Faker.ThingsFaker.Create<int>();
            var parameterSet = new SpParamMappedParameterSet
            {
                NumericProperty = 0
            };

            ArrangeDbCommandDefinitionContainingSpecificOutputParameter(outputParameterName);
            _commandDefinition.FakeParameterValue(outputParameterName, outputParameterValue);

            // Act.
            _commandDefinition.SetOutputParametersBackToObject(parameterSet);

            // Assert.
            Assert.Equal(outputParameterValue, parameterSet.NumericProperty);
        }

        [Fact]
        public void SetOutputParametersBackToNonDictionaryObject_ObjectIsStrongTyped_AssignOutputsToAssociateProperty()
        {
            // Arrange.
            var outputParameterValue = Faker.ThingsFaker.Create<string>();
            var parameterSet = new SimpleParameterSet
            {
                TextualProperty = string.Empty
            };

            ArrangeDbCommandDefinitionContainingSpecificOutputParameter(nameof(SimpleParameterSet.TextualProperty));
            _commandDefinition.FakeParameterValue(nameof(SimpleParameterSet.TextualProperty), outputParameterValue);

            // Act.
            _commandDefinition.SetOutputParametersBackToObject(parameterSet);

            // Assert.
            Assert.Equal(outputParameterValue, parameterSet.TextualProperty);
        }

        [Fact]
        public void GetOutputParameters_StoredProcedureDoesNotHaveAnyParameters_ReturnEmptyHashtable()
        {
            // Arrange.
            ArrangeDbCommandDefinitionWithEmptyParameterDefinitions();

            // Act.
            var outputParameters = _commandDefinition.GetOutputParameters();

            // Assert.
            Assert.Empty(outputParameters);
        }

        [Fact]
        public void GetOutputParameters_StoredProcedureDoesNotHaveAnyOutputs_ReturnEmptyHashtable()
        {
            // Arrange.
            ArrangeDbCommandDefinitionWithoutOutputParameter();

            // Act.
            var outputParameters = _commandDefinition.GetOutputParameters();

            // Assert.
            Assert.Empty(outputParameters);
        }

        [Theory]
        [InlineData("OutputParameter")]
        [InlineData("outputParameter")]
        [InlineData("outputparameter")]
        [InlineData("OUTPUTPARAMETER")]
        public void GetOutputParameters_StoredProcedureDefinesOutput_ReturnHashtableWithCaseInsensitiveComparison(string outputParameterName)
        {
            // Arrange.
            var outputParameterValue = Faker.ThingsFaker.Create<string>();

            ArrangeDbCommandDefinitionContainingSpecificOutputParameter(outputParameterName);
            _commandDefinition.FakeParameterValue(outputParameterName, outputParameterValue);

            // Act.
            var outputParameters = _commandDefinition.GetOutputParameters();

            // Assert.
            Assert.Equal(outputParameterValue, outputParameters[outputParameterName]);
        }

        private void ArrangeDbCommandDefinitionWithEmptyParameterDefinitions()
            => ArrangeDbCommandDefinitionWithEmptyParameterDefinitions(false);
    }
}