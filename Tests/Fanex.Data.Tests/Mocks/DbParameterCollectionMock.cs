namespace Fanex.Data.Tests.Mocks
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data.Common;

    public abstract class DbParameterCollectionMock : DbParameterCollection
    {
        private readonly List<DbParameter> _parameters = new List<DbParameter>();

        public override int Count => _parameters.Count;

        public override int Add(object value)
        {
            if (value is not DbParameter dbParameter)
            {
                return default;
            }

            _parameters.Add(dbParameter);

            return _parameters.IndexOf(dbParameter);
        }

        public override void Clear()
            => _parameters.Clear();

        public override void CopyTo(Array array, int index)
            => _parameters.CopyTo((DbParameter[])array, index);

        public override IEnumerator GetEnumerator()
            => _parameters.GetEnumerator();
    }
}