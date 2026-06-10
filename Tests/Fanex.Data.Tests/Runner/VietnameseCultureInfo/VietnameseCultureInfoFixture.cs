namespace Fanex.Data.Tests.Runner.VietnameseCultureInfo
{
    using System;
    using System.Globalization;
    using System.Threading;

    public sealed class VietnameseCultureInfoFixture : IDisposable
    {
        private readonly CultureInfo _previousCultureInfo;

        public VietnameseCultureInfoFixture()
        {
            const string cultureInfoName = "vi-VN";

            var vietnameseCultureInfo = CultureInfo.CreateSpecificCulture(cultureInfoName);

            _previousCultureInfo = Thread.CurrentThread.CurrentCulture;

            CultureInfo.DefaultThreadCurrentCulture = vietnameseCultureInfo;
            Thread.CurrentThread.CurrentCulture = vietnameseCultureInfo;
        }

        public void Dispose()
        {
            CultureInfo.DefaultThreadCurrentCulture = _previousCultureInfo;
            Thread.CurrentThread.CurrentCulture = _previousCultureInfo;
        }
    }
}