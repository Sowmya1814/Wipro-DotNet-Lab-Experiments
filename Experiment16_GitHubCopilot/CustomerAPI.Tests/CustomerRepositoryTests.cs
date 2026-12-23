using System.Linq;
using CustomerAPI.Models;
using CustomerAPI.Repositories;

namespace CustomerAPI.Tests
{
    public class CustomerRepositoryTests
    {
        [Fact]
        public void Add_AssignsIdAndReturnsCustomer()
        {
            // Arrange
            var repository = new CustomerRepository();
            var customer = CreateCustomer();

            // Act
            var addedCustomer = repository.Add(customer);

            // Assert
            Assert.Same(customer, addedCustomer);
            Assert.Equal(1, addedCustomer.Id);
        }

        [Fact]
        public void GetAll_ReturnsAllCustomers()
        {
            // Arrange
            var repository = new CustomerRepository();
            var firstCustomer = repository.Add(CreateCustomer());
            var secondCustomer = repository.Add(CreateCustomer());

            // Act
            var customers = repository.GetAll().ToList();

            // Assert
            Assert.Equal(2, customers.Count);
            Assert.Contains(firstCustomer, customers);
            Assert.Contains(secondCustomer, customers);
        }

        [Fact]
        public void GetById_WithValidId_ReturnsCustomer()
        {
            // Arrange
            var repository = new CustomerRepository();
            var addedCustomer = repository.Add(CreateCustomer());

            // Act
            var customer = repository.GetById(addedCustomer.Id);

            // Assert
            Assert.Same(addedCustomer, customer);
        }

        [Fact]
        public void GetById_WithInvalidId_ReturnsNull()
        {
            // Arrange
            var repository = new CustomerRepository();

            // Act
            var customer = repository.GetById(999);

            // Assert
            Assert.Null(customer);
        }

        [Fact]
        public void Update_WithExistingId_UpdatesCustomerAndPreservesId()
        {
            // Arrange
            var repository = new CustomerRepository();
            var existingCustomer = repository.Add(CreateCustomer());
            var customerId = existingCustomer.Id;
            var updatedCustomer = new Customer
            {
                Name = "Updated Customer",
                Email = "updated@example.com",
                Phone = "555-0101",
                Address = "456 Updated Street"
            };

            // Act
            var result = repository.Update(customerId, updatedCustomer);

            // Assert
            Assert.True(result);
            Assert.Equal(customerId, existingCustomer.Id);
            Assert.Equal(updatedCustomer.Name, existingCustomer.Name);
            Assert.Equal(updatedCustomer.Email, existingCustomer.Email);
            Assert.Equal(updatedCustomer.Phone, existingCustomer.Phone);
            Assert.Equal(updatedCustomer.Address, existingCustomer.Address);
        }

        [Fact]
        public void Update_WithNonexistentId_ReturnsFalse()
        {
            // Arrange
            var repository = new CustomerRepository();
            var customer = CreateCustomer();

            // Act
            var result = repository.Update(999, customer);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void Delete_WithExistingId_RemovesCustomer()
        {
            // Arrange
            var repository = new CustomerRepository();
            var customer = repository.Add(CreateCustomer());

            // Act
            var result = repository.Delete(customer.Id);

            // Assert
            Assert.True(result);
            Assert.Null(repository.GetById(customer.Id));
        }

        [Fact]
        public void Delete_WithNonexistentId_ReturnsFalse()
        {
            // Arrange
            var repository = new CustomerRepository();

            // Act
            var result = repository.Delete(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void Add_AssignsUniqueIdsToCustomers()
        {
            // Arrange
            var repository = new CustomerRepository();
            var firstCustomer = CreateCustomer();
            var secondCustomer = CreateCustomer();

            // Act
            var addedFirstCustomer = repository.Add(firstCustomer);
            var addedSecondCustomer = repository.Add(secondCustomer);

            // Assert
            Assert.NotEqual(addedFirstCustomer.Id, addedSecondCustomer.Id);
        }

        private static Customer CreateCustomer()
        {
            return new Customer
            {
                Name = "Test Customer",
                Email = "test@example.com",
                Phone = "555-0100",
                Address = "123 Test Street"
            };
        }
    }
}