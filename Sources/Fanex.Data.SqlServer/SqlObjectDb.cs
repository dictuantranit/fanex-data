namespace Fanex.Data.SqlServer
{
    public class SqlObjectDb : ObjectDb
    {
        public SqlObjectDb(string key, int? commandTimeout = null)
            : base(key, commandTimeout)
        {
            Runner = new SqlStoredProcedureRunner(DbSetting.DbName, DbSetting.ConnectionString);
        }
    }
}