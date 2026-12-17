namespace Experiment01_SOLID.Models
{
    public class FullTimeEmployee : Employee
    {
        public decimal MonthlySalary { get; }

        public FullTimeEmployee(
            int id, string name, decimal monthlySalary)
            : base(id, name)
        {
            MonthlySalary = monthlySalary;
        }

        public override decimal CalculateSalary()
        {
            return MonthlySalary;
        }
    }
}