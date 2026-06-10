namespace Fanex.Data.Tests.Runner
{
    using System.Collections.Generic;
    using AutoFixture;
    using Xunit;

    public class DbParameterDefinitionCacheTests
    {
        private readonly DbCommandDefinition _commandDefinition;
        private readonly Dictionary<string, DbParameterDefinition> _parameterDefinitions;

        public DbParameterDefinitionCacheTests()
        {
            var storedProcedureName = Faker.ThingsFaker.Create<string>();

            _commandDefinition = Faker.FakeDbCommandDefinition(storedProcedureName);
            _parameterDefinitions = Faker.FakeDbParameterDefinitions();
        }

        [Fact]
        public void Cache_Always_CacheDbParameterDefinitionListAssociatingWithConnectionString()
        {
            // Act.
            DbParameterDefinitionCache.Cache(_commandDefinition, _parameterDefinitions);

            // Assert.
            Assert.True(DbParameterDefinitionCache.IsCached(_commandDefinition));
        }

        [Fact]
        public void Retrieve_DbParameterDefinitionListIsAlreadyInCache_ReturnedDbParameterDefinitionListAndOriginAreTheSame()
        {
            // Arrange.
            DbParameterDefinitionCache.Cache(_commandDefinition, _parameterDefinitions);

            // Act.
            var cachedParameterDefinitionList = DbParameterDefinitionCache.Retrieve(_commandDefinition);

            // Assert.
            Assert.Equal(_parameterDefinitions, cachedParameterDefinitionList);
        }

        [Fact]
        public void Retrieve_NoDbParameterDefinitionListWasCached_ReturnNull()
        {
            // Arrange.
            DbParameterDefinitionCache.Clear();

            // Act.
            var cachedParameterDefinitionList = DbParameterDefinitionCache.Retrieve(_commandDefinition);

            // Assert.
            Assert.Null(cachedParameterDefinitionList);
        }

        [Fact]
        public void IsCached_DbParameterDefinitionListIsAlreadyInCache_ReturnTrue()
        {
            // Arrange.
            DbParameterDefinitionCache.Cache(_commandDefinition, _parameterDefinitions);

            // Act.
            var isCached = DbParameterDefinitionCache.IsCached(_commandDefinition);

            // Assert.
            Assert.True(isCached);
        }

        [Fact]
        public void IsCached_NoDbParameterDefinitionListWasCached_ReturnFalse()
        {
            // Arrange.
            DbParameterDefinitionCache.Clear();

            // Act.
            var isCached = DbParameterDefinitionCache.IsCached(_commandDefinition);

            // Assert.
            Assert.False(isCached);
        }
    }
}