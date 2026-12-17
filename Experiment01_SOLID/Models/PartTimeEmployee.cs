namespace Experiment01_SOLID.Models
{
    public class PartTimeEmployee : Employee
    {
        public decimal HourlyRate { get; }
        public int HoursWorked { get; }

        public PartTimeEmployee(
            int id, string name,
            decimal hourlyRate, int hoursWorked)
            : base(id, name)
        {
            HourlyRate = hourlyRate;
            HoursWorked = hoursWorked;
        }

        public override decimal CalculateSalary()
        {
            return HourlyRate * HoursWorked;
        }
    }
}