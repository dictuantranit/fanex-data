namespace Fanex.Data.Tests.Extensions.Dapper
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Threading;
    using Fanex.Data.Tests.ParameterSets;
    using Xunit;

    public class CustomTypeMapTests
    {
        private readonly Type _mappedType;
        private readonly IDictionary<string, string> _customMapping;

        private CustomTypeMap _typeMap;

        public CustomTypeMapTests()
        {
            _mappedType = typeof(SimpleParameterSet);
            _customMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        [Fact]
        public void GetMappedProperty_EmptyCustomMappingAndColumnNameMatchesPropertyName_ReturnMatchedProperty()
        {
            // Arrange.
            const string columnName = nameof(SimpleParameterSet.TextualProperty);

            _typeMap = new CustomTypeMap(_mappedType, _customMapping);

            // Act.
            var memberMap = _typeMap.GetMember(columnName);

            // Assert.
            Assert.Equal(columnName, memberMap.Property.Name);
        }

        [Fact]
        public void GetMappedProperty_EmptyCustomMappingAndColumnNameDiffersFromPropertyName_ReturnNull()
        {
            // Arrange.
            const string columnName = "Binary";

            _typeMap = new CustomTypeMap(_mappedType, _customMapping);

            // Act.
            var memberMap = _typeMap.GetMember(columnName);

            // Assert.
            Assert.Null(memberMap);
        }

        [Fact]
        public void GetMappedProperty_ColumnNameAndPropertyNameAreMappedInCustomMapping_ReturnMappedProperty()
        {
            // Arrange.
            const string columnName = "Number";

            const string mappedPropertyName = nameof(SimpleParameterSet.NumericProperty);

            _customMapping[columnName] = mappedPropertyName;
            _typeMap = new CustomTypeMap(_mappedType, _customMapping);

            // Act.
            var memberMap = _typeMap.GetMember(columnName);

            // Assert.
            Assert.Equal(mappedPropertyName, memberMap.Property.Name);
        }

        [Fact]
        public void GetMappedProperty_NameOfMappedColumnIsTheSameAsUnmappedProperty_ReturnMappedProperty()
        {
            // Arrange.
            const string mappedColumnName = nameof(SimpleParameterSet.DateTimeProperty);
            const string mappedPropertyName = nameof(SimpleParameterSet.NumericProperty);

            _customMapping[mappedColumnName] = mappedPropertyName;
            _typeMap = new CustomTypeMap(_mappedType, _customMapping);

            // Act.
            var memberMap = _typeMap.GetMember(mappedColumnName);

            // Assert.
            Assert.Equal(mappedPropertyName, memberMap.Property.Name);
        }

        [Fact]
        public void GetMappedProperty_MappingWithSpecificType_ReturnPropertyOfExpectedType()
        {
            // Arrange.
            const string mappedColumnNameInCommon = "Text";

            const string expectedMappedType = nameof(SimpleParameterSet);
            const string ignoredMappedType = nameof(SpParamMappedParameterSet);
            const string expectedPropertyName = nameof(SimpleParameterSet.TextualProperty);
            const string ignoredPropertyName = nameof(SpParamMappedParameterSet.NullableProperty);

            _customMapping[$"{mappedColumnNameInCommon};{ignoredMappedType}"] = ignoredPropertyName;
            _customMapping[$"{mappedColumnNameInCommon};{expectedMappedType}"] = expectedPropertyName;
            _typeMap = new CustomTypeMap(_mappedType, _customMapping);

            // Act.
            var memberMap = _typeMap.GetMember(mappedColumnNameInCommon);

            // Assert.
            Assert.Equal(expectedPropertyName, memberMap.Property.Name);
            Assert.Equal(_mappedType, memberMap.Property.DeclaringType);
        }

        [Fact]
        public void GetMappedProperty_CustomMappingDoesNotContainSpecificMapping_ReturnNull()
        {
            // Arrange.
            const string mappedColumnName = "Nullable";

            const string ignoredMappedType = nameof(SpParamMappedParameterSet);
            const string ignoredPropertyName = nameof(SpParamMappedParameterSet.NullableProperty);

            _customMapping[$"{mappedColumnName};{ignoredMappedType}"] = ignoredPropertyName;
            _typeMap = new CustomTypeMap(_mappedType, _customMapping);

            // Act.
            var memberMap = _typeMap.GetMember(mappedColumnName);

            // Assert.
            Assert.Null(memberMap);
        }

        [Fact]
        public void ExtendCustomMapping_DuplicateWithExistingMappedColumnName_DoNotOverwriteExistingMapping()
        {
            // Arrange.
            const string duplicatedMappedColumnName = "DateTime";

            const string firstMappedPropertyName = nameof(SimpleParameterSet.DateTimeProperty);
            const string laterMappedPropertyName = nameof(SimpleParameterSet.NumericProperty);
            var newCustomMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [duplicatedMappedColumnName] = laterMappedPropertyName
            };

            _customMapping[duplicatedMappedColumnName] = firstMappedPropertyName;
            _typeMap = new CustomTypeMap(_mappedType, _customMapping);

            // Act.
            _typeMap.ExtendCustomMapping(newCustomMapping);

            // Assert.
            var finalMappedMember = _typeMap.GetMember(duplicatedMappedColumnName);

            Assert.Equal(firstMappedPropertyName, finalMappedMember.Property.Name);
        }

        [Fact]
        public void ExtendCustomMapping_MatchWithExistingMappedColumnNameByCaseInsensitive_DoNotOverwriteExistingMapping()
        {
            // Arrange.
            const string duplicatedMappedColumnName = "Number";

            const string firstMappedPropertyName = nameof(SimpleParameterSet.NumericProperty);
            const string laterMappedPropertyName = nameof(SimpleParameterSet.TextualProperty);
            var duplicatedMappedColumnNameByCaseInsensitive = duplicatedMappedColumnName.ToLowerInvariant();
            var newCustomMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [duplicatedMappedColumnNameByCaseInsensitive] = laterMappedPropertyName
            };

            _customMapping[duplicatedMappedColumnName] = firstMappedPropertyName;
            _typeMap = new CustomTypeMap(_mappedType, _customMapping);

            // Act.
            _typeMap.ExtendCustomMapping(newCustomMapping);

            // Assert.
            var finalMappedMember = _typeMap.GetMember(duplicatedMappedColumnName);

            Assert.Equal(firstMappedPropertyName, finalMappedMember.Property.Name);
        }

        [Fact]
        public void ExtendCustomMapping_MappedTypeIsIncorrect_Ignore()
        {
            // Arrange.
            const string columnName = "Null";

            const string incorrectlyMappedTypeName = nameof(SpParamMappedParameterSet);
            const string mappedPropertyName = nameof(SpParamMappedParameterSet.NullableProperty);
            var newCustomMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [$"{columnName};{incorrectlyMappedTypeName}"] = mappedPropertyName
            };

            _typeMap = new CustomTypeMap(_mappedType, _customMapping);

            // Act.
            _typeMap.ExtendCustomMapping(newCustomMapping);

            // Assert.
            var mappedMember = _typeMap.GetMember(columnName);

            Assert.Null(mappedMember);
        }

        [Fact]
        public void ExtendCustomMapping_BeCalledInAnotherThread_DoNotInterruptGetMember()
        {
            // Arrange.
            const string columnName = "DT";

            var newCustomMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [$"{columnName};{nameof(SpParamMappedParameterSet)}"] = nameof(SpParamMappedParameterSet.DateTimeProperty)
            };

            _customMapping[columnName] = nameof(SimpleParameterSet.DateTimeProperty);
            _typeMap = new CustomTypeMap(_mappedType, _customMapping);

            // Act.
            var gettingMemberException = default(Exception);
            var gettingMemberThread = new Thread(() =>
            {
                gettingMemberException = Record.Exception(() => _typeMap.GetMember(columnName));
            });

            gettingMemberThread.Start();
            gettingMemberThread.Join();

            var extendingCustomMappingException = Record.Exception(() => _typeMap.ExtendCustomMapping(newCustomMapping));

            // Assert.
            Assert.Null(gettingMemberException);
            Assert.Null(extendingCustomMappingException);
        }

        [Fact]
        public void GetConstructorParameter_ColumnNameIsMappedWithAConstructorParameterName_ReturnMappedConstructorParameter()
        {
            // Arrange.
            const string columnName = "Unchangeable Text";
            const string constructorParameterName = "unchangeableText";

            var mappedType = typeof(ImmutableParameterSet);
            var firstParameterizedConstructor = mappedType
                .GetConstructors(BindingFlags.Instance | BindingFlags.Public)
                .FirstOrDefault(constructor => constructor.GetParameters().Length > 0);

            _customMapping[columnName] = constructorParameterName;
            _typeMap = new CustomTypeMap(mappedType, _customMapping);

            // Act.
            var mappedConstructorParameter = _typeMap.GetConstructorParameter(firstParameterizedConstructor, columnName);

            // Assert.
            Assert.Equal(constructorParameterName, mappedConstructorParameter.Parameter.Name);
        }

        [Fact]
        public void GetConstructorParameter_ColumnNameIsNotMappedWithAnyConstructorParameterName_ThrowException()
        {
            // Arrange.
            const string columnName = "Unchangeable Text";

            var mappedType = typeof(ImmutableParameterSet);
            var firstParameterizedConstructor = mappedType
                .GetConstructors(BindingFlags.Instance | BindingFlags.Public)
                .FirstOrDefault(constructor => constructor.GetParameters().Length > 0);

            _customMapping[columnName] = nameof(ImmutableParameterSet.UnchangeableTextualProperty);
            _typeMap = new CustomTypeMap(mappedType, _customMapping);

            // Act.
            var exception = Record.Exception(() => _typeMap.GetConstructorParameter(firstParameterizedConstructor, columnName));

            // Assert.
            Assert.NotNull(exception);
        }
    }
}