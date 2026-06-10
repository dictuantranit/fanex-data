namespace Fanex.Data.Tests.Mocks
{
    internal class ObjectDbMock : ObjectDb
    {
        public ObjectDbMock(
            IStoredProcedureRunner runner,
            string settingKey,
            DbCommandDefinition commandDefinition)
        {
            Runner = runner;
            SettingKey = settingKey;
            CommandDefinition = commandDefinition;
        }
    }
}