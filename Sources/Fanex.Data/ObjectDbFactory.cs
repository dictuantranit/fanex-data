namespace Fanex.Data
{
    using System;

    public delegate IObjectDb CreateObjectDbFunc(string key, int? commandTimeout = null);

    public static class ObjectDbFactory
    {
        private static readonly object FactoryLock = new object();

        private static bool? inTestingMode;

        [ThreadStatic]
        private static CreateObjectDbFunc threadScopedFactory;

        private static CreateObjectDbFunc sharedFactory;

        public static CreateObjectDbFunc CreateInstance
        {
            get
            {
                if (inTestingMode == true)
                {
                    return threadScopedFactory ??= sharedFactory;
                }

                return sharedFactory;
            }
        }

        public static void Mock(CreateObjectDbFunc factory)
        {
            if (inTestingMode != true)
            {
                throw new InvalidOperationException(
                    $"{nameof(Mock)} could only be invoked in a testing-mode session by using {nameof(DbSettingProviderManager.StartTestingSession)}.");
            }

            if (factory != null)
            {
                lock (FactoryLock)
                {
                    threadScopedFactory = factory;
                }
            }
        }

        public static void SwitchToTestingMode()
        {
            if (inTestingMode == null)
            {
                throw new InvalidOperationException(
                    $"{nameof(SwitchToTestingMode)} could only be invoked in a tesing-mode session by using {nameof(DbSettingProviderManager.StartTestingSession)}.");
            }

            inTestingMode = true;
        }

        public static void SwitchToNormalMode()
        {
            if (inTestingMode == null)
            {
                throw new InvalidOperationException(
                    $"{nameof(SwitchToNormalMode)} could only be invoked in a tesing-mode session by using {nameof(DbSettingProviderManager.StartTestingSession)}.");
            }

            inTestingMode = false;
            threadScopedFactory = null;
        }

        internal static void Reset()
        {
            inTestingMode = null;
            threadScopedFactory = null;
            sharedFactory = null;
        }

        internal static void InitializeFactory(CreateObjectDbFunc factory)
        {
            if (factory != null)
            {
                lock (FactoryLock)
                {
                    sharedFactory = factory;
                }
            }
        }

        internal static void InitializeInTestingMode()
            => inTestingMode = true;
    }
}