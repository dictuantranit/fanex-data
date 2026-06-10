namespace Fanex.Data.Extensions
{
    using System;

    internal static class StoredProcedureRunnerExtensions
    {
        public static DbCommandDefinition CreateDbCommandDefinition(
            this IStoredProcedureRunner runner,
            IDbSetting setting,
            int commandTimeout,
            bool ignoreRedundantParameters)
        {
            try
            {
                var commandDefinition = new DbCommandDefinition(
                    runner,
                    setting.SpName,
                    commandTimeout,
                    ignoreRedundantParameters,
                    setting.ColumnMaps);

                if (setting.FirmParameters?.Count > 0)
                {
                    commandDefinition.AssignParameters(setting.FirmParameters);
                }

                return commandDefinition;
            }
            catch (Exception ex)
            {
                throw new ObjectDbException(
                    ex,
                    setting.Key,
                    setting.SpName,
                    runner.ConnectionAlias,
                    runner.ConnectionString,
                    commandTimeout,
                    setting.ColumnMaps);
            }
        }
    }
}