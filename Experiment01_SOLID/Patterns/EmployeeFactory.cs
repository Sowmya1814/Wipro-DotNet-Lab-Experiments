using Experiment01_SOLID.Models;

namespace Experiment01_SOLID.Patterns
{
    public static class EmployeeFactory
    {
        public static Employee CreateEmployee(
            string type, int id, string name,
            decimal amount, int hours = 0)
        {
            return type.ToLowerInvariant() switch
            {
                "fulltime" => new FullTimeEmployee(
                    id, name, amount),

                "parttime" => new PartTimeEmployee(
                    id, name, amount, hours),

                "contract" => new ContractEmployee(
                    id, name, amount),

                _ => throw new ArgumentException(
                    "Invalid employee type")
            };
        }
    }
}