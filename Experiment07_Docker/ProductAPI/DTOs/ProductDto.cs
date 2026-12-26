using System.ComponentModel.DataAnnotations;

namespace ProductAPI.DTOs;

public class ProductDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "10000000")]
    public decimal Price { get; set; }

    [Range(0, 100000)]
    public int Stock { get; set; }
}