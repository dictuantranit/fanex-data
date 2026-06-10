namespace Fanex.Data.IntegrationTests
{
    using Xunit;

    [CollectionDefinition(nameof(IntegrationSetupCollection))]
    public sealed class IntegrationSetupCollection : ICollectionFixture<IntegrationSetup>
    {
    }
}