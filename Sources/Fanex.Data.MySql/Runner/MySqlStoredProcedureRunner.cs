namespace Fanex.Data.MySql
{
    using System;
    using System.Collections.Generic;
    using MySqlConnector;

    public class MySqlStoredProcedureRunner : StoredProcedureRunner
    {
        public MySqlStoredProcedureRunner(string connectionAlias, string connectionString)
            : base(connectionAlias, connectionString, MySqlConnectorFactory.Instance)
        {
        }

        public override int ParameterIndexShift => 0;

        public override bool OptionalParameterSupported => false;

        public override Dictionary<string, DbParameterDefinition> DeriveParameterDefinitions(string storedProcedureName)
        {
            var discoveryCommand = GetStoredProcedureCommand(storedProcedureName) as MySqlCommand;

            using (CreateSingleUseCommand(discoveryCommand))
            {
                var derivedParameterDefinitions = new Dictionary<string, DbParameterDefinition>(StringComparer.OrdinalIgnoreCase);

                MySqlCommandBuilder.DeriveParameters(discoveryCommand);

                foreach (MySqlParameter parameter in discoveryCommand.Parameters)
                {
                    derivedParameterDefinitions[parameter.GetOriginalName()] = new MySqlParameterDefinition(parameter);
                }

                return derivedParameterDefinitions;
            }
        }
    }
}