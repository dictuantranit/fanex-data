namespace Fanex.Data.Demo.ParameterSets.Command
{
    public class DeleteEmployeeTerritoryCommand : InsertEmployeeTerritoryCommand
    {
        public override string GetSettingKey()
            => "DeleteEmployeeTerritory";
    }
}