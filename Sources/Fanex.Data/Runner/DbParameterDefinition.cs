namespace Fanex.Data
{
    using System;
    using System.Data;
    using System.Data.Common;

    public class DbParameterDefinition
    {
        public DbParameterDefinition(DbParameter parameter)
        {
            if (parameter == null)
            {
                throw new ArgumentNullException(nameof(parameter));
            }

            Name = parameter.ParameterName;
            DbType = parameter.DbType;
            Size = parameter.Size;
            Direction = parameter.Direction;
            IsNullable = parameter.IsNullable;
            SourceColumn = parameter.SourceColumn;
            SourceVersion = parameter.SourceVersion;
        }

        public string Name { get; }

        public DbType DbType { get; }

        public int Size { get; }

        public ParameterDirection Direction { get; }

        public bool IsNullable { get; }

        public string SourceColumn { get; }

        public DataRowVersion SourceVersion { get; }

        public bool IsOutput => Direction is ParameterDirection.Output or ParameterDirection.InputOutput;

        public virtual void ConfigureToParameter(DbParameter parameter, object value)
        {
            if (parameter == null)
            {
                throw new ArgumentNullException(nameof(parameter));
            }

            parameter.ParameterName = Name;
            parameter.DbType = DbType;
            parameter.Size = Size;
            parameter.Direction = Direction;
            parameter.IsNullable = IsNullable;
            parameter.SourceColumn = SourceColumn;
            parameter.SourceVersion = SourceVersion;
            parameter.SetValue(value);
        }
    }
}