namespace Fanex.Data.Tests.ParameterSets
{
    internal class ImmutableParameterSet
    {
        public ImmutableParameterSet(string unchangeableText, int unchangeableNumber)
        {
            UnchangeableTextualProperty = unchangeableText;
            UnchangeableNumericProperty = unchangeableNumber;
        }

        public string UnchangeableTextualProperty { get; }

        public int UnchangeableNumericProperty { get; }
    }
}