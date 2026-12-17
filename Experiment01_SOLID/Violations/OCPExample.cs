using Experiment01_SOLID.Models;

namespace Experiment01_SOLID.Violations.OCP
{
    // VIOLATION: Modify existing code for new types
    public class BadSalaryCalculator
    {
        public decimal Calculate(string type)
        {
            if (type == "FullTime")
                return 50000;

            if (type == "PartTime")
                return 40000;

            throw new ArgumentException("Invalid type");
        }
    }

    // FIX: Use polymorphism
    public class GoodSalaryCalculator
    {
        public decimal Calculate(Employee employee)
        {
            return employee.CalculateSalary();
        }
    }
}