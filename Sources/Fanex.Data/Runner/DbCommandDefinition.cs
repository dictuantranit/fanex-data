namespace Fanex.Data
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Linq;
    using System.Threading;
    using Dapper;
    using static Dapper.SqlMapper;

    public class DbCommandDefinition : DynamicParameters, IParameterCallbacks
    {
        #region Fields

        public const CommandType OnlySupportedCommandType = CommandType.StoredProcedure;

        private readonly Dictionary<string, DbParameter> _addedParameters;
        private readonly bool _ignoreRedundantParameters;

        private IDbCommand _referenceDbCommand;
        private object _latestAssignedParameterSet;
        private bool _hasOutputs;

        #endregion Fields

        #region Constructors

        public DbCommandDefinition(
            IStoredProcedureRunner runner,
            string storedProcedureName,
            int commandTimeout,
            bool ignoreRedundantParameters)
        {
            if (string.IsNullOrWhiteSpace(storedProcedureName))
            {
                throw new ArgumentException("Stored procedure name must not be null or empty.", nameof(storedProcedureName));
            }

            ReferenceRunner = runner ?? throw new ArgumentNullException(nameof(runner));
            StoredProcedureName = storedProcedureName;
            ParameterDefinitions = GetParameterDefinitions();
            CommandTimeout = commandTimeout;
            _addedParameters = new Dictionary<string, DbParameter>(StringComparer.OrdinalIgnoreCase);
            _ignoreRedundantParameters = ignoreRedundantParameters;

            AddOutputParameters();
        }

        public DbCommandDefinition(
            IStoredProcedureRunner runner,
            string storedProcedureName,
            int commandTimeout,
            bool ignoreRedundantParameters,
            IDictionary<string, string> columnMaps)
            : this(runner, storedProcedureName, commandTimeout, ignoreRedundantParameters)
        {
            ColumnMaps = columnMaps;
        }

        [Obsolete("For unit testing purpose only.")]
        internal DbCommandDefinition(IStoredProcedureRunner runner, string storedProcedureName)
        {
            ReferenceRunner = runner ?? throw new ArgumentNullException(nameof(runner));
            StoredProcedureName = storedProcedureName;
            _addedParameters = new Dictionary<string, DbParameter>(StringComparer.OrdinalIgnoreCase);
        }

        #endregion Constructors

        #region Properties

        protected internal string StoredProcedureName { get; }

        protected internal int CommandTimeout { get; }

        protected internal IDictionary<string, string> ColumnMaps { get; }

        protected internal IStoredProcedureRunner ReferenceRunner { get; }

        protected internal DbParameterDefinitionList ParameterDefinitions { get; }

        protected internal CancellationToken CancellationToken { get; set; }

        protected internal DbTransaction Transaction { get; set; }

        protected internal bool Buffered { get; internal set; }
            = true;

        #endregion Properties

        #region Configuring Command and Fetching Parameter Definitions

        public DbCommandDefinition With(CancellationToken cancellationToken)
        {
            CancellationToken = cancellationToken;

            return this;
        }

        public DbCommandDefinition With(DbTransaction transaction)
        {
            Transaction = transaction;

            return this;
        }

        public DbCommandDefinition WithBuffer(bool buffered)
        {
            Buffered = buffered;

            return this;
        }

        public DbCommand ToDbCommand()
        {
            var command = ReferenceRunner.GetStoredProcedureCommand(StoredProcedureName);

            AssignParametersToDbCommand(command);

            command.CommandTimeout = CommandTimeout;

            if (Transaction != null)
            {
                command.Transaction = Transaction;
            }

            return new DbCommandWrapper(command, OnCompleted);
        }

        public CommandDefinition ToDapperCommandDefinition()
            => new CommandDefinition(
                StoredProcedureName,
                this,
                Transaction,
                CommandTimeout,
                OnlySupportedCommandType,
                CommandFlags.Buffered,
                CancellationToken);

        private void AssignParametersToDbCommand(IDbCommand command)
        {
            if (_referenceDbCommand != null)
            {
                throw new InvalidOperationException($"The current {nameof(DbCommandDefinition)} is consumed by another execution.");
            }

            command.Parameters.Clear();
            _referenceDbCommand = command;

            foreach (var parameterInfo in _addedParameters)
            {
                command.Parameters.Add(parameterInfo.Value);
            }
        }

        private DbParameterDefinitionList GetParameterDefinitions()
        {
            if (!DbParameterDefinitionCache.IsCached(this))
            {
                var derivedParameterDefinitions = ReferenceRunner.DeriveParameterDefinitions(StoredProcedureName);

                DbParameterDefinitionCache.Cache(this, derivedParameterDefinitions);
            }

            return DbParameterDefinitionCache.Retrieve(this);
        }

        #endregion Configuring Command and Fetching Parameter Definitions

        #region Adding/Setting/Getting Parameter

        public object GetParameterValue(string parameterName)
        {
            var originalParameterName = ParameterExtensions.GetOriginalParameterName(parameterName);

            if (string.IsNullOrWhiteSpace(originalParameterName))
            {
                throw new ArgumentException(
                    "Parameter name must be meaningful (not null or empty, not contain parameter specializer only).",
                    nameof(parameterName));
            }

            return _addedParameters.TryGetValue(originalParameterName, out var parameter)
                ? parameter.GetOriginalValue()
                : default;
        }

        public void SetParameter(string parameterName, object value)
        {
            var originalParameterName = ParameterExtensions.GetOriginalParameterName(parameterName);

            if (string.IsNullOrWhiteSpace(originalParameterName))
            {
                throw new ArgumentException(
                    "Parameter name must be meaningful (not null or empty, not contain parameter specializer only).",
                    nameof(parameterName));
            }

            SetParameterInternal(originalParameterName, value);
        }

        public void SetParameterValues(object[] values)
        {
            var parameterIndexShift = ReferenceRunner.ParameterIndexShift;

            bool SameNumberAsDefinedParameters()
            {
                var numberOfParametersDefinedByStoredProcedure = ParameterDefinitions.Count - parameterIndexShift;
                var numberOfValuesProvidedForStoredProcedure = values.Length;

                return numberOfParametersDefinedByStoredProcedure == numberOfValuesProvidedForStoredProcedure;
            }

            if (values == null)
            {
                throw new ArgumentNullException(nameof(values));
            }

            if (!SameNumberAsDefinedParameters())
            {
                throw new InvalidOperationException(
                    $"The number of {nameof(values)} does not match the number of parameters defined by the stored procedure.");
            }

            var parameterNames = ParameterDefinitions.Keys.ToArray();

            for (var index = 0; index < values.Length; index++)
            {
                var parameterName = parameterNames[index + parameterIndexShift];

                SetParameterInternal(parameterName, values[index]);
            }
        }

        protected void SetParameterInternal(string parameterName, object value)
        {
            if (_addedParameters.TryGetValue(parameterName, out var parameter))
            {
                parameter.SetValue(value);
            }
            else
            {
                if (ParameterDefinitions.TryGetValue(parameterName, out var parameterDefinition))
                {
                    AddParameter(parameterName, parameterDefinition, value);
                }
                else if (!_ignoreRedundantParameters)
                {
                    throw new InvalidOperationException($"The stored procedure '{StoredProcedureName}' does not define any parameter named '{parameterName}'.");
                }
            }
        }

        private void AddParameter(string parameterName, DbParameterDefinition parameterDefinition, object value)
        {
            var parameter = ReferenceRunner.CreateParameter();

            parameterDefinition.ConfigureToParameter(parameter, value);
            _addedParameters[parameterName] = parameter;
        }

        private void AddOutputParameters()
        {
            foreach (var parameterDefinitionInfo in ParameterDefinitions)
            {
                if (parameterDefinitionInfo.Value.IsOutput)
                {
                    AddParameter(parameterDefinitionInfo.Key, parameterDefinitionInfo.Value, null);
                    _hasOutputs = true;
                }
            }
        }

        #endregion Adding/Setting/Getting Parameter

        #region Get Added Parameters

        public DbParameter[] GetAddedParameters()
            => _addedParameters.Values.ToArray();

        #endregion Get Added Parameters

        #region Assigning Parameters

        public void AssignParameters(object parameterSet)
        {
            if (parameterSet == null || (_ignoreRedundantParameters && (ParameterDefinitions == null || ParameterDefinitions.Count == 0)))
            {
                return;
            }

            _latestAssignedParameterSet = parameterSet;

            if (parameterSet is IDictionary dictionaryTypedParameterSet)
            {
                AssignParametersValueFromDictionary(dictionaryTypedParameterSet);
            }
            else
            {
                AssignParametersValueFromStronglyTypedObject(parameterSet);
            }
        }

        private void AssignParametersValueFromStronglyTypedObject(object parameterSet)
        {
            var parameterSetType = parameterSet.GetType();
            var propertyMaps = parameterSetType.GetPropertyMaps();

            foreach (var propertyMap in propertyMaps)
            {
                var parameterName = propertyMap.Key;
                var value = parameterSet.GetPropertyValue(propertyMap.Value.Property);
                var allowNull = propertyMap.Value.ForcePassingNull ?? !ReferenceRunner.OptionalParameterSupported;

                if (value != null || allowNull)
                {
                    SetParameterInternal(parameterName, value);
                }
            }
        }

        private void AssignParametersValueFromDictionary(IDictionary parameterSet)
        {
            foreach (DictionaryEntry entry in parameterSet)
            {
                SetParameterInternal(entry.Key as string, entry.Value);
            }
        }

        #endregion Assigning Parameters

        #region Handling Outputs

        public Hashtable GetOutputParameters()
        {
            var outputParameters = new Hashtable(StringComparer.OrdinalIgnoreCase);

            SetOutputParametersBackToDictionary(outputParameters);

            return outputParameters;
        }

        public void SetOutputParametersBackToObject(object parameterSet)
        {
            if (!_hasOutputs)
            {
                return;
            }

            if (parameterSet is IDictionary dictionaryTypedParameterSet)
            {
                SetOutputParametersBackToDictionary(dictionaryTypedParameterSet);
            }
            else if (parameterSet != null)
            {
                SetOutputParametersBackToNonDictionaryObject(parameterSet);
            }
        }

        private void SetOutputParametersBackToNonDictionaryObject(object parameterSet)
        {
            var parameterSetType = parameterSet.GetType();
            var propertyMaps = parameterSetType.GetPropertyMaps();

            foreach (var parameterInfo in _addedParameters)
            {
                if (parameterInfo.Value.IsOutput() && propertyMaps.TryGetValue(parameterInfo.Key, out var propertyMap))
                {
                    var value = parameterInfo.Value.GetOriginalValue();

                    parameterSet.SetPropertyValue(propertyMap.Property, value, parameterSetType);
                }
            }
        }

        private void SetOutputParametersBackToDictionary(IDictionary parameterSet)
        {
            foreach (var parameterInfo in _addedParameters)
            {
                if (parameterInfo.Value.IsOutput())
                {
                    var parameterOriginalName = parameterInfo.Key;

                    /*
                     * If the dictionary was instantiated with StringComparer.OrdinalIgnoreCase,
                     * we can compare the parameter name with the key of a DictionaryEntry
                     * without worrying about the case-sensitive.
                     * Otherwise, the parameter name must be converted to uppercase before adding to the dictionary.
                     * It works as an agreed convention between our developers.
                     */
                    if (!parameterSet.Contains(parameterOriginalName))
                    {
                        parameterOriginalName = parameterOriginalName.ToUpperInvariant();
                    }

                    parameterSet[parameterOriginalName] = parameterInfo.Value.GetOriginalValue();
                }
            }
        }

        #endregion Handling Outputs

        #region On Completed

        public void OnCompleted()
            => SetOutputParametersBackToObject(_latestAssignedParameterSet);

        #endregion On Completed

        #region Dapper Parameter

        void IDynamicParameters.AddParameters(IDbCommand command, Identity identity)
        {
            AssignParametersToDbCommand(command);

            if (command is DbCommandWrapper wrappedCommand)
            {
                wrappedCommand.RegisterOnCompleted(OnCompleted);
            }
        }

        #endregion Dapper Parameter
    }
}