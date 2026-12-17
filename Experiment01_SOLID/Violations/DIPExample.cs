using Experiment01_SOLID.Interfaces;
using Experiment01_SOLID.Repositories;

namespace Experiment01_SOLID.Violations.DIP
{
    // VIOLATION: Concrete dependency
    public class BadPayrollService
    {
        private readonly EmployeeRepository _repository
            = new EmployeeRepository();

        public void Process()
        {
            foreach (var employee in _repository.GetAll())
            {
                Console.WriteLine(employee.CalculateSalary());
            }
        }
    }

    // FIX: Dependency injection
    public class GoodPayrollService
    {
        private readonly IEmployeeRepository _repository;

        public GoodPayrollService(
            IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public void Process()
        {
            foreach (var employee in _repository.GetAll())
            {
                Console.WriteLine(employee.CalculateSalary());
            }
        }
    }
}