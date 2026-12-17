using Experiment01_SOLID.Interfaces;

namespace Experiment01_SOLID.Services
{
    public class PayrollService
    {
        private readonly IEmployeeRepository _repository;
        private readonly ILogger _logger;

        public PayrollService(
            IEmployeeRepository repository,
            ILogger logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public void ProcessPayroll()
        {
            decimal totalPayroll = 0;

            _logger.Log("Payroll processing started");

            Console.WriteLine("\nEMPLOYEE PAYROLL REPORT");
            Console.WriteLine("--------------------------------");

            foreach (var employee in _repository.GetAll())
            {
                decimal salary = employee.CalculateSalary();

                totalPayroll += salary;

                Console.WriteLine($"ID     : {employee.Id}");
                Console.WriteLine($"Name   : {employee.Name}");
                Console.WriteLine($"Type   : {employee.GetType().Name}");
                Console.WriteLine($"Salary : Rs. {salary:F2}");
                Console.WriteLine("--------------------------------");
            }

            Console.WriteLine(
                $"Total Payroll: Rs. {totalPayroll:F2}");

            _logger.Log("Payroll processing completed");
        }
    }
}