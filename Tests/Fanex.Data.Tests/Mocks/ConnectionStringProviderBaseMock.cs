namespace Fanex.Data.Tests.Mocks
{
    using System;

    public class ConnectionStringProviderBaseMock : ConnectionStringProviderBase
    {
        public ConnectionStringProviderBaseMock(Func<string, string> passwordDecryptor)
            => PasswordDecryptor = passwordDecryptor;
    }
}