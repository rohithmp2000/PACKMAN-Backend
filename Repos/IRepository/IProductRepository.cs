using PackmanOrderApi.DTOs.ProductDTO;

namespace PackmanOrderApi.Repos.IRepository;

public interface IProductRepository
{
    Task<IEnumerable<dynamic>> SelectAsync(int? id = null, int? categoryId = null, string? search = null, bool activeOnly = false);
    Task<(ProductResponseDTO? Product, int ErrorCode, string? ErrorMessage)> CreateAsync(string name, string? description, decimal price, int categoryId, string? imageUrl, bool isActive);
    Task<(ProductResponseDTO? Product, int ErrorCode, string? ErrorMessage)> UpdateAsync(int id, string name, string? description, decimal price, int categoryId, string? imageUrl, bool isActive);
    Task<(int ErrorCode, string? ErrorMessage, string? DeletedImageUrl)> DeleteAsync(int id);
}
