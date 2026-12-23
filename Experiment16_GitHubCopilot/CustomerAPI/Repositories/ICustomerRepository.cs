using System.Collections.Generic;
using CustomerAPI.Models;

namespace CustomerAPI.Repositories
{
    public interface ICustomerRepository
    {
        IEnumerable<Customer> GetAll();
        Customer? GetById(int id);
        Customer Add(Customer customer);
        bool Update(int id, Customer customer);
        bool Delete(int id);
    }
}