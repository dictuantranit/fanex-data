namespace Fanex.Data
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IMultiResultReader : IDisposable
    {
        DbCommandDefinition CommandDefinition { get; }

        bool IsEmptyOrClosed { get; }

        IEnumerable<dynamic> Read();

        IEnumerable<object> Read(Type type);

        IEnumerable<T> Read<T>();

        IEnumerable<TReturn> Read<TReturn>(
            Type[] types,
            Func<object[], TReturn> func,
            string splitOn);

        IEnumerable<TReturn> Read<TFirst, TSecond, TReturn>(
            Func<TFirst, TSecond, TReturn> func,
            string splitOn);

        IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TReturn>(
            Func<TFirst, TSecond, TThird, TReturn> func,
            string splitOn);

        IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TFourth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TReturn> func,
            string splitOn);

        IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> func,
            string splitOn);

        IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> func,
            string splitOn);

        IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> func,
            string splitOn);

        Task<IEnumerable<dynamic>> ReadAsync();

        Task<IEnumerable<object>> ReadAsync(Type type);

        Task<IEnumerable<T>> ReadAsync<T>();

        dynamic ReadFirst();

        object ReadFirst(Type type);

        T ReadFirst<T>();

        Task<dynamic> ReadFirstAsync();

        Task<object> ReadFirstAsync(Type type);

        Task<T> ReadFirstAsync<T>();

        dynamic ReadFirstOrDefault();

        object ReadFirstOrDefault(Type type);

        T ReadFirstOrDefault<T>();

        Task<dynamic> ReadFirstOrDefaultAsync();

        Task<object> ReadFirstOrDefaultAsync(Type type);

        Task<T> ReadFirstOrDefaultAsync<T>();

        dynamic ReadSingle();

        object ReadSingle(Type type);

        T ReadSingle<T>();

        Task<dynamic> ReadSingleAsync();

        Task<object> ReadSingleAsync(Type type);

        Task<T> ReadSingleAsync<T>();

        dynamic ReadSingleOrDefault();

        object ReadSingleOrDefault(Type type);

        T ReadSingleOrDefault<T>();

        Task<dynamic> ReadSingleOrDefaultAsync();

        Task<object> ReadSingleOrDefaultAsync(Type type);

        Task<T> ReadSingleOrDefaultAsync<T>();
    }
}