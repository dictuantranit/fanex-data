namespace Fanex.Data.Tests.Configuration.Connections
{
    using System;
    using System.Collections.Generic;
    using System.Security.Cryptography;
    using Xunit;

    public class CryptographyTests
    {
        public static IEnumerable<object[]> DecryptingPasswordTestCase()
        {
            yield return new object[] { "TBAw8F+PqCx3u382anlnOVRxKIJYMsMwXVn1hJpeyKk==", "%bodbDownlineNetLogin4484" };
            yield return new object[] { "JkGqG1eiFgJVt52ungxsF09Bb93UGHeR=", "415SDfdgvv@rtg2^" };
            yield return new object[] { "i9hNnaZltx04XF6oTNOKTnvvtLC/zfxr=", "%bodbAdminNetLogin2587" };
            yield return new object[] { "vYhXhbKA6zC1WQWpIuYv+mkQuVzTh/dP=", "%bodbExtAccNetLogin6534" };
        }

        public static IEnumerable<object[]> EncryptingPasswordTestCase()
        {
            yield return new object[] { "%bodbDownlineNetLogin4484", "TBAw8F+PqCx3u382anlnOVRxKIJYMsMwXVn1hJpeyKk=" };
            yield return new object[] { "415SDfdgvv@rtg2^", "JkGqG1eiFgJVt52ungxsF09Bb93UGHeR" };
            yield return new object[] { "%bodbAdminNetLogin2587", "i9hNnaZltx04XF6oTNOKTnvvtLC/zfxr" };
            yield return new object[] { "%bodbExtAccNetLogin6534", "vYhXhbKA6zC1WQWpIuYv+mkQuVzTh/dP" };
        }

        public static IEnumerable<object[]> DecryptingConnectionStringTestCase()
        {
            yield return new object[]
            {
                "Data Source=10.40.40.191;Initial Catalog=CustDB;integrated security=false; user id=bodbDownlineNet; password=TBAw8F+PqCx3u382anlnOVRxKIJYMsMwXVn1hJpeyKk==",
                "Data Source=10.40.40.191;Initial Catalog=CustDB;integrated security=false;user id=bodbDownlineNet;password=%bodbDownlineNetLogin4484"
            };
            yield return new object[]
            {
                "Data Source=10.40.40.23;Initial Catalog=bodb_TGRS;integrated security=false; User ID=bodbTGRSNet;Password=JkGqG1eiFgJVt52ungxsF09Bb93UGHeR=",
                "Data Source=10.40.40.23;Initial Catalog=bodb_TGRS;integrated security=false;User ID=bodbTGRSNet;Password=415SDfdgvv@rtg2^"
            };
            yield return new object[]
            {
                "Data Source=10.40.40.32;Initial Catalog=CustDB;integrated security=false; User ID=bodbAdminNet;Password=i9hNnaZltx04XF6oTNOKTnvvtLC/zfxr=",
                "Data Source=10.40.40.32;Initial Catalog=CustDB;integrated security=false;User ID=bodbAdminNet;Password=%bodbAdminNetLogin2587"
            };
            yield return new object[]
            {
                "Data Source=10.40.40.17;Initial Catalog=bodb02;integrated security=false; user id=bodbExtAccNet; password=vYhXhbKA6zC1WQWpIuYv+mkQuVzTh/dP=",
                "Data Source=10.40.40.17;Initial Catalog=bodb02;integrated security=false;user id=bodbExtAccNet;password=%bodbExtAccNetLogin6534"
            };
        }

        [Fact]
        public void DecryptPassword_InputEncryptedPasswordIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            string encryptedPassword = null;

            // Act.
            var exception = Record.Exception(() => Cryptography.DecryptPassword(encryptedPassword));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Theory]
        [MemberData(nameof(DecryptingPasswordTestCase))]
        public void DecryptPassword_InputEncryptedPasswordIsNotNull_ReturnPlainPassword(
            string encryptedPassword,
            string expectedPlainPassword)
        {
            // Act.
            var returnedPassword = Cryptography.DecryptPassword(encryptedPassword);

            // Assert.
            Assert.Equal(expectedPlainPassword, returnedPassword);
        }

        [Fact]
        public void DecryptPassword_IncorrectlyEncryptedPassword_ThrowCryptographicException()
        {
            // Arrange.
            const string incorrectlyEncryptedPassword = "aa==";

            // Act.
            var exception = Record.Exception(() => Cryptography.DecryptPassword(incorrectlyEncryptedPassword));

            // Assert.
            Assert.IsType<CryptographicException>(exception);
        }

        [Fact]
        public void EncryptPassword_InputPlainPasswordIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            string plainPassword = null;

            // Act.
            var exception = Record.Exception(() => Cryptography.EncryptPassword(plainPassword));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Theory]
        [MemberData(nameof(EncryptingPasswordTestCase))]
        public void EncryptPassword_InputPlainPasswordIsNotNull_ReturnEncryptedPassword(
            string plainPassword,
            string expectedEncryptedPassword)
        {
            // Act.
            var returnedPassword = Cryptography.EncryptPassword(plainPassword);

            // Assert.
            Assert.Equal(expectedEncryptedPassword, returnedPassword);
        }

        [Fact]
        public void DecryptConnectionString_InputConnectionStringIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            string connectionString = null;

            // Act.
            var exception = Record.Exception(() => Cryptography.DecryptConnectionString(connectionString));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Theory]
        [MemberData(nameof(DecryptingConnectionStringTestCase))]
        public void DecryptConnectionString_InputConnectionStringIsNotNull_ReturnPlainConnectionString(
            string connectionStringWithEncryptedPassword,
            string expectedConnectionStringWithPlainPassword)
        {
            // Act.
            var returnedConnectionString = Cryptography.DecryptConnectionString(connectionStringWithEncryptedPassword);

            // Assert.
            Assert.Equal(expectedConnectionStringWithPlainPassword, returnedConnectionString, true);
        }

        [Fact]
        public void DecryptConnectionString_ConnectionStringDoesNotContainPassword_ReturnOriginalConnectionString()
        {
            // Arrange
            const string originalConnectionString = "Data Source=10.40.40.191;Initial Catalog=CustDB;User ID=sa";

            // Act.
            var returnedConnectionString = Cryptography.DecryptConnectionString(originalConnectionString);

            // Assert.
            Assert.Equal(originalConnectionString, returnedConnectionString);
        }
    }
}