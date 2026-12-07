using System.ComponentModel.DataAnnotations;

namespace PackmanOrderApi.DTOs.ProductDTO;

public class ProductRequestDTO
{
    [Required]
    [MaxLength(160)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Range(0.01, 999999.99)]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    public bool IsActive { get; set; } = true;

    public bool RemoveImage { get; set; } = false;

    public string? ImageBase64 { get; set; }

    public string? ImageFileName { get; set; }
}

public class ProductPatchRequestDTO
{
    [MaxLength(160)]
    public string? Name { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Range(0.01, 999999.99)]
    public decimal? Price { get; set; }

    [Range(1, int.MaxValue)]
    public int? CategoryId { get; set; }

    public bool? IsActive { get; set; }

    public bool RemoveImage { get; set; } = false;

    public string? ImageBase64 { get; set; }

    public string? ImageFileName { get; set; }
}

public class ProductResponseDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
