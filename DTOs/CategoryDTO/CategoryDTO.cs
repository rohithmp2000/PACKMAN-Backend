using System.ComponentModel.DataAnnotations;

namespace PackmanOrderApi.DTOs.CategoryDTO;

public class CategoryRequestDTO
{
    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public bool RemoveImage { get; set; } = false;

    public string? ImageBase64 { get; set; }

    public string? ImageFileName { get; set; }
}

public class CategoryPatchRequestDTO
{
    [MaxLength(120)]
    public string? Name { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool? IsActive { get; set; }

    public bool RemoveImage { get; set; } = false;

    public string? ImageBase64 { get; set; }

    public string? ImageFileName { get; set; }
}

public class CategoryResponseDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public int ProductCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
