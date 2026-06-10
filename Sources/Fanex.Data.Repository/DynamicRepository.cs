namespace Fanex.Data.Repository
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    public class DynamicRepository : IDynamicRepository
    {
        public IEnumerable<T> Fetch<T>(ICriteria criteria)
        {
            if (criteria == null)
            {
                throw new ArgumentNullException(nameof(criteria));
            }

            if (!criteria.IsValid())
            {
                return Enumerable.Empty<T>();
            }

            using var objectDb = ObjectDbFactory.CreateInstance(criteria.GetSettingKey());

            return objectDb.Query<T>(criteria);
        }

        public Task<IEnumerable<T>> FetchAsync<T>(ICriteria criteria)
            => FetchAsync<T>(criteria, default);

        public async Task<IEnumerable<T>> FetchAsync<T>(ICriteria criteria, CancellationToken cancellationToken)
        {
            if (criteria == null)
            {
                throw new ArgumentNullException(nameof(criteria));
            }

            if (!criteria.IsValid())
            {
                return Enumerable.Empty<T>();
            }

            using var objectDb = ObjectDbFactory.CreateInstance(criteria.GetSettingKey());

            return await objectDb
                .QueryAsync<T>(criteria, cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }

        public (IEnumerable<TFirst> FirstResultSet, IEnumerable<TSecond> SecondResultSet) FetchMultiple<TFirst, TSecond>(ICriteria criteria)
        {
            var mappingTypes = new[] { typeof(TFirst), typeof(TSecond) };
            var fetchedData = FetchMultiple(criteria, mappingTypes);
            var firstResultSet = fetchedData[0].Cast<TFirst>();
            var secondResultSet = fetchedData[1].Cast<TSecond>();

            return (firstResultSet, secondResultSet);
        }

        public (IEnumerable<TFirst> FirstResultSet, IEnumerable<TSecond> SecondResultSet, IEnumerable<TThird> ThirdResultSet) FetchMultiple<TFirst, TSecond, TThird>(
            ICriteria criteria)
        {
            var mappingTypes = new[] { typeof(TFirst), typeof(TSecond), typeof(TThird) };
            var fetchedData = FetchMultiple(criteria, mappingTypes);
            var firstResultSet = fetchedData[0].Cast<TFirst>();
            var secondResultSet = fetchedData[1].Cast<TSecond>();
            var thirdResultSet = fetchedData[2].Cast<TThird>();

            return (firstResultSet, secondResultSet, thirdResultSet);
        }

        public IEnumerable<object>[] FetchMultiple(ICriteria criteria, Type[] mappingTypes)
        {
            if (criteria == null)
            {
                throw new ArgumentNullException(nameof(criteria));
            }

            var result = InitializeFetchMultipleResultSet(mappingTypes);

            if (!criteria.IsValid())
            {
                return result;
            }

            using var objectDb = ObjectDbFactory.CreateInstance(criteria.GetSettingKey());
            using var multiResultReader = objectDb.QueryMultiple(criteria);

            var index = 0;

            while (!multiResultReader.IsEmptyOrClosed && index < mappingTypes.Length)
            {
                result[index] = multiResultReader.Read(mappingTypes[index]);
                index++;
            }

            return result;
        }

        public Task<(IEnumerable<TFirst> FirstResultSet, IEnumerable<TSecond> SecondResultSet)> FetchMultipleAsync<TFirst, TSecond>(ICriteria criteria)
            => FetchMultipleAsync<TFirst, TSecond>(criteria, default);

        public async Task<(IEnumerable<TFirst> FirstResultSet, IEnumerable<TSecond> SecondResultSet)> FetchMultipleAsync<TFirst, TSecond>(
            ICriteria criteria,
            CancellationToken cancellationToken)
        {
            var mappingTypes = new[] { typeof(TFirst), typeof(TSecond) };
            var fetchedData = await FetchMultipleAsync(criteria, mappingTypes, cancellationToken).ConfigureAwait(false);
            var firstResultSet = fetchedData[0].Cast<TFirst>();
            var secondResultSet = fetchedData[1].Cast<TSecond>();

            return (firstResultSet, secondResultSet);
        }

        public Task<(IEnumerable<TFirst> FirstResultSet, IEnumerable<TSecond> SecondResultSet, IEnumerable<TThird> ThirdResultSet)> FetchMultipleAsync<TFirst, TSecond, TThird>(ICriteria criteria)
            => FetchMultipleAsync<TFirst, TSecond, TThird>(criteria, default);

        public async Task<(IEnumerable<TFirst> FirstResultSet, IEnumerable<TSecond> SecondResultSet, IEnumerable<TThird> ThirdResultSet)> FetchMultipleAsync<TFirst, TSecond, TThird>(
            ICriteria criteria,
            CancellationToken cancellationToken)
        {
            var mappingTypes = new[] { typeof(TFirst), typeof(TSecond), typeof(TThird) };
            var fetchedData = await FetchMultipleAsync(criteria, mappingTypes, cancellationToken).ConfigureAwait(false);
            var firstResultSet = fetchedData[0].Cast<TFirst>();
            var secondResultSet = fetchedData[1].Cast<TSecond>();
            var thirdResultSet = fetchedData[2].Cast<TThird>();

            return (firstResultSet, secondResultSet, thirdResultSet);
        }

        public Task<IEnumerable<object>[]> FetchMultipleAsync(ICriteria criteria, Type[] mappingTypes)
            => FetchMultipleAsync(criteria, mappingTypes, default);

        public async Task<IEnumerable<object>[]> FetchMultipleAsync(
            ICriteria criteria,
            Type[] mappingTypes,
            CancellationToken cancellationToken)
        {
            if (criteria == null)
            {
                throw new ArgumentNullException(nameof(criteria));
            }

            var result = InitializeFetchMultipleResultSet(mappingTypes);

            if (!criteria.IsValid())
            {
                return result;
            }

            using var objectDb = ObjectDbFactory.CreateInstance(criteria.GetSettingKey());
            using var multiResultReader = await objectDb.QueryMultipleAsync(criteria, cancellationToken: cancellationToken).ConfigureAwait(false);

            var index = 0;

            while (!multiResultReader.IsEmptyOrClosed && index < mappingTypes.Length)
            {
                result[index] = await multiResultReader.ReadAsync(mappingTypes[index]).ConfigureAwait(false);
                index++;
            }

            return result;
        }

        public T Get<T>(ICriteria criteria)
        {
            if (criteria == null)
            {
                throw new ArgumentNullException(nameof(criteria));
            }

            if (!criteria.IsValid())
            {
                return default;
            }

            using var objectDb = ObjectDbFactory.CreateInstance(criteria.GetSettingKey());

            return objectDb.QueryEntity<T>(criteria);
        }

        public Task<T> GetAsync<T>(ICriteria criteria)
            => GetAsync<T>(criteria, default);

        public async Task<T> GetAsync<T>(ICriteria criteria, CancellationToken cancellationToken)
        {
            if (criteria == null)
            {
                throw new ArgumentNullException(nameof(criteria));
            }

            if (!criteria.IsValid())
            {
                return default;
            }

            using var objectDb = ObjectDbFactory.CreateInstance(criteria.GetSettingKey());

            return await objectDb
                .QueryEntityAsync<T>(criteria, cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }

        public int Execute(INonQueryCommand command)
        {
            if (command == null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            if (!command.IsValid())
            {
                return default;
            }

            using var objectDb = ObjectDbFactory.CreateInstance(command.GetSettingKey());

            return objectDb.ExecuteNonQuery(command);
        }

        public Task<int> ExecuteAsync(INonQueryCommand command)
            => ExecuteAsync(command, default);

        public async Task<int> ExecuteAsync(INonQueryCommand command, CancellationToken cancellationToken)
        {
            if (command == null)
            {
                throw new ArgumentNullException(nameof(command));
            }

            if (!command.IsValid())
            {
                return default;
            }

            using var objectDb = ObjectDbFactory.CreateInstance(command.GetSettingKey());

            return await objectDb
                .ExecuteNonQueryAsync(command, cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }

        private static IEnumerable<object>[] InitializeFetchMultipleResultSet(Type[] mappingTypes)
        {
            if (mappingTypes == null || mappingTypes.Length == 0)
            {
                throw new ArgumentException($"{nameof(mappingTypes)} is null or empty.", nameof(mappingTypes));
            }

            if (mappingTypes.Any(type => type == null))
            {
                throw new ArgumentException($"{nameof(mappingTypes)} must not contain any null value.", nameof(mappingTypes));
            }

            var result = new IEnumerable<object>[mappingTypes.Length];

            for (var index = 0; index < mappingTypes.Length; index++)
            {
                result[index] = Enumerable.Empty<object>();
            }

            return result;
        }
    }
}