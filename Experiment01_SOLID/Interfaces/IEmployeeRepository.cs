using Experiment01_SOLID.Models;

namespace Experiment01_SOLID.Interfaces
{
    public interface IEmployeeRepository
    {
        void Add(Employee employee);
        IEnumerable<Employee> GetAll();
    }
}