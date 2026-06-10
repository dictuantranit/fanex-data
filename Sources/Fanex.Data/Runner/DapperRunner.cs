namespace Fanex.Data
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Dapper;

    public abstract partial class StoredProcedureRunner
    {
        public CustomMapGridReader QueryMultiple(DbCommandDefinition commandDefinition)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = ResolveConnection(commandDefinition);
            var reader = connection.QueryMultiple(
                commandDefinition.StoredProcedureName,
                commandDefinition,
                commandDefinition.Transaction,
                commandDefinition.CommandTimeout,
                DbCommandDefinition.OnlySupportedCommandType);

            return new CustomMapGridReader(reader, commandDefinition);
        }

        public async Task<CustomMapGridReader> QueryMultipleAsync(DbCommandDefinition commandDefinition)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = await ResolveConnectionAsync(commandDefinition).ConfigureAwait(false);
            var dapperCommandDefinition = commandDefinition.ToDapperCommandDefinition();
            var reader = await connection.QueryMultipleAsync(dapperCommandDefinition).ConfigureAwait(false);

            return new CustomMapGridReader(reader, commandDefinition);
        }

        public IEnumerable<TReturn> Query<TReturn>(DbCommandDefinition commandDefinition)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = ResolveConnection(commandDefinition);

            SqlMapperExtensions.SetTypeMaps(commandDefinition.ColumnMaps, typeof(TReturn));

            return connection.Query<TReturn>(
                commandDefinition.StoredProcedureName,
                commandDefinition,
                commandDefinition.Transaction,
                commandDefinition.Buffered,
                commandDefinition.CommandTimeout,
                DbCommandDefinition.OnlySupportedCommandType);
        }

        public IEnumerable<TReturn> Query<TFirst, TSecond, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TReturn> mapFunc,
            string splitOn)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = ResolveConnection(commandDefinition);

            SqlMapperExtensions.SetTypeMaps(
                commandDefinition.ColumnMaps,
                typeof(TFirst),
                typeof(TSecond));

            return connection.Query(
                commandDefinition.StoredProcedureName,
                mapFunc,
                commandDefinition,
                commandDefinition.Transaction,
                commandDefinition.Buffered,
                splitOn,
                commandDefinition.CommandTimeout,
                DbCommandDefinition.OnlySupportedCommandType);
        }

        public IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TReturn> mapFunc,
            string splitOn)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = ResolveConnection(commandDefinition);

            SqlMapperExtensions.SetTypeMaps(
                commandDefinition.ColumnMaps,
                typeof(TFirst),
                typeof(TSecond),
                typeof(TThird));

            return connection.Query(
                commandDefinition.StoredProcedureName,
                mapFunc,
                commandDefinition,
                commandDefinition.Transaction,
                commandDefinition.Buffered,
                splitOn,
                commandDefinition.CommandTimeout,
                DbCommandDefinition.OnlySupportedCommandType);
        }

        public IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TFourth, TReturn> mapFunc,
            string splitOn)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = ResolveConnection(commandDefinition);

            SqlMapperExtensions.SetTypeMaps(
                commandDefinition.ColumnMaps,
                typeof(TFirst),
                typeof(TSecond),
                typeof(TThird),
                typeof(TFourth));

            return connection.Query(
                commandDefinition.StoredProcedureName,
                mapFunc,
                commandDefinition,
                commandDefinition.Transaction,
                commandDefinition.Buffered,
                splitOn,
                commandDefinition.CommandTimeout,
                DbCommandDefinition.OnlySupportedCommandType);
        }

        public IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> mapFunc,
            string splitOn)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = ResolveConnection(commandDefinition);

            SqlMapperExtensions.SetTypeMaps(
                commandDefinition.ColumnMaps,
                typeof(TFirst),
                typeof(TSecond),
                typeof(TThird),
                typeof(TFourth),
                typeof(TFifth));

            return connection.Query(
                commandDefinition.StoredProcedureName,
                mapFunc,
                commandDefinition,
                commandDefinition.Transaction,
                commandDefinition.Buffered,
                splitOn,
                commandDefinition.CommandTimeout,
                DbCommandDefinition.OnlySupportedCommandType);
        }

        public IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> mapFunc,
            string splitOn)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = ResolveConnection(commandDefinition);

            SqlMapperExtensions.SetTypeMaps(
                commandDefinition.ColumnMaps,
                typeof(TFirst),
                typeof(TSecond),
                typeof(TThird),
                typeof(TFourth),
                typeof(TFifth),
                typeof(TSixth));

            return connection.Query(
                commandDefinition.StoredProcedureName,
                mapFunc,
                commandDefinition,
                commandDefinition.Transaction,
                commandDefinition.Buffered,
                splitOn,
                commandDefinition.CommandTimeout,
                DbCommandDefinition.OnlySupportedCommandType);
        }

        public IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> mapFunc,
            string splitOn)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = ResolveConnection(commandDefinition);

            SqlMapperExtensions.SetTypeMaps(
                commandDefinition.ColumnMaps,
                typeof(TFirst),
                typeof(TSecond),
                typeof(TThird),
                typeof(TFourth),
                typeof(TFifth),
                typeof(TSixth),
                typeof(TSeventh));

            return connection.Query(
                commandDefinition.StoredProcedureName,
                mapFunc,
                commandDefinition,
                commandDefinition.Transaction,
                commandDefinition.Buffered,
                splitOn,
                commandDefinition.CommandTimeout,
                DbCommandDefinition.OnlySupportedCommandType);
        }

        public IEnumerable<TReturn> Query<TReturn>(
            DbCommandDefinition commandDefinition,
            Type[] types,
            Func<object[], TReturn> mapFunc,
            string splitOn)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = ResolveConnection(commandDefinition);

            SqlMapperExtensions.SetTypeMaps(commandDefinition.ColumnMaps, types);

            return connection.Query(
                commandDefinition.StoredProcedureName,
                types,
                mapFunc,
                commandDefinition,
                commandDefinition.Transaction,
                commandDefinition.Buffered,
                splitOn,
                commandDefinition.CommandTimeout,
                DbCommandDefinition.OnlySupportedCommandType);
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TReturn>(DbCommandDefinition commandDefinition)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = await ResolveConnectionAsync(commandDefinition).ConfigureAwait(false);
            var dapperCommandDefinition = commandDefinition.ToDapperCommandDefinition();

            SqlMapperExtensions.SetTypeMaps(commandDefinition.ColumnMaps, typeof(TReturn));

            return await connection.QueryAsync<TReturn>(dapperCommandDefinition).ConfigureAwait(false);
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TReturn> mapFunc,
            string splitOn)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = await ResolveConnectionAsync(commandDefinition).ConfigureAwait(false);
            var dapperCommandDefinition = commandDefinition.ToDapperCommandDefinition();

            SqlMapperExtensions.SetTypeMaps(
                commandDefinition.ColumnMaps,
                typeof(TFirst),
                typeof(TSecond));

            return await connection.QueryAsync(dapperCommandDefinition, mapFunc, splitOn).ConfigureAwait(false);
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TReturn> mapFunc,
            string splitOn)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = await ResolveConnectionAsync(commandDefinition).ConfigureAwait(false);
            var dapperCommandDefinition = commandDefinition.ToDapperCommandDefinition();

            SqlMapperExtensions.SetTypeMaps(
                commandDefinition.ColumnMaps,
                typeof(TFirst),
                typeof(TSecond),
                typeof(TThird));

            return await connection.QueryAsync(dapperCommandDefinition, mapFunc, splitOn).ConfigureAwait(false);
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TFourth, TReturn> mapFunc,
            string splitOn)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = await ResolveConnectionAsync(commandDefinition).ConfigureAwait(false);
            var dapperCommandDefinition = commandDefinition.ToDapperCommandDefinition();

            SqlMapperExtensions.SetTypeMaps(
                commandDefinition.ColumnMaps,
                typeof(TFirst),
                typeof(TSecond),
                typeof(TThird),
                typeof(TFourth));

            return await connection.QueryAsync(dapperCommandDefinition, mapFunc, splitOn).ConfigureAwait(false);
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> mapFunc,
            string splitOn)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = await ResolveConnectionAsync(commandDefinition).ConfigureAwait(false);
            var dapperCommandDefinition = commandDefinition.ToDapperCommandDefinition();

            SqlMapperExtensions.SetTypeMaps(
                commandDefinition.ColumnMaps,
                typeof(TFirst),
                typeof(TSecond),
                typeof(TThird),
                typeof(TFourth),
                typeof(TFifth));

            return await connection.QueryAsync(dapperCommandDefinition, mapFunc, splitOn).ConfigureAwait(false);
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> mapFunc,
            string splitOn)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = await ResolveConnectionAsync(commandDefinition).ConfigureAwait(false);
            var dapperCommandDefinition = commandDefinition.ToDapperCommandDefinition();

            SqlMapperExtensions.SetTypeMaps(
                commandDefinition.ColumnMaps,
                typeof(TFirst),
                typeof(TSecond),
                typeof(TThird),
                typeof(TFourth),
                typeof(TFifth),
                typeof(TSixth));

            return await connection.QueryAsync(dapperCommandDefinition, mapFunc, splitOn).ConfigureAwait(false);
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> mapFunc,
            string splitOn)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = await ResolveConnectionAsync(commandDefinition).ConfigureAwait(false);
            var dapperCommandDefinition = commandDefinition.ToDapperCommandDefinition();

            SqlMapperExtensions.SetTypeMaps(
                commandDefinition.ColumnMaps,
                typeof(TFirst),
                typeof(TSecond),
                typeof(TThird),
                typeof(TFourth),
                typeof(TFifth),
                typeof(TSixth),
                typeof(TSeventh));

            return await connection.QueryAsync(dapperCommandDefinition, mapFunc, splitOn).ConfigureAwait(false);
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TReturn>(
            DbCommandDefinition commandDefinition,
            Type[] types,
            Func<object[], TReturn> mapFunc,
            string splitOn)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var connection = await ResolveConnectionAsync(commandDefinition).ConfigureAwait(false);

            SqlMapperExtensions.SetTypeMaps(commandDefinition.ColumnMaps, types);

            return await connection
                .QueryAsync(
                    commandDefinition.StoredProcedureName,
                    types,
                    mapFunc,
                    commandDefinition,
                    commandDefinition.Transaction,
                    commandDefinition.Buffered,
                    splitOn,
                    commandDefinition.CommandTimeout,
                    DbCommandDefinition.OnlySupportedCommandType)
                .ConfigureAwait(false);
        }
    }
}