namespace Fanex.Data.Tests.Mocks
{
    using System.Data;
    using System.Data.Common;
    using NSubstitute;

    public abstract class DbCommandMock : DbCommand
    {
        private DbParameterCollection _parameterCollection;

        public override string CommandText { get; set; }

        public override int CommandTimeout { get; set; }

        public override CommandType CommandType { get; set; }

        public override bool DesignTimeVisible { get; set; }

        public override UpdateRowSource UpdatedRowSource { get; set; }

        protected override DbConnection DbConnection { get; set; }

        protected override DbParameterCollection DbParameterCollection
        {
            get
            {
                return _parameterCollection ??= Substitute.ForPartsOf<DbParameterCollection>();
            }
        }

        protected override DbTransaction DbTransaction { get; set; }
    }
}