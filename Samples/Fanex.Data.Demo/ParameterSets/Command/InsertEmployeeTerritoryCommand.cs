namespace Fanex.Data.Demo.ParameterSets.Command
{
    using Fanex.Data.Repository;

    public class InsertEmployeeTerritoryCommand : NonQueryCommand
    {
        public int EmployeeId { get; set; }

        public string TerritoryId { get; set; }

        public override string GetSettingKey()
            => "InsertEmployeeTerritory";

        public override bool IsValid()
            => EmployeeId > 0 && !string.IsNullOrEmpty(TerritoryId);
    }
}