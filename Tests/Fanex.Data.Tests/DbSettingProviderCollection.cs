namespace Fanex.Data.Tests
{
    using Xunit;

    [CollectionDefinition(nameof(DbSettingProviderCollection))]
    public class DbSettingProviderCollection : ICollectionFixture<DbSettingProviderFixture>
    {
    }
}