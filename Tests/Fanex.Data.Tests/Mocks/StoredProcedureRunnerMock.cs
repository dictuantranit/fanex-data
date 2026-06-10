namespace Fanex.Data.Tests.Mocks
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;

    public class StoredProcedureRunnerMock : StoredProcedureRunner
    {
        public StoredProcedureRunnerMock(string connectionAlias, string connectionString, DbProviderFactory dbProviderFactory)
            : base(connectionAlias, connectionString, dbProviderFactory)
        {
        }

        public override int ParameterIndexShift => default;

        public override bool OptionalParameterSupported => default;

        public override Dictionary<string, DbParameterDefinition> DeriveParameterDefinitions(string storedProcedureName)
            => new Dictionary<string, DbParameterDefinition>(StringComparer.OrdinalIgnoreCase);
    }
}