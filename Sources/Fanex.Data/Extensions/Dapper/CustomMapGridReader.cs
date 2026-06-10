namespace Fanex.Data
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;
    using static Dapper.SqlMapper;

    public class CustomMapGridReader : IDisposable
    {
        #region Fields

        private static readonly FieldInfo InnerDataReaderField = GetInnerDataReaderField(typeof(GridReader));

        private readonly IDataReader _innerDataReader;

        private GridReader _innerGridReader;
        private bool _disposed;

        #endregion Fields

        #region Constructors

        [Obsolete("For unit testing purpose only.")]
        internal CustomMapGridReader(DbCommandDefinition commandDefinition)
        {
            CommandDefinition = commandDefinition;
            ColumnMaps = commandDefinition.ColumnMaps;
        }

        protected internal CustomMapGridReader(GridReader innerGridReader, DbCommandDefinition commandDefinition)
        {
            _innerGridReader = innerGridReader ?? throw new ArgumentNullException(nameof(innerGridReader));
            _innerDataReader = InnerDataReaderField != null ? (IDataReader)InnerDataReaderField.GetValue(innerGridReader) : null;

            CommandDefinition = commandDefinition;
            ColumnMaps = commandDefinition.ColumnMaps;
        }

        #endregion Constructors

        #region Properties

        public virtual bool IsEmptyOrClosed => _innerDataReader == null || _innerDataReader.IsClosed || _innerDataReader.FieldCount == 0;

        protected internal DbCommandDefinition CommandDefinition { get; }

        protected IDictionary<string, string> ColumnMaps { get; }

        #endregion Properties

        #region Read

        public virtual IEnumerable<dynamic> Read()
            => _innerGridReader.Read(CommandDefinition.Buffered);

        public virtual IEnumerable<object> Read(Type type)
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, type);

            return _innerGridReader.Read(type, CommandDefinition.Buffered);
        }

        public virtual IEnumerable<T> Read<T>()
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, typeof(T));

            return _innerGridReader.Read<T>(CommandDefinition.Buffered);
        }

        public virtual IEnumerable<TReturn> Read<TReturn>(
            Type[] types,
            Func<object[], TReturn> func,
            string splitOn)
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, types);

            return _innerGridReader.Read(
                types,
                func,
                splitOn,
                CommandDefinition.Buffered);
        }

        public virtual IEnumerable<TReturn> Read<TFirst, TSecond, TReturn>(
            Func<TFirst, TSecond, TReturn> func,
            string splitOn)
        {
            SqlMapperExtensions.SetTypeMaps(
                ColumnMaps,
                typeof(TFirst),
                typeof(TSecond));

            return _innerGridReader.Read(func, splitOn, CommandDefinition.Buffered);
        }

        public virtual IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TReturn>(
            Func<TFirst, TSecond, TThird, TReturn> func,
            string splitOn)
        {
            SqlMapperExtensions.SetTypeMaps(
                ColumnMaps,
                typeof(TFirst),
                typeof(TSecond),
                typeof(TThird));

            return _innerGridReader.Read(func, splitOn, CommandDefinition.Buffered);
        }

        public virtual IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TFourth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TReturn> func,
            string splitOn)
        {
            SqlMapperExtensions.SetTypeMaps(
                ColumnMaps,
                typeof(TFirst),
                typeof(TSecond),
                typeof(TThird),
                typeof(TFourth));

            return _innerGridReader.Read(func, splitOn, CommandDefinition.Buffered);
        }

        public virtual IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> func,
            string splitOn)
        {
            SqlMapperExtensions.SetTypeMaps(
                ColumnMaps,
                typeof(TFirst),
                typeof(TSecond),
                typeof(TThird),
                typeof(TFourth),
                typeof(TFifth));

            return _innerGridReader.Read(func, splitOn, CommandDefinition.Buffered);
        }

        public virtual IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> func,
            string splitOn)
        {
            SqlMapperExtensions.SetTypeMaps(
                ColumnMaps,
                typeof(TFirst),
                typeof(TSecond),
                typeof(TThird),
                typeof(TFourth),
                typeof(TFifth),
                typeof(TSixth));

            return _innerGridReader.Read(func, splitOn, CommandDefinition.Buffered);
        }

        public virtual IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> func,
            string splitOn)
        {
            SqlMapperExtensions.SetTypeMaps(
                ColumnMaps,
                typeof(TFirst),
                typeof(TSecond),
                typeof(TThird),
                typeof(TFourth),
                typeof(TFifth),
                typeof(TSixth),
                typeof(TSeventh));

            return _innerGridReader.Read(func, splitOn, CommandDefinition.Buffered);
        }

        public virtual Task<IEnumerable<dynamic>> ReadAsync()
            => _innerGridReader.ReadAsync(CommandDefinition.Buffered);

        public virtual Task<IEnumerable<object>> ReadAsync(Type type)
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, type);

            return _innerGridReader.ReadAsync(type, CommandDefinition.Buffered);
        }

        public virtual Task<IEnumerable<T>> ReadAsync<T>()
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, typeof(T));

            return _innerGridReader.ReadAsync<T>(CommandDefinition.Buffered);
        }

        #endregion Read

        #region ReadFirst

        public virtual dynamic ReadFirst()
            => _innerGridReader.ReadFirst();

        public virtual object ReadFirst(Type type)
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, type);

            return _innerGridReader.ReadFirst(type);
        }

        public virtual T ReadFirst<T>()
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, typeof(T));

            return _innerGridReader.ReadFirst<T>();
        }

        public virtual Task<dynamic> ReadFirstAsync()
            => _innerGridReader.ReadFirstAsync();

        public virtual Task<object> ReadFirstAsync(Type type)
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, type);

            return _innerGridReader.ReadFirstAsync(type);
        }

        public virtual Task<T> ReadFirstAsync<T>()
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, typeof(T));

            return _innerGridReader.ReadFirstAsync<T>();
        }

        #endregion ReadFirst

        #region ReadFirstOrDefault

        public virtual dynamic ReadFirstOrDefault()
            => _innerGridReader.ReadFirstOrDefault();

        public virtual object ReadFirstOrDefault(Type type)
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, type);

            return _innerGridReader.ReadFirstOrDefault(type);
        }

        public virtual T ReadFirstOrDefault<T>()
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, typeof(T));

            return _innerGridReader.ReadFirstOrDefault<T>();
        }

        public virtual Task<dynamic> ReadFirstOrDefaultAsync()
            => _innerGridReader.ReadFirstOrDefaultAsync();

        public virtual Task<object> ReadFirstOrDefaultAsync(Type type)
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, type);

            return _innerGridReader.ReadFirstOrDefaultAsync(type);
        }

        public virtual Task<T> ReadFirstOrDefaultAsync<T>()
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, typeof(T));

            return _innerGridReader.ReadFirstOrDefaultAsync<T>();
        }

        #endregion ReadFirstOrDefault

        #region ReadSingle

        public virtual dynamic ReadSingle()
            => _innerGridReader.ReadSingle();

        public virtual object ReadSingle(Type type)
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, type);

            return _innerGridReader.ReadSingle(type);
        }

        public virtual T ReadSingle<T>()
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, typeof(T));

            return _innerGridReader.ReadSingle<T>();
        }

        public virtual Task<dynamic> ReadSingleAsync()
            => _innerGridReader.ReadSingleAsync();

        public virtual Task<object> ReadSingleAsync(Type type)
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, type);

            return _innerGridReader.ReadSingleAsync(type);
        }

        public virtual Task<T> ReadSingleAsync<T>()
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, typeof(T));

            return _innerGridReader.ReadSingleAsync<T>();
        }

        #endregion ReadSingle

        #region ReadSingleOrDefault

        public virtual dynamic ReadSingleOrDefault()
            => _innerGridReader.ReadSingleOrDefault();

        public virtual object ReadSingleOrDefault(Type type)
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, type);

            return _innerGridReader.ReadSingleOrDefault(type);
        }

        public virtual T ReadSingleOrDefault<T>()
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, typeof(T));

            return _innerGridReader.ReadSingleOrDefault<T>();
        }

        public virtual Task<dynamic> ReadSingleOrDefaultAsync()
            => _innerGridReader.ReadSingleOrDefaultAsync();

        public virtual Task<object> ReadSingleOrDefaultAsync(Type type)
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, type);

            return _innerGridReader.ReadSingleOrDefaultAsync(type);
        }

        public virtual Task<T> ReadSingleOrDefaultAsync<T>()
        {
            SqlMapperExtensions.SetTypeMaps(ColumnMaps, typeof(T));

            return _innerGridReader.ReadSingleOrDefaultAsync<T>();
        }

        #endregion ReadSingleOrDefault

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
                    _innerGridReader.Dispose();
                }

                _innerGridReader = null;
                _disposed = true;
            }
        }

        #endregion Dispose

        #region InnerDataReader

        private static FieldInfo GetInnerDataReaderField(Type type)
        {
            var nonPublicFields = type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic);

            if (nonPublicFields.Length > 0)
            {
                var expectedType = typeof(DbDataReader);

                return nonPublicFields.FirstOrDefault(field => field.FieldType == expectedType);
            }

            return default;
        }

        #endregion InnerDataReader
    }
}