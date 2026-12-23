using CustomerAPI.Models;
using CustomerAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CustomerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomersController(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Customer>> GetAll()
        {
            return Ok(_customerRepository.GetAll());
        }

        [HttpGet("{id:int}")]
        public ActionResult<Customer> GetById(int id)
        {
            var customer = _customerRepository.GetById(id);
            if (customer is null)
            {
                return NotFound();
            }

            return Ok(customer);
        }

        [HttpPost]
        public ActionResult<Customer> Create(Customer customer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdCustomer = _customerRepository.Add(customer);

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdCustomer.Id },
                createdCustomer);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Customer customer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!_customerRepository.Update(id, customer))
            {
                return NotFound();
            }

            return Ok();
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            if (!_customerRepository.Delete(id))
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}