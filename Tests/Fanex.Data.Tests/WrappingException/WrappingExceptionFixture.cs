namespace Fanex.Data.Tests.WrappingException
{
    using System;
    using System.Threading.Tasks;
    using AutoFixture;
    using NSubstitute.Core;
    using Xunit;

    public class WrappingExceptionFixture
    {
        protected WrappingExceptionFixture()
        {
            ConnectionAlias = Faker.ThingsFaker.Create<string>();
            ConnectionString = Faker.ThingsFaker.Create<string>();
            SettingKey = Faker.ThingsFaker.Create<string>();
            StoredProcedureName = Faker.ThingsFaker.Create<string>();
            CommandTimeout = Faker.ThingsFaker.Create<int>();
            FakeCommandDefinition = Faker.FakeDbCommandDefinition(
                ConnectionAlias,
                ConnectionString,
                StoredProcedureName,
                CommandTimeout);
            FakeRunner = FakeCommandDefinition.ReferenceRunner;
        }

        protected static string SplitOnColumn => Faker.SplitOnColumn;

        protected string ConnectionAlias { get; }

        protected string ConnectionString { get; }

        protected string SettingKey { get; }

        protected string StoredProcedureName { get; }

        protected int CommandTimeout { get; }

        protected IStoredProcedureRunner FakeRunner { get; }

        protected DbCommandDefinition FakeCommandDefinition { get; }

        public static object ThrowFakeException(CallInfo callInfo)
        {
            Assert.NotNull(callInfo);
            throw Faker.FakeException();
        }

        public static Task ThrowFakeExceptionAsync(CallInfo callInfo)
            => Task.FromResult(ThrowFakeException(callInfo));

        protected virtual void AssertObjectDbException(Exception exception)
        {
            Assert.IsType<ObjectDbException>(exception);

            if (exception is ObjectDbException objectDbException)
            {
                Assert.Equal(SettingKey, objectDbException.SettingKey);
                Assert.Equal(StoredProcedureName, objectDbException.SpName);
                Assert.Equal(ConnectionAlias, objectDbException.DbName);
                Assert.Equal(ConnectionString, objectDbException.ConnectionString);
                Assert.Equal(CommandTimeout, objectDbException.CommandTimeout);
                Assert.NotNull(objectDbException.ColumnMaps);
                Assert.NotNull(objectDbException.Parameters);
            }
        }
    }
}