using Experiment01_SOLID.Interfaces;
using Experiment01_SOLID.Models;

namespace Experiment01_SOLID.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly List<Employee> _employees = new();

        public void Add(Employee employee)
        {
            _employees.Add(employee);
        }

        public IEnumerable<Employee> GetAll()
        {
            return _employees.AsReadOnly();
        }
    }
}