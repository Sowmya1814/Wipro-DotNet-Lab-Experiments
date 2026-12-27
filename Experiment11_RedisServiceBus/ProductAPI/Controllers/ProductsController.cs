using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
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
    private readonly IDistributedCache _cache;

    private const string AllProductsKey = "products:all";

    public ProductsController(
        IProductRepository repository,
        IDistributedCache cache)
    {
        _repository = repository;
        _cache = cache;
    }

    // GET: api/products
    [HttpGet]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool useCache = true)
    {
        // Direct database access for performance comparison
        if (!useCache)
        {
            Response.Headers["X-Cache"] = "BYPASS";

            var databaseProducts =
                await _repository.GetAllAsync();

            return Ok(databaseProducts);
        }

        // Check Redis cache
        var cachedData =
            await _cache.GetStringAsync(AllProductsKey);

        if (cachedData != null)
        {
            Response.Headers["X-Cache"] = "HIT";

            var cachedProducts =
                JsonSerializer.Deserialize<List<Product>>(
                    cachedData);

            return Ok(cachedProducts);
        }

        // Cache miss: retrieve from SQL Server
        var products = await _repository.GetAllAsync();

        // Store data in Redis for five minutes
        await _cache.SetStringAsync(
            AllProductsKey,
            JsonSerializer.Serialize(products),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow =
                    TimeSpan.FromMinutes(5)
            });

        Response.Headers["X-Cache"] = "MISS";

        return Ok(products);
    }

    // GET: api/products/1
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Manager,User")]
    public async Task<IActionResult> GetById(int id)
    {
        var cacheKey = $"products:{id}";

        var cachedData =
            await _cache.GetStringAsync(cacheKey);

        if (cachedData != null)
        {
            Response.Headers["X-Cache"] = "HIT";

            return Ok(
                JsonSerializer.Deserialize<Product>(
                    cachedData));
        }

        var product = await _repository.GetByIdAsync(id);

        if (product == null)
        {
            return NotFound(new
            {
                message = "Product not found"
            });
        }

        await _cache.SetStringAsync(
            cacheKey,
            JsonSerializer.Serialize(product),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow =
                    TimeSpan.FromMinutes(5)
            });

        Response.Headers["X-Cache"] = "MISS";

        return Ok(product);
    }

    // POST: api/products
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

        // Invalidate product list cache
        await _cache.RemoveAsync(AllProductsKey);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdProduct.Id },
            createdProduct);
    }

    // PUT: api/products/1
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

        // Invalidate outdated cache entries
        await _cache.RemoveAsync(AllProductsKey);
        await _cache.RemoveAsync($"products:{id}");

        return NoContent();
    }

    // DELETE: api/products/1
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

        // Remove deleted product from cache
        await _cache.RemoveAsync(AllProductsKey);
        await _cache.RemoveAsync($"products:{id}");

        return NoContent();
    }
}