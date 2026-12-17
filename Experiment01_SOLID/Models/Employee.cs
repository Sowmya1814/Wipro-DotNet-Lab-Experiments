using Experiment01_SOLID.Interfaces;

namespace Experiment01_SOLID.Models
{
    public abstract class Employee : IPayable
    {
        public int Id { get; }
        public string Name { get; }

        protected Employee(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public abstract decimal CalculateSalary();
    }
}