using System.Collections.Generic;
using System.Linq;
using CustomerAPI.Models;

namespace CustomerAPI.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly List<Customer> _customers = new();
        private int _nextId = 1;

        public IEnumerable<Customer> GetAll()
        {
            return _customers;
        }

        public Customer? GetById(int id)
        {
            return _customers.FirstOrDefault(customer => customer.Id == id);
        }

        public Customer Add(Customer customer)
        {
            customer.Id = _nextId++;
            _customers.Add(customer);
            return customer;
        }

        public bool Update(int id, Customer customer)
        {
            var existingCustomer = GetById(id);
            if (existingCustomer is null)
            {
                return false;
            }

            existingCustomer.Name = customer.Name;
            existingCustomer.Email = customer.Email;
            existingCustomer.Phone = customer.Phone;
            existingCustomer.Address = customer.Address;

            return true;
        }

        public bool Delete(int id)
        {
            var customer = GetById(id);
            if (customer is null)
            {
                return false;
            }

            return _customers.Remove(customer);
        }
    }
}