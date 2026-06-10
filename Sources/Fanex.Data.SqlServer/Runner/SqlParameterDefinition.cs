namespace Fanex.Data.SqlServer
{
    using System.Data;
    using System.Data.Common;
#if NETFRAMEWORK || NETSTANDARD
    using System.Data.SqlClient;
#elif NET5_0_OR_GREATER
    using Microsoft.Data.SqlClient;
#endif
    public sealed class SqlParameterDefinition : DbParameterDefinition
    {
        public SqlParameterDefinition(SqlParameter parameter)
            : base(parameter)
            => SqlDbType = parameter.SqlDbType;

        public SqlDbType SqlDbType { get; }

        public override void ConfigureToParameter(DbParameter parameter, object value)
        {
            base.ConfigureToParameter(parameter, value);

            if (parameter is SqlParameter sqlParameter)
            {
                sqlParameter.SqlDbType = SqlDbType;
            }
        }
    }
}