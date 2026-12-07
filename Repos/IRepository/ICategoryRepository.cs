using PackmanOrderApi.DTOs.CategoryDTO;

namespace PackmanOrderApi.Repos.IRepository;

public interface ICategoryRepository
{
    Task<IEnumerable<dynamic>> SelectAsync(int? id = null, bool activeOnly = false);
    Task<(CategoryResponseDTO? Category, int ErrorCode, string? ErrorMessage)> CreateAsync(string name, string? description, string? imageUrl, bool isActive);
    Task<(CategoryResponseDTO? Category, int ErrorCode, string? ErrorMessage)> UpdateAsync(int id, string name, string? description, string? imageUrl, bool isActive);
    Task<(int ErrorCode, string? ErrorMessage, string? DeletedImageUrl)> DeleteAsync(int id);
}
