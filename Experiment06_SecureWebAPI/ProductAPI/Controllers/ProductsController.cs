using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ProductAPI.DTOs;
using ProductAPI.Models;
using ProductAPI.Repositories;

namespace ProductAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repository;

    public ProductsController(IProductRepository repository)
    {
        _repository = repository;
    }

    // GET: api/products
    // Accessible by Admin, Manager and User
    [HttpGet]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<IActionResult> GetAll()
    {
        var products = await _repository.GetAllAsync();

        return Ok(products);
    }

    // GET: api/products/1
    // Accessible by Admin, Manager and User
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
        {
            return NotFound(new
            {
                message = "Product not found"
            });
        }

        return Ok(product);
    }

    // POST: api/products
    // Accessible by Admin and Manager
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create(ProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name.Trim(),
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock
        };

        var createdProduct =
            await _repository.AddAsync(product);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdProduct.Id },
            createdProduct);
    }

    // PUT: api/products/1
    // Accessible by Admin and Manager
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(
        int id, ProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name.Trim(),
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock
        };

        var updated =
            await _repository.UpdateAsync(id, product);

        if (!updated)
        {
            return NotFound(new
            {
                message = "Product not found"
            });
        }

        return NoContent();
    }

    // DELETE: api/products/1
    // Accessible only by Admin
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted =
            await _repository.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new
            {
                message = "Product not found"
            });
        }

        return NoContent();
    }
}