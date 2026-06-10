namespace Fanex.Data.Tests.Runner
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using AutoFixture;
    using NSubstitute;
    using Xunit;
    using static Dapper.SqlMapper;

    public partial class DbCommandDefinitionTests
    {
        private readonly IStoredProcedureRunner _fakeRunner;
        private readonly string _storedProcedureName;
        private readonly int _commandTimeout;
        private readonly bool _ignoreRedundantParameters;

        private DbCommandDefinition _commandDefinition;

        public DbCommandDefinitionTests()
        {
            _fakeRunner = Faker.FakeRunner();
            _storedProcedureName = Faker.ThingsFaker.Create<string>();
            _commandTimeout = Faker.ThingsFaker.Create<int>();
            _ignoreRedundantParameters = Faker.ThingsFaker.Create<bool>();
        }

        [Fact]
        public void ConstructorWithParameterSet_RunnerIsNull_ThrowArgumentNullException()
        {
            // Act.
            var exception = Record.Exception(
                () => new DbCommandDefinition(null, _storedProcedureName, _commandTimeout, _ignoreRedundantParameters));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void Constructor_StoredProcedureNameIsNullOrWhitespace_ThrowArgumentException(string storedProcedureName)
        {
            // Act.
            var exception = Record.Exception(
                () => new DbCommandDefinition(_fakeRunner, storedProcedureName, _commandTimeout, _ignoreRedundantParameters));

            // Assert.
            Assert.IsType<ArgumentException>(exception);
        }

        [Fact]
        public void Constructor_StoredProcedureDefinesOutputParameters_AddOutputParametersToCommand()
        {
            // Arrange & Act.
            var outputParameterName = ArrangeDbCommandDefinitionContainingSpecificOutputParameter();

            // Assert.
            Assert.NotNull(_commandDefinition.ObserveDbParameter(outputParameterName));
        }

        [Fact]
        public void Constructor_StoredProcedureDoesNotDefineAnyOutputParameters_DoNotAddAnyParametersToCommand()
        {
            // Arrange & Act.
            ArrangeDbCommandDefinitionWithoutOutputParameter();

            // Assert.
            Assert.Empty(_commandDefinition.GetAddedParameters());
        }

#pragma warning disable CS0618 // Type or member is obsolete. The obsolete is about testing purpose. So we disable it.

        [Fact]
        public void GetParameterDefinitions_ParameterDefinitionsHaveNotBeenCached_CallRunnerDeriveParameterDefinitions()
        {
            // Arrange.
            var procedureName = Faker.ThingsFaker.Create<string>();
            var parameterDefinitions = Faker.FakeDbParameterDefinitions();

            _fakeRunner
                .DeriveParameterDefinitions(Arg.Is(procedureName))
                .Returns(parameterDefinitions);

            // Make sure the parameter definitions have not been cached.
            DbParameterDefinitionCache.Remove(new DbCommandDefinition(_fakeRunner, procedureName));

            // Act.
            _commandDefinition = CreateDbCommandDefinition(procedureName);

            // Assert.
            Assert.NotNull(_commandDefinition);
            _fakeRunner
                .Received()
                .DeriveParameterDefinitions(Arg.Is(procedureName));
        }

        [Fact]
        public void GetParameterDefinitions_ParameterDefinitionsWereCached_DoNotCallRunnerDeriveParameterDefinitions()
        {
            // Arrange.
            var cachedStoredProcedureName = Faker.ThingsFaker.Create<string>();
            var parameterDefinitions = Faker.FakeDbParameterDefinitions();

            DbParameterDefinitionCache.Cache(
                new DbCommandDefinition(_fakeRunner, cachedStoredProcedureName),
                parameterDefinitions);

            // Act.
            _commandDefinition = CreateDbCommandDefinition(cachedStoredProcedureName);

            // Assert.
            Assert.NotNull(_commandDefinition);
            _fakeRunner
                .DidNotReceive()
                .DeriveParameterDefinitions(Arg.Is(cachedStoredProcedureName));
        }

        [Fact]
        public void GetParameterDefinitions_ParameterDefinitionsWereCached_ReturnWhatWereCached()
        {
            // Arrange.
            var cachedStoredProcedureName = Faker.ThingsFaker.Create<string>();
            var preparedParameterDefinitions = Faker.FakeDbParameterDefinitions();

            DbParameterDefinitionCache.Cache(
                new DbCommandDefinition(_fakeRunner, cachedStoredProcedureName),
                preparedParameterDefinitions);

            // Act.
            _commandDefinition = CreateDbCommandDefinition(cachedStoredProcedureName);

            // Assert.
            var cachedParameters = preparedParameterDefinitions.Values.ToArray();
            var gotParameters = _commandDefinition.ParameterDefinitions.Values.ToArray();

            Assert.Equal(cachedParameters, gotParameters);
        }

#pragma warning restore CS0618 // Type or member is obsolete. The obsolete is about testing purpose. So we disable it.

        [Fact]
        public void AddParametersToDapperCommand_HaveNotBeenAssigned_PushAddedParametersToDbCommandPassedByDapper()
        {
            // Arrange.
            var fakeDbCommand = Faker.FakeStoredProcedureCommand(_storedProcedureName);
            var parameterName = ArrangeDbCommandDefinitionContainingSpecificParameter();

            _commandDefinition.FakeParameterValue(parameterName, Faker.ThingsFaker.Create<object>());

            // Act.
            (_commandDefinition as IDynamicParameters).AddParameters(fakeDbCommand, Faker.FakeIdentity());

            // Assert.
            var observedParameter = fakeDbCommand.ObserveDbParameter(parameterName);

            Assert.NotNull(observedParameter);
        }

        [Fact]
        public void AddParametersToDapperCommand_HaveNotBeenAssignedAndNoParameterAddedButHaveOutput_AddOutputToDbCommandPassedByDapper()
        {
            // Arrange.
            var fakeDbCommand = Faker.FakeStoredProcedureCommand(_storedProcedureName);
            var outputParameterName = ArrangeDbCommandDefinitionContainingSpecificOutputParameter();

            // Act.
            (_commandDefinition as IDynamicParameters).AddParameters(fakeDbCommand, Faker.FakeIdentity());

            // Assert.
            var observedParameter = fakeDbCommand.ObserveDbParameter(outputParameterName);

            Assert.NotNull(observedParameter);
        }

        [Fact]
        public void AddParametersToDapperCommand_HaveNotBeenAssignedAndNoOutput_DbCommandPassedByDapperStaysEmpty()
        {
            // Arrange.
            var fakeDbCommand = Faker.FakeStoredProcedureCommand(_storedProcedureName);

            ArrangeDbCommandDefinitionWithoutOutputParameter();

            // Act.
            (_commandDefinition as IDynamicParameters).AddParameters(fakeDbCommand, Faker.FakeIdentity());

            // Assert.
            Assert.Empty(fakeDbCommand.Parameters);
        }

        [Fact]
        public void AddParametersToDapperCommand_BeAssignedToDbCommand_ThrowInvalidOperationException()
        {
            // Arrange.
            var fakeDbCommand = Faker.FakeStoredProcedureCommand(_storedProcedureName);
            var parameterName = ArrangeDbCommandDefinitionContainingSpecificParameter();

            _commandDefinition
                .FakeParameterValue(parameterName, Faker.ThingsFaker.Create<object>())
                .ToDbCommand();

            // Act.
            var exception = Record.Exception(() => (_commandDefinition as IDynamicParameters).AddParameters(fakeDbCommand, Faker.FakeIdentity()));

            // Assert.
            Assert.IsType<InvalidOperationException>(exception);
        }

        [Fact]
        public void ToDbCommand_HaveNotBeenAssigned_PushAddedParametersToNewDbCommand()
        {
            // Arrange.
            var parameterName = ArrangeDbCommandDefinitionContainingSpecificParameter();

            _commandDefinition.FakeParameterValue(parameterName, Faker.ThingsFaker.Create<object>());

            // Act.
            var command = _commandDefinition.ToDbCommand();

            // Assert.
            var observedParameter = command.ObserveDbParameter(parameterName);

            Assert.NotNull(observedParameter);
        }

        [Fact]
        public void ToDbCommand_HaveNotBeenAssignedAndNoParameterAddedButHaveOutput_AddOutputToNewDbCommand()
        {
            // Arrange.
            var outputParameterName = ArrangeDbCommandDefinitionContainingSpecificOutputParameter();

            // Act.
            var command = _commandDefinition.ToDbCommand();

            // Assert.
            var observedParameter = command.ObserveDbParameter(outputParameterName);

            Assert.NotNull(observedParameter);
        }

        [Fact]
        public void ToDbCommand_HaveNotBeenAssignedAndNoOutput_NewDbCommandParametersIsEmpty()
        {
            // Arrange.
            ArrangeDbCommandDefinitionWithoutOutputParameter();

            // Act.
            var command = _commandDefinition.ToDbCommand();

            // Assert.
            Assert.Empty(command.Parameters);
        }

        [Fact]
        public void ToDbCommand_BeAssignedToDbCommand_ThrowInvalidOperationException()
        {
            // Arrange.
            var parameterName = ArrangeDbCommandDefinitionContainingSpecificParameter();

            _commandDefinition
                .FakeParameterValue(parameterName, Faker.ThingsFaker.Create<object>())
                .ToDbCommand();

            // Act.
            var exception = Record.Exception(_commandDefinition.ToDbCommand);

            // Assert.
            Assert.IsType<InvalidOperationException>(exception);
        }

        [Fact]
        public void GetAddedParameters_StoredProcedureHasNoOutputAndNoParameterIsAdded_ReturnEmptyArray()
        {
            // Arrange.
            ArrangeDbCommandDefinitionWithoutOutputParameter();

            // Act.
            var addedParameters = _commandDefinition.GetAddedParameters();

            // Assert.
            Assert.Empty(addedParameters);
        }

        [Fact]
        public void GetAddedParameters_StoredProcedureHasOutputAndNoParameterIsAdded_ReturnedArrayContainsOnlyOutput()
        {
            // Arrange.
            var outputParameterName = ArrangeDbCommandDefinitionContainingSpecificOutputParameter();

            // Act.
            var addedParameters = _commandDefinition.GetAddedParameters();

            // Assert.
            var expectedAddedParameter = addedParameters.ObserveDbParameter(outputParameterName);

            Assert.Single(addedParameters);
            Assert.NotNull(expectedAddedParameter);
        }

        [Fact]
        public void GetAddedParameters_StoredProcedureHasOutputAndOneParameterIsAdded_ReturnedArrayContainsBothTwoOfThem()
        {
            // Arrange.
            var (inputParameterName, outputParameterName) = ArrangeDbCommandDefinitionContainingBothInputAndOutputParameters();

            _commandDefinition.FakeParameterValue(inputParameterName, Faker.ThingsFaker.Create<object>());

            // Act.
            var addedParameters = _commandDefinition.GetAddedParameters();

            // Assert.
            const int expectedNumberOfAddedParameters = 2;

            var expectedInputParameter = addedParameters.ObserveDbParameter(inputParameterName);
            var expectedOutputParameter = addedParameters.ObserveDbParameter(outputParameterName);

            Assert.Equal(expectedNumberOfAddedParameters, addedParameters.Length);
            Assert.NotNull(expectedOutputParameter);
            Assert.NotNull(expectedInputParameter);
        }

        [Fact]
        public void GetParameterValue_ParameterNameIsNull_ThrowArgumentException()
        {
            // Arrange.
            ArrangeDbCommandDefinition();

            // Act.
            var exception = Record.Exception(() => _commandDefinition.GetParameterValue(null));

            // Assert.
            Assert.IsType<ArgumentException>(exception);
        }

        [Fact]
        public void GetParameterValue_ParameterNameIsEmpty_ThrowArgumentException()
        {
            // Arrange.
            ArrangeDbCommandDefinition();

            // Act.
            var exception = Record.Exception(() => _commandDefinition.GetParameterValue(string.Empty));

            // Assert.
            Assert.IsType<ArgumentException>(exception);
        }

        [Theory]
        [InlineData("@")]
        [InlineData("?")]
        [InlineData(":")]
        public void GetParameterValue_ParameterNameContainsOnlyParameterModifier_ThrowArgumentException(string parameterName)
        {
            // Arrange.
            ArrangeDbCommandDefinition();

            // Act.
            var exception = Record.Exception(() => _commandDefinition.GetParameterValue(parameterName));

            // Assert.
            Assert.IsType<ArgumentException>(exception);
        }

        [Fact]
        public void GetParameterValue_ParameterWasAlreadySet_ReturnItsValue()
        {
            // Arrange.
            var parameterName = ArrangeDbCommandDefinitionContainingSpecificParameter();
            var parameterValue = Faker.ThingsFaker.Create<object>();

            _commandDefinition.FakeParameterValue(parameterName, parameterValue);

            // Act.
            var actualValue = _commandDefinition.GetParameterValue(parameterName);

            // Assert.
            Assert.Equal(parameterValue, actualValue);
        }

        [Fact]
        public void GetParameterValue_ParameterIsNotSet_ReturnNull()
        {
            // Arrange.
            var parameterName = ArrangeDbCommandDefinitionContainingSpecificParameter();

            _commandDefinition.FakeParameterValue(parameterName, Faker.ThingsFaker.Create<object>());

            // Act.
            var notSetParameterName = Faker.ThingsFaker.Create<string>();
            var actualValue = _commandDefinition.GetParameterValue(notSetParameterName);

            // Assert.
            Assert.Null(actualValue);
        }

        [Fact]
        public void SetParameter_ParameterNameIsNull_ThrowArgumentException()
        {
            // Arrange.
            var parameterValue = Faker.ThingsFaker.Create<object>();

            ArrangeDbCommandDefinition();

            // Act.
            var exception = Record.Exception(() => _commandDefinition.SetParameter(null, parameterValue));

            // Assert.
            Assert.IsType<ArgumentException>(exception);
        }

        [Fact]
        public void SetParameter_ParameterNameIsEmpty_ThrowArgumentException()
        {
            // Arrange.
            var parameterValue = Faker.ThingsFaker.Create<object>();

            ArrangeDbCommandDefinition();

            // Act.
            var exception = Record.Exception(() => _commandDefinition.SetParameter(string.Empty, parameterValue));

            // Assert.
            Assert.IsType<ArgumentException>(exception);
        }

        [Theory]
        [InlineData("@")]
        [InlineData("?")]
        [InlineData(":")]
        public void SetParameter_ParameterNameContainsOnlyParameterModifier_ThrowArgumentException(string parameterName)
        {
            // Arrange.
            var parameterValue = Faker.ThingsFaker.Create<object>();

            ArrangeDbCommandDefinition();

            // Act.
            var exception = Record.Exception(() => _commandDefinition.SetParameter(parameterName, parameterValue));

            // Assert.
            Assert.IsType<ArgumentException>(exception);
        }

        [Fact]
        public void SetParameter_PassedParameterNameDoesNotMatchAnyDefinedParametersOfSpAndIgnoreRedundantParameterIsFalse_ThrowInvalidOperationException()
        {
            // Arrange.
            ArrangeDbCommandDefinition(ignoreRedundantParameters: false);

            // Act.
            var doesNotExistParameter = Faker.ThingsFaker.Create<string>();
            var doesNotExistParameterValue = Faker.ThingsFaker.Create<object>();
            var exception = Record.Exception(() => _commandDefinition.SetParameter(doesNotExistParameter, doesNotExistParameterValue));

            // Assert.
            Assert.IsType<InvalidOperationException>(exception);
        }

        [Fact]
        public void SetParameter_ParameterWithTheSameNameAlreadyHasValue_OverrideItsOldValue()
        {
            // Arrange.
            var observedParameterName = ArrangeDbCommandDefinitionContainingSpecificParameter();

            _commandDefinition.FakeParameterValue(observedParameterName, Faker.ThingsFaker.Create<object>());

            // Act.
            var newValue = Faker.ThingsFaker.Create<object>();

            _commandDefinition.SetParameter(observedParameterName, newValue);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(observedParameterName);

            Assert.Equal(newValue, observedParameter.GetOriginalValue());
        }

        [Fact]
        public void SetParameter_PassedParameterNameDoesNotMatchAnyDefinedParametersOfSpAndIgnoreRedundantParameterIsTrue_DoNotThrowException()
        {
            // Arrange.
            ArrangeDbCommandDefinition(ignoreRedundantParameters: true);

            // Act.
            var doesNotExistParameter = Faker.ThingsFaker.Create<string>();
            var parameterValue = Faker.ThingsFaker.Create<object>();
            var exception = Record.Exception(() => _commandDefinition.SetParameter(doesNotExistParameter, parameterValue));

            // Assert.
            Assert.Null(exception);
        }

        [Fact]
        public void SetParameterValues_ValuesAreNull_ThrowArgumentNullException()
        {
            // Arrange.
            ArrangeDbCommandDefinition();

            // Act.
            var exception = Record.Exception(() => _commandDefinition.SetParameterValues(null));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public void SetParameterValues_NumberOfValueDoesNotMatchNumberOfDefinedParameters_ThrowInvalidOperationException()
        {
            // Arrange.
            ArrangeDbCommandDefinition();

            var numberOfDefinedParameters = _commandDefinition.ParameterDefinitions.Count;

            // Act.
            var numberOfValues = numberOfDefinedParameters + 1;
            var values = Faker.ThingsFaker.CreateMany<object>(numberOfValues).ToArray();
            var exception = Record.Exception(() => _commandDefinition.SetParameterValues(values));

            // Assert.
            Assert.IsType<InvalidOperationException>(exception);
        }

        [Fact]
        public void SetParameterValues_NumberOfValueMatchesNumberOfDefinedParameters_DoNotAddProviderSelfDefinedParameter()
        {
            // Arrange.
            ArrangeDbCommandDefinition();

            var numberOfDefinedParameters = _commandDefinition.ParameterDefinitions.Count;

            // Act.
            var numberOfValues = numberOfDefinedParameters - _commandDefinition.ReferenceRunner.ParameterIndexShift;
            var values = Faker.ThingsFaker.CreateMany<object>(numberOfValues).ToArray();

            _commandDefinition.SetParameterValues(values);

            // Assert.
            var unexpectedParameter = _commandDefinition.ObserveDbParameter("ReturnVal");

            Assert.Null(unexpectedParameter);
        }

        [Fact]
        public void SetParameterValues_NumberOfValueMatchesNumberOfDefinedParameters_AssignValuesToAssociateParameters()
        {
            // Arrange.
            ArrangeDbCommandDefinitionWithoutOutputParameter();

            var numberOfDefinedParameters = _commandDefinition.ParameterDefinitions.Count;

            // Act.
            var numberOfValues = numberOfDefinedParameters - _commandDefinition.ReferenceRunner.ParameterIndexShift;
            var values = Faker.ThingsFaker.CreateMany<object>(numberOfValues).ToArray();

            _commandDefinition.SetParameterValues(values);

            // Assert.
            var addedParameters = _commandDefinition.GetAddedParameters().Select(parameter => parameter.GetOriginalValue()).ToArray();

            Assert.Equal(values, addedParameters);
        }

        [Fact]
        public void SetParameterValues_NumberOfValueMatchesNumberOfDefinedParameters_OverwriteOldValueOfParameter()
        {
            // Arrange.
            var observedParameterName = ArrangeDbCommandDefinitionContainingSpecificParameter();
            var numberOfDefinedParameters = _commandDefinition.ParameterDefinitions.Count;
            var oldObservedParameterValue = Faker.ThingsFaker.Create<object>();

            _commandDefinition.FakeParameterValue(observedParameterName, oldObservedParameterValue);

            // Act.
            var numberOfValues = numberOfDefinedParameters - _commandDefinition.ReferenceRunner.ParameterIndexShift;
            var values = Faker.ThingsFaker.CreateMany<object>(numberOfValues).ToArray();

            _commandDefinition.SetParameterValues(values);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(observedParameterName);

            Assert.NotEqual(oldObservedParameterValue, observedParameter.GetOriginalValue());
        }

        [Fact]
        public void AssignParameters_NewValuesOverlapValuesOfAddedParameters_ParameterSetOverwritesAddedParameters()
        {
            // Arrange.
            var observedParameterName = ArrangeDbCommandDefinitionContainingSpecificParameter();

            _commandDefinition.FakeParameterValue(observedParameterName, Faker.ThingsFaker.Create<object>());

            // Act.
            var newObservedParameterValue = Faker.ThingsFaker.Create<object>();
            var parameterSet = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                [observedParameterName] = newObservedParameterValue
            };

            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            var observedParameter = _commandDefinition.ObserveDbParameter(observedParameterName);

            Assert.Equal(newObservedParameterValue, observedParameter.GetOriginalValue());
        }

        [Fact]
        public void AssignParameters_ParameterDefinitionsIsEmptyAndIgnoreRedundantIsFalse_ThrowInvalidOperationException()
        {
            // Arrange.
            ArrangeDbCommandDefinitionWithEmptyParameterDefinitions(ignoreRedundantParameters: false);

            // Act.
            var parameterSet = new
            {
                FirstParameter = Faker.ThingsFaker.Create<object>(),
                SecondParameter = Faker.ThingsFaker.Create<object>()
            };
            var exception = Record.Exception(() => _commandDefinition.AssignParameters(parameterSet));

            // Assert.
            Assert.IsType<InvalidOperationException>(exception);
        }

        [Fact]
        public void AssignParameters_ParameterDefinitionsIsEmptyAndIgnoreRedundantIsTrue_DoNotThrowException()
        {
            // Arrange.
            ArrangeDbCommandDefinitionWithEmptyParameterDefinitions(ignoreRedundantParameters: true);

            // Act.
            var parameterSet = new
            {
                FirstParameter = Faker.ThingsFaker.Create<object>(),
                SecondParameter = Faker.ThingsFaker.Create<object>()
            };
            var exception = Record.Exception(() => _commandDefinition.AssignParameters(parameterSet));

            // Assert.
            Assert.Null(exception);
        }

        [Fact]
        public void AssignParameters_ParameterDefinitionsIsEmptyAndIgnoreRedundantIsTrue_AddedParametersIsEmpty()
        {
            // Arrange.
            ArrangeDbCommandDefinitionWithEmptyParameterDefinitions(ignoreRedundantParameters: true);

            // Act.
            var parameterSet = new
            {
                FirstParameter = Faker.ThingsFaker.Create<object>(),
                SecondParameter = Faker.ThingsFaker.Create<object>()
            };

            _commandDefinition.AssignParameters(parameterSet);

            // Assert.
            Assert.Empty(_commandDefinition.GetAddedParameters());
        }

        [Fact]
        public void AssignParameters_ParameterDefinitionsIsEmptyAndParameterSetIsNull_AddedParametersIsEmpty()
        {
            // Arrange.
            ArrangeDbCommandDefinitionWithEmptyParameterDefinitions(ignoreRedundantParameters: true);

            // Act.
            _commandDefinition.AssignParameters(null);

            // Assert.
            Assert.Empty(_commandDefinition.GetAddedParameters());
        }

        [Fact]
        public void AssignParameters_ParameterSetIsNull_AddedParametersStaysWithWhatItHas()
        {
            // Arrange.
            var parameterName = ArrangeDbCommandDefinitionContainingSpecificParameter();

            _commandDefinition.FakeParameterValue(parameterName, Faker.ThingsFaker.Create<object>());

            var addedParameters = _commandDefinition.GetAddedParameters();

            // Act.
            _commandDefinition.AssignParameters(null);

            // Assert.
            var laterAddedParameters = _commandDefinition.GetAddedParameters();

            Assert.True(addedParameters.DeeplyEqualTo(laterAddedParameters));
        }

        [Fact]
        public void AssignParameters_ParameterSetIsNotNull_NewParameterIsAdded()
        {
            // Arrange.
            var observedParameterName = ArrangeDbCommandDefinitionContainingSpecificParameter();

            // Act.
            _commandDefinition.AssignParameters(new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                [observedParameterName] = Faker.ThingsFaker.Create<object>()
            });

            // Assert.
            var addedParameters = _commandDefinition.GetAddedParameters();
            var expectedAddedParameter = addedParameters.ObserveDbParameter(observedParameterName);

            Assert.NotNull(expectedAddedParameter);
        }

        [Fact]
        public void AssignParameters_ParameterSetIsNotNullAndSomeParametersAreAlreadyAdded_MixBothSourcesInTheAddedParameters()
        {
            // Arrange.
            var (firstParameterName, secondParameterName) = ArrangeDbCommandDefinitionContainingTwoSpecificParameters();
            var firstParameterValue = Faker.ThingsFaker.Create<object>();
            var secondParameterValue = Faker.ThingsFaker.Create<object>();

            _commandDefinition.FakeParameterValue(firstParameterName, firstParameterValue);

            // Act.
            _commandDefinition.AssignParameters(new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                [secondParameterName] = secondParameterValue
            });

            // Assert.
            var addedParameters = _commandDefinition.GetAddedParameters();
            var firstAddedParameter = addedParameters.ObserveDbParameter(firstParameterName);
            var secondAddedParameter = addedParameters.ObserveDbParameter(secondParameterName);

            Assert.Equal(firstParameterValue, firstAddedParameter.GetOriginalValue());
            Assert.Equal(secondParameterValue, secondAddedParameter.GetOriginalValue());
        }

        private void ArrangeDbCommandDefinitionWithEmptyParameterDefinitions(bool ignoreRedundantParameters)
        {
            var parameterDefinitions = new Dictionary<string, DbParameterDefinition>(StringComparer.OrdinalIgnoreCase);

            _fakeRunner
                .DeriveParameterDefinitions(Arg.Is(_storedProcedureName))
                .Returns(parameterDefinitions);
            _commandDefinition = CreateDbCommandDefinition(ignoreRedundantParameters);
        }

        private string ArrangeDbCommandDefinitionContainingSpecificParameter()
        {
            var parameterName = Faker.ThingsFaker.Create<string>();

            ArrangeDbCommandDefinitionContainingSpecificParameter(parameterName);

            return parameterName;
        }

        private void ArrangeDbCommandDefinitionContainingSpecificParameter(string parameterName)
            => ArrangeDbCommandDefinitionContainingSpecificParameter(parameterName, _ignoreRedundantParameters);

        private void ArrangeDbCommandDefinitionContainingSpecificParameter(string parameterName, bool ignoreRedundantParameters)
        {
            var parameters = Faker.FakeRandomParametersContainingSpecificParameter(parameterName);
            var parameterDefinitions = Faker.FakeDbParameterDefinitions(parameters);

            _fakeRunner
                .DeriveParameterDefinitions(Arg.Is(_storedProcedureName))
                .Returns(parameterDefinitions);
            _commandDefinition = CreateDbCommandDefinition(ignoreRedundantParameters);
        }

        private (string FirstParameterName, string SecondParameterName) ArrangeDbCommandDefinitionContainingTwoSpecificParameters()
        {
            var firstParameterName = Faker.ThingsFaker.Create<string>();
            var secondParameterName = Faker.ThingsFaker.Create<string>();

            ArrangeDbCommandDefinitionContainingTwoSpecificParameters(firstParameterName, secondParameterName);

            return (firstParameterName, secondParameterName);
        }

        private void ArrangeDbCommandDefinitionContainingTwoSpecificParameters(string firstParameterName, string secondParameterName)
        {
            var parameters = Faker.FakeRandomParametersContainingSpecificParameter(firstParameterName);
            var parameterDefinitions = Faker.FakeDbParameterDefinitions(parameters);
            var secondParameter = Faker.FakeDbParameter(
                secondParameterName,
                Faker.ThingsFaker.Create<DbType>(),
                ParameterDirection.Input);

            parameterDefinitions[secondParameter.GetOriginalName()] = new DbParameterDefinition(secondParameter);

            _fakeRunner
                .DeriveParameterDefinitions(Arg.Is(_storedProcedureName))
                .Returns(parameterDefinitions);
            _commandDefinition = CreateDbCommandDefinition();
        }

        private string ArrangeDbCommandDefinitionContainingSpecificOutputParameter()
        {
            var outputParameterName = Faker.ThingsFaker.Create<string>();

            ArrangeDbCommandDefinitionContainingSpecificOutputParameter(outputParameterName);

            return outputParameterName;
        }

        private void ArrangeDbCommandDefinitionContainingSpecificOutputParameter(string outputParameterName)
        {
            var parameters = Faker.FakeRandomParametersContainingSpecificOutputParameter(outputParameterName);
            var parameterDefinitions = Faker.FakeDbParameterDefinitions(parameters);

            _fakeRunner
                .DeriveParameterDefinitions(Arg.Is(_storedProcedureName))
                .Returns(parameterDefinitions);
            _commandDefinition = CreateDbCommandDefinition();
        }

        private (string InputParameterName, string OutputParameterName) ArrangeDbCommandDefinitionContainingBothInputAndOutputParameters()
        {
            var inputParameterName = Faker.ThingsFaker.Create<string>();
            var outputParameterName = Faker.ThingsFaker.Create<string>();
            var parameters = Faker.FakeRandomParametersContainingSpecificOutputParameter(outputParameterName);
            var parameterDefinitions = Faker.FakeDbParameterDefinitions(parameters);
            var inputParameter = Faker.FakeDbParameter(
                inputParameterName,
                Faker.ThingsFaker.Create<DbType>(),
                ParameterDirection.Input);

            parameterDefinitions[inputParameter.GetOriginalName()] = new DbParameterDefinition(inputParameter);

            _fakeRunner
                .DeriveParameterDefinitions(Arg.Is(_storedProcedureName))
                .Returns(parameterDefinitions);
            _commandDefinition = CreateDbCommandDefinition();

            return (inputParameterName, outputParameterName);
        }

        private void ArrangeDbCommandDefinitionWithoutOutputParameter()
        {
            var parameterDefinitions = Faker.FakeDbParameterDefinitionsWithoutOutputParameter();

            _fakeRunner
                .DeriveParameterDefinitions(Arg.Is(_storedProcedureName))
                .Returns(parameterDefinitions);
            _commandDefinition = CreateDbCommandDefinition();
        }

        private void ArrangeDbCommandDefinition()
            => ArrangeDbCommandDefinition(_ignoreRedundantParameters);

        private void ArrangeDbCommandDefinition(bool ignoreRedundantParameters)
        {
            var parameterDefinitions = Faker.FakeDbParameterDefinitions();

            _fakeRunner
                .DeriveParameterDefinitions(Arg.Is(_storedProcedureName))
                .Returns(parameterDefinitions);
            _commandDefinition = CreateDbCommandDefinition(ignoreRedundantParameters);
        }

        private DbCommandDefinition CreateDbCommandDefinition()
            => CreateDbCommandDefinition(_storedProcedureName);

        private DbCommandDefinition CreateDbCommandDefinition(string storedProcedureName)
            => CreateDbCommandDefinition(storedProcedureName, _commandTimeout, _ignoreRedundantParameters);

        private DbCommandDefinition CreateDbCommandDefinition(bool ignoreRedundantParameters)
            => CreateDbCommandDefinition(_storedProcedureName, _commandTimeout, ignoreRedundantParameters);

        private DbCommandDefinition CreateDbCommandDefinition(string storedProcedureName, int commandTimeout, bool ignoreRedundantParameters)
            => new DbCommandDefinition(
                _fakeRunner,
                storedProcedureName,
                commandTimeout,
                ignoreRedundantParameters);
    }
}