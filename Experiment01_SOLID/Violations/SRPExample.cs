namespace Experiment01_SOLID.Violations.SRP
{
    // VIOLATION: Multiple responsibilities
    public class BadEmployee
    {
        public decimal CalculateSalary()
        {
            return 50000;
        }

        public void SaveEmployee()
        {
            Console.WriteLine("Employee saved");
        }

        public void PrintReport()
        {
            Console.WriteLine("Salary report printed");
        }
    }

    // FIX: Separate responsibilities
    public class SalaryCalculator
    {
        public decimal CalculateSalary()
        {
            return 50000;
        }
    }

    public class EmployeeDataService
    {
        public void SaveEmployee()
        {
            Console.WriteLine("Employee saved");
        }
    }

    public class ReportPrinter
    {
        public void PrintReport()
        {
            Console.WriteLine("Salary report printed");
        }
    }
}