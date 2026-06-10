namespace Fanex.Data.MySql
{
    public sealed class MySqlObjectDb : ObjectDb
    {
        public MySqlObjectDb(string key, int? commandTimeout = null)
            : base(key, commandTimeout)
        {
            Runner = new MySqlStoredProcedureRunner(DbSetting.DbName, DbSetting.ConnectionString);
        }
    }
}