namespace Fanex.Data.Tests.Mocks
{
    using System.Collections.Generic;

    public class DbSettingProviderBaseMock : DbSettingProviderBase
    {
        public DbSettingProviderBaseMock(string resourcePath)
            : base(resourcePath)
        {
        }

        public IDictionary<string, IDbSetting> InternalSettingDataSource { get; set; }

        public override IDictionary<string, IDbSetting> SettingDataSource => InternalSettingDataSource;

        public override DbSettingProviderBase DeleteSetting(IDbSetting setting)
            => this;

        public override DbSettingProviderBase InsertSetting(IDbSetting setting)
            => this;

        public override DbSettingProviderBase UpdateSetting(IDbSetting setting)
            => this;

        public override void Start()
        {
        }
    }
}