namespace Fanex.Data.SqlServer
{
    using System;
    using System.Collections.Generic;
#if NETFRAMEWORK || NETSTANDARD
    using System.Data.SqlClient;
#elif NET5_0_OR_GREATER
    using Microsoft.Data.SqlClient;
#endif

    public class SqlStoredProcedureRunner : StoredProcedureRunner
    {
        public SqlStoredProcedureRunner(string connectionAlias, string connectionString)
            : base(connectionAlias, connectionString, SqlClientFactory.Instance)
        {
        }

        public override int ParameterIndexShift => 1;

        public override bool OptionalParameterSupported => true;

        public override Dictionary<string, DbParameterDefinition> DeriveParameterDefinitions(string storedProcedureName)
        {
            var discoveryCommand = GetStoredProcedureCommand(storedProcedureName) as SqlCommand;

            using (CreateSingleUseCommand(discoveryCommand))
            {
                var derivedParameterDefinitions = new Dictionary<string, DbParameterDefinition>(StringComparer.OrdinalIgnoreCase);

                SqlCommandBuilder.DeriveParameters(discoveryCommand);

                foreach (SqlParameter parameter in discoveryCommand.Parameters)
                {
                    derivedParameterDefinitions[parameter.GetOriginalName()] = new SqlParameterDefinition(parameter);
                }

                return derivedParameterDefinitions;
            }
        }
    }
}