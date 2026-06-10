namespace Fanex.Data.Repository.Tests
{
    public class DynamicRepositoryFixture
    {
        public DynamicRepositoryFixture()
            => Repository = new DynamicRepository();

        public IDynamicRepository Repository { get; }
    }
}