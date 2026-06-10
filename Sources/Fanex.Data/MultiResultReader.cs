namespace Fanex.Data
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class MultiResultReader : IMultiResultReader
    {
        #region Fields and Constructor

        private CustomMapGridReader _gridReader;
        private bool _disposed;

        protected internal MultiResultReader(CustomMapGridReader innerGridReader, string settingKey)
        {
            _gridReader = innerGridReader ?? throw new ArgumentNullException(nameof(innerGridReader));

            SettingKey = settingKey;
        }

        #endregion Fields and Constructor

        #region Properties

        public string SettingKey { get; }

        public DbCommandDefinition CommandDefinition => _gridReader.CommandDefinition;

        public bool IsEmptyOrClosed => _gridReader.IsEmptyOrClosed;

        #endregion Properties

        #region Read

        public IEnumerable<dynamic> Read()
        {
            try
            {
                return IsEmptyOrClosed ? Enumerable.Empty<dynamic>() : _gridReader.Read();
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IEnumerable<object> Read(Type type)
        {
            try
            {
                return IsEmptyOrClosed ? Enumerable.Empty<object>() : _gridReader.Read(type);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IEnumerable<T> Read<T>()
        {
            try
            {
                return IsEmptyOrClosed ? Enumerable.Empty<T>() : _gridReader.Read<T>();
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IEnumerable<TReturn> Read<TReturn>(
            Type[] types,
            Func<object[], TReturn> func,
            string splitOn)
        {
            try
            {
                return IsEmptyOrClosed ? Enumerable.Empty<TReturn>() : _gridReader.Read(types, func, splitOn);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IEnumerable<TReturn> Read<TFirst, TSecond, TReturn>(
            Func<TFirst, TSecond, TReturn> func,
            string splitOn)
        {
            try
            {
                return IsEmptyOrClosed ? Enumerable.Empty<TReturn>() : _gridReader.Read(func, splitOn);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TReturn>(
            Func<TFirst, TSecond, TThird, TReturn> func,
            string splitOn)
        {
            try
            {
                return IsEmptyOrClosed ? Enumerable.Empty<TReturn>() : _gridReader.Read(func, splitOn);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TFourth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TReturn> func,
            string splitOn)
        {
            try
            {
                return IsEmptyOrClosed ? Enumerable.Empty<TReturn>() : _gridReader.Read(func, splitOn);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> func,
            string splitOn)
        {
            try
            {
                return IsEmptyOrClosed ? Enumerable.Empty<TReturn>() : _gridReader.Read(func, splitOn);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> func,
            string splitOn)
        {
            try
            {
                return IsEmptyOrClosed ? Enumerable.Empty<TReturn>() : _gridReader.Read(func, splitOn);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> func,
            string splitOn)
        {
            try
            {
                return IsEmptyOrClosed ? Enumerable.Empty<TReturn>() : _gridReader.Read(func, splitOn);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<IEnumerable<dynamic>> ReadAsync()
        {
            try
            {
                return IsEmptyOrClosed ? Enumerable.Empty<dynamic>() : await _gridReader.ReadAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<IEnumerable<object>> ReadAsync(Type type)
        {
            try
            {
                return IsEmptyOrClosed ? Enumerable.Empty<object>() : await _gridReader.ReadAsync(type).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<IEnumerable<T>> ReadAsync<T>()
        {
            try
            {
                return IsEmptyOrClosed ? Enumerable.Empty<T>() : await _gridReader.ReadAsync<T>().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        #endregion Read

        #region ReadFirst

        public dynamic ReadFirst()
        {
            try
            {
                return _gridReader.ReadFirst();
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public object ReadFirst(Type type)
        {
            try
            {
                return _gridReader.ReadFirst(type);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public T ReadFirst<T>()
        {
            try
            {
                return _gridReader.ReadFirst<T>();
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<dynamic> ReadFirstAsync()
        {
            try
            {
                return await _gridReader.ReadFirstAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<object> ReadFirstAsync(Type type)
        {
            try
            {
                return await _gridReader.ReadFirstAsync(type).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<T> ReadFirstAsync<T>()
        {
            try
            {
                return await _gridReader.ReadFirstAsync<T>().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        #endregion ReadFirst

        #region ReadFirstOrDefault

        public dynamic ReadFirstOrDefault()
        {
            try
            {
                return _gridReader.ReadFirstOrDefault();
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public object ReadFirstOrDefault(Type type)
        {
            try
            {
                return _gridReader.ReadFirstOrDefault(type);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public T ReadFirstOrDefault<T>()
        {
            try
            {
                return _gridReader.ReadFirstOrDefault<T>();
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<dynamic> ReadFirstOrDefaultAsync()
        {
            try
            {
                return await _gridReader.ReadFirstOrDefaultAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<object> ReadFirstOrDefaultAsync(Type type)
        {
            try
            {
                return await _gridReader.ReadFirstOrDefaultAsync(type).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<T> ReadFirstOrDefaultAsync<T>()
        {
            try
            {
                return await _gridReader.ReadFirstOrDefaultAsync<T>().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        #endregion ReadFirstOrDefault

        #region ReadSingle

        public dynamic ReadSingle()
        {
            try
            {
                return _gridReader.ReadSingle();
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public object ReadSingle(Type type)
        {
            try
            {
                return _gridReader.ReadSingle(type);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public T ReadSingle<T>()
        {
            try
            {
                return _gridReader.ReadSingle<T>();
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<dynamic> ReadSingleAsync()
        {
            try
            {
                return await _gridReader.ReadSingleAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<object> ReadSingleAsync(Type type)
        {
            try
            {
                return await _gridReader.ReadSingleAsync(type).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<T> ReadSingleAsync<T>()
        {
            try
            {
                return await _gridReader.ReadSingleAsync<T>().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        #endregion ReadSingle

        #region ReadSingleOrDefault

        public dynamic ReadSingleOrDefault()
        {
            try
            {
                return _gridReader.ReadSingleOrDefault();
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public object ReadSingleOrDefault(Type type)
        {
            try
            {
                return _gridReader.ReadSingleOrDefault(type);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public T ReadSingleOrDefault<T>()
        {
            try
            {
                return _gridReader.ReadSingleOrDefault<T>();
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<dynamic> ReadSingleOrDefaultAsync()
        {
            try
            {
                return await _gridReader.ReadSingleOrDefaultAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<object> ReadSingleOrDefaultAsync(Type type)
        {
            try
            {
                return await _gridReader.ReadSingleOrDefaultAsync(type).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<T> ReadSingleOrDefaultAsync<T>()
        {
            try
            {
                return await _gridReader.ReadSingleOrDefaultAsync<T>().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        #endregion ReadSingleOrDefault

        #region Wrap Exception

        private ObjectDbException ToObjectDbException(Exception innerException)
            => new ObjectDbException(innerException, SettingKey, CommandDefinition);

        #endregion Wrap Exception

        #region Dispose

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _gridReader.Dispose();
                }

                _gridReader = null;
                _disposed = true;
            }
        }

        #endregion Dispose
    }
}