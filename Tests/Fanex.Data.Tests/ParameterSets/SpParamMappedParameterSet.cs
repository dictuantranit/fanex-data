namespace Fanex.Data.Tests.ParameterSets
{
    using System;

    internal class SpParamMappedParameterSet
    {
        public string TextualProperty { get; set; }

        [SpParam(SqlParamName = "Number")]
        public int NumericProperty { get; set; }

        public DateTime DateTimeProperty { get; set; }

        [SpParam(Ignored = true)]
        public bool IgnoredProperty { get; set; }

        [SpParam(AllowNull = true)]
        public string NullableProperty { get; set; }
    }
}