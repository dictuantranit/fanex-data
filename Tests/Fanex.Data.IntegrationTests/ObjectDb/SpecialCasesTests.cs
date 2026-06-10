namespace Fanex.Data.IntegrationTests.ObjectDb
{
    using System;
    using Fanex.Data.SampleData.Models;
    using Xunit;

    [Collection(nameof(IntegrationSetupCollection))]
    public class SpecialCasesTests
    {
        [Fact]
        public void ObservedOutputParametersWhenNoResultSetReturned()
        {
            // Arrange.
            const string settingKey = "EmployeesByBirthYear";
            const int invalidBirthYear = 0;

            var objectDb = ObjectDbFactory.CreateInstance(settingKey);
            var inTimeValue = new TimeSpan(1, 2, 3);
            var parameterSet = new
            {
                BirthYear = invalidBirthYear,
                InTime = inTimeValue,
                OutTime = default(TimeSpan)
            };

            // Act.
            var actualResult = objectDb.Query<Employee>(parameterSet);

            // Assert.
            Assert.Empty(actualResult);
            Assert.Equal(inTimeValue, parameterSet.OutTime);
        }

        [Fact]
        public void ObservedOutputParametersWhenSomeResultSetsAreNotConsumed()
        {
            // Arrange.
            const string settingKey = "GetProductByCategoryID";
            const int testedCategoryId = 9;

            var objectDb = ObjectDbFactory.CreateInstance(settingKey);
            var parameterSet = new
            {
                CategoryId = testedCategoryId,
                CategoryName = string.Empty
            };

            // Act.
            using (var multiReader = objectDb.QueryMultiple(parameterSet))
            {
                multiReader.Read<Category>();
            }

            // Assert.
            const string expectedCategoryName = "IT";

            Assert.Equal(expectedCategoryName, parameterSet.CategoryName);
        }
    }
}