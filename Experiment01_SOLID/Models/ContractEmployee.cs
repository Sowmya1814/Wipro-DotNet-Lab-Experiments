namespace Experiment01_SOLID.Models
{
    public class ContractEmployee : Employee
    {
        public decimal ContractAmount { get; }

        public ContractEmployee(
            int id, string name, decimal contractAmount)
            : base(id, name)
        {
            ContractAmount = contractAmount;
        }

        public override decimal CalculateSalary()
        {
            return ContractAmount;
        }
    }
}