namespace Fanex.Data.Tests.Extensions.Dapper
{
    using System;
    using System.Collections.Generic;
    using Xunit;

    public class SqlMapperExtensionsTests
    {
        [Fact]
        public void SetTypeMaps_TypesIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var customMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            // Act.
            var exception = Record.Exception(() => SqlMapperExtensions.SetTypeMaps(customMapping, null));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }
    }
}