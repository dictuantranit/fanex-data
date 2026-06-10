namespace Fanex.Data.Tests
{
    using System;
    using System.Threading;
    using NSubstitute;
    using Xunit;

    public sealed class ObjectDbFactoryTests : IDisposable
    {
        [Fact]
        public void CreateInstance_InNormalMode_ReturnSharedFactory()
        {
            // Arrange.
            var sharedFactory = RegisterSharedFactory();

            // Act.
            var factory = ObjectDbFactory.CreateInstance;

            // Assert.
            Assert.Same(sharedFactory, factory);
        }

        [Fact]
        public void CreateInstance_InTestingModeWithNoMocking_ReturnSharedFactory()
        {
            // Arrange.
            var sharedFactory = RegisterSharedFactory();

            ArrangeTestingMode();

            // Act.
            var factory = ObjectDbFactory.CreateInstance;

            // Assert.
            Assert.Same(sharedFactory, factory);
        }

        [Fact]
        public void CreateInstance_InTestingMode_CreatedInstanceIsTheSameAsMockedFactory()
        {
            // Arrange.
            var mockFactory = Substitute.For<CreateObjectDbFunc>();

            ArrangeTestingMode();
            ObjectDbFactory.Mock(mockFactory);

            // Act.
            var expectedFactory = ObjectDbFactory.CreateInstance;

            // Assert.
            Assert.Same(mockFactory, expectedFactory);
        }

        [Fact]
        public void CreateInstance_InTestingMode_TwoThreadsReturnDifferentReferences()
        {
            // Arrange.
            var firstMockFactory = Substitute.For<CreateObjectDbFunc>();
            var secondMockFactory = Substitute.For<CreateObjectDbFunc>();

            ArrangeTestingMode();
            ObjectDbFactory.Mock(firstMockFactory);

            // Act.
            var anotherThreadFactory = default(CreateObjectDbFunc);
            var newThread = new Thread(() =>
            {
                ObjectDbFactory.Mock(secondMockFactory);

                anotherThreadFactory = ObjectDbFactory.CreateInstance;
            });

            newThread.Start();
            newThread.Join();

            var currentThreadFactory = ObjectDbFactory.CreateInstance;

            // Assert.
            Assert.NotSame(currentThreadFactory, anotherThreadFactory);
        }

        [Fact]
        public void CreateInstance_InNormalMode_TwoThreadsReturnTheSameInstanceReference()
        {
            // Arrange.
            RegisterSharedFactory();

            // Act.
            var anotherThreadFactory = default(CreateObjectDbFunc);
            var newThread = new Thread(() =>
            {
                anotherThreadFactory = ObjectDbFactory.CreateInstance;
            });

            newThread.Start();
            newThread.Join();

            var currentThreadFactory = ObjectDbFactory.CreateInstance;

            // Assert.
            Assert.Same(currentThreadFactory, anotherThreadFactory);
        }

        [Fact]
        public void Mock_BeingCalledInNormalMode_ThrowInvalidOperationException()
        {
            // Act.
            var exception = Record.Exception(() => ObjectDbFactory.Mock(Substitute.For<CreateObjectDbFunc>()));

            // Assert.
            Assert.IsType<InvalidOperationException>(exception);
        }

        [Fact]
        public void Mock_BeingCalledInTestingMode_DoNotThrowException()
        {
            // Arrange.
            ArrangeTestingMode();

            // Act.
            var exception = Record.Exception(() => ObjectDbFactory.Mock(Substitute.For<CreateObjectDbFunc>()));

            // Assert.
            Assert.Null(exception);
        }

        [Fact]
        public void SwitchToTestingMode_SwitchingInNormalMode_ThrowInvalidOperationException()
        {
            // Act.
            var exception = Record.Exception(ObjectDbFactory.SwitchToTestingMode);

            // Assert.
            Assert.IsType<InvalidOperationException>(exception);
        }

        [Fact]
        public void SwitchToTestingMode_SwitchingInTestingMode_DoNotThrowException()
        {
            // Arrange.
            ArrangeTestingMode();

            // Act.
            var exception = Record.Exception(ObjectDbFactory.SwitchToTestingMode);

            // Assert.
            Assert.Null(exception);
        }

        [Fact]
        public void SwitchToNormalMode_SwitchingInNormalMode_ThrowInvalidOperationException()
        {
            // Act.
            var exception = Record.Exception(ObjectDbFactory.SwitchToNormalMode);

            // Assert.
            Assert.IsType<InvalidOperationException>(exception);
        }

        [Fact]
        public void SwitchToNormalMode_SwitchingInTestingMode_DoNotThrowException()
        {
            // Arrange.
            ArrangeTestingMode();

            // Act.
            var exception = Record.Exception(ObjectDbFactory.SwitchToNormalMode);

            // Assert.
            Assert.Null(exception);
        }

        private static void ArrangeTestingMode()
            => ObjectDbFactory.InitializeInTestingMode();

        private static CreateObjectDbFunc RegisterSharedFactory()
        {
            var sharedFactory = Substitute.For<CreateObjectDbFunc>();

            ObjectDbFactory.InitializeFactory(sharedFactory);

            return sharedFactory;
        }

        public void Dispose()
            => ObjectDbFactory.Reset();
    }
}