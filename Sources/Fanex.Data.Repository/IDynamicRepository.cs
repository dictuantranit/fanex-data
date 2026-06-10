namespace Fanex.Data.Repository
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;

    public interface IDynamicRepository
    {
        IEnumerable<T> Fetch<T>(ICriteria criteria);

        Task<IEnumerable<T>> FetchAsync<T>(ICriteria criteria);

        Task<IEnumerable<T>> FetchAsync<T>(ICriteria criteria, CancellationToken cancellationToken);

        (IEnumerable<TFirst> FirstResultSet, IEnumerable<TSecond> SecondResultSet) FetchMultiple<TFirst, TSecond>(ICriteria criteria);

        (IEnumerable<TFirst> FirstResultSet, IEnumerable<TSecond> SecondResultSet, IEnumerable<TThird> ThirdResultSet) FetchMultiple<TFirst, TSecond, TThird>(
            ICriteria criteria);

        IEnumerable<object>[] FetchMultiple(ICriteria criteria, Type[] mappingTypes);

        Task<(IEnumerable<TFirst> FirstResultSet, IEnumerable<TSecond> SecondResultSet)> FetchMultipleAsync<TFirst, TSecond>(ICriteria criteria);

        Task<(IEnumerable<TFirst> FirstResultSet, IEnumerable<TSecond> SecondResultSet)> FetchMultipleAsync<TFirst, TSecond>(
            ICriteria criteria,
            CancellationToken cancellationToken);

        Task<(IEnumerable<TFirst> FirstResultSet, IEnumerable<TSecond> SecondResultSet, IEnumerable<TThird> ThirdResultSet)> FetchMultipleAsync<TFirst, TSecond, TThird>(
            ICriteria criteria);

        Task<(IEnumerable<TFirst> FirstResultSet, IEnumerable<TSecond> SecondResultSet, IEnumerable<TThird> ThirdResultSet)> FetchMultipleAsync<TFirst, TSecond, TThird>(
            ICriteria criteria,
            CancellationToken cancellationToken);

        Task<IEnumerable<object>[]> FetchMultipleAsync(ICriteria criteria, Type[] mappingTypes);

        Task<IEnumerable<object>[]> FetchMultipleAsync(
            ICriteria criteria,
            Type[] mappingTypes,
            CancellationToken cancellationToken);

        T Get<T>(ICriteria criteria);

        Task<T> GetAsync<T>(ICriteria criteria);

        Task<T> GetAsync<T>(ICriteria criteria, CancellationToken cancellationToken);

        int Execute(INonQueryCommand command);

        Task<int> ExecuteAsync(INonQueryCommand command);

        Task<int> ExecuteAsync(INonQueryCommand command, CancellationToken cancellationToken);
    }
}