namespace Fanex.Data.MySql
{
    using System.Data.Common;
    using MySqlConnector;

    internal sealed class MySqlParameterDefinition : DbParameterDefinition
    {
        public MySqlParameterDefinition(MySqlParameter parameter)
            : base(parameter)
            => MySqlDbType = parameter.MySqlDbType;

        public MySqlDbType MySqlDbType { get; }

        public override void ConfigureToParameter(DbParameter parameter, object value)
        {
            base.ConfigureToParameter(parameter, value);

            if (parameter is MySqlParameter mySqlParameter)
            {
                mySqlParameter.MySqlDbType = MySqlDbType;
            }
        }
    }
}