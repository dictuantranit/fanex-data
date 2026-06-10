namespace Fanex.Data
{
    using System.Collections.Generic;
    using System.Collections.ObjectModel;

    public class DbParameterDefinitionList : ReadOnlyDictionary<string, DbParameterDefinition>
    {
        public DbParameterDefinitionList(IDictionary<string, DbParameterDefinition> dictionary)
            : base(dictionary)
        {
        }
    }
}