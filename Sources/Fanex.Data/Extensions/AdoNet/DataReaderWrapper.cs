namespace Fanex.Data
{
    using System;
    using System.Collections;
    using System.Data;
    using System.Data.Common;
    using System.IO;
    using System.Threading;
    using System.Threading.Tasks;

    internal sealed class DataReaderWrapper : DbDataReader
    {
        private bool _disposed;

        public DataReaderWrapper(DbDataReader innerReader, IDbCommand command)
        {
            InnerReader = innerReader;
            Command = command;
        }

        public DbDataReader InnerReader { get; }

        public IDbCommand Command { get; }

        public override bool IsClosed => InnerReader.IsClosed;

        public override bool HasRows => InnerReader.HasRows;

        public override int FieldCount => InnerReader.FieldCount;

        public override int RecordsAffected => InnerReader.RecordsAffected;

        public override int Depth => InnerReader.Depth;

        public override int VisibleFieldCount => InnerReader.VisibleFieldCount;

        public override object this[int ordinal] => InnerReader[ordinal];

        public override object this[string name] => InnerReader[name];

        public override void Close()
            => InnerReader.Close();

        public override bool GetBoolean(int ordinal)
            => InnerReader.GetBoolean(ordinal);

        public override byte GetByte(int ordinal)
            => InnerReader.GetByte(ordinal);

        public override long GetBytes(int ordinal, long dataOffset, byte[] buffer, int bufferOffset, int length)
            => InnerReader.GetBytes(ordinal, dataOffset, buffer, bufferOffset, length);

        public override char GetChar(int ordinal)
            => InnerReader.GetChar(ordinal);

        public override long GetChars(int ordinal, long dataOffset, char[] buffer, int bufferOffset, int length)
            => InnerReader.GetChars(ordinal, dataOffset, buffer, bufferOffset, length);

        public override string GetDataTypeName(int ordinal)
            => InnerReader.GetDataTypeName(ordinal);

        public override DateTime GetDateTime(int ordinal)
            => InnerReader.GetDateTime(ordinal);

        public override decimal GetDecimal(int ordinal)
            => InnerReader.GetDecimal(ordinal);

        public override double GetDouble(int ordinal)
            => InnerReader.GetDouble(ordinal);

        public override Type GetFieldType(int ordinal)
            => InnerReader.GetFieldType(ordinal);

        public override T GetFieldValue<T>(int ordinal)
            => InnerReader.GetFieldValue<T>(ordinal);

        public override Task<T> GetFieldValueAsync<T>(int ordinal, CancellationToken cancellationToken)
            => InnerReader.GetFieldValueAsync<T>(ordinal, cancellationToken);

        public override float GetFloat(int ordinal)
            => InnerReader.GetFloat(ordinal);

        public override Guid GetGuid(int ordinal)
            => InnerReader.GetGuid(ordinal);

        public override short GetInt16(int ordinal)
            => InnerReader.GetInt16(ordinal);

        public override int GetInt32(int ordinal)
            => InnerReader.GetInt32(ordinal);

        public override long GetInt64(int ordinal)
            => InnerReader.GetInt64(ordinal);

        public override string GetName(int ordinal)
            => InnerReader.GetName(ordinal);

        public override int GetOrdinal(string name)
            => InnerReader.GetOrdinal(name);

        public override Type GetProviderSpecificFieldType(int ordinal)
            => InnerReader.GetProviderSpecificFieldType(ordinal);

        public override object GetProviderSpecificValue(int ordinal)
            => InnerReader.GetProviderSpecificValue(ordinal);

        public override int GetProviderSpecificValues(object[] values)
            => InnerReader.GetProviderSpecificValues(values);

        public override DataTable GetSchemaTable()
            => InnerReader.GetSchemaTable();

        public override Stream GetStream(int ordinal)
            => InnerReader.GetStream(ordinal);

        public override string GetString(int ordinal)
            => InnerReader.GetString(ordinal);

        public override TextReader GetTextReader(int ordinal)
            => InnerReader.GetTextReader(ordinal);

        public override object GetValue(int ordinal)
            => InnerReader.GetValue(ordinal);

        public override int GetValues(object[] values)
            => InnerReader.GetValues(values);

        public override bool IsDBNull(int ordinal)
            => InnerReader.IsDBNull(ordinal);

        public override Task<bool> IsDBNullAsync(int ordinal, CancellationToken cancellationToken)
            => InnerReader.IsDBNullAsync(ordinal, cancellationToken);

        public override bool NextResult()
            => InnerReader.NextResult();

        public override Task<bool> NextResultAsync(CancellationToken cancellationToken)
            => InnerReader.NextResultAsync(cancellationToken);

        public override bool Read()
            => InnerReader.Read();

        public override Task<bool> ReadAsync(CancellationToken cancellationToken)
            => InnerReader.ReadAsync(cancellationToken);

        public override IEnumerator GetEnumerator()
            => InnerReader.GetEnumerator();

        protected override DbDataReader GetDbDataReader(int ordinal)
            => InnerReader.GetData(ordinal);

        protected override void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    InnerReader.Dispose();
                    Command.Dispose();
                }

                _disposed = true;
            }

            base.Dispose(disposing);
        }
    }
}