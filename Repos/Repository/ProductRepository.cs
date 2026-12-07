using System.Data;
using AuthAPI.Data;
using Microsoft.Data.SqlClient;
using MIS_API.Repos.CommonRepository;
using PackmanOrderApi.DTOs.ProductDTO;
using PackmanOrderApi.Repos.IRepository;

namespace PackmanOrderApi.Repos.Repository;

public class ProductRepository : IProductRepository
{
    private readonly IDBService dbService;

    public ProductRepository(IDBService _dbService)
    {
        dbService = _dbService;
    }

    public async Task<IEnumerable<dynamic>> SelectAsync(
        int? id = null,
        int? categoryId = null,
        string? search = null,
        bool activeOnly = false)
    {
        List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@Id", (object?)id ?? DBNull.Value),
            new SqlParameter("@CategoryId", (object?)categoryId ?? DBNull.Value),
            new SqlParameter("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : search.Trim()),
            new SqlParameter("@ActiveOnly", activeOnly)
        };

        return dbService.GetDynamicDataReaderDTFunction("[dbo].[sp_Product_Select]", parameters).ToList();
    }

    public async Task<(ProductResponseDTO? Product, int ErrorCode, string? ErrorMessage)> CreateAsync(
        string name,
        string? description,
        decimal price,
        int categoryId,
        string? imageUrl,
        bool isActive)
    {
        ProductResponseDTO? model = null;
        int errorCode = -1;
        string? errorMessage = "Failed to create product.";

        try
        {
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Name", name),
                new SqlParameter("@Description", (object?)description ?? DBNull.Value),
                new SqlParameter("@Price", decimal.Round(price, 2)),
                new SqlParameter("@CategoryId", categoryId),
                new SqlParameter("@ImageUrl", (object?)imageUrl ?? DBNull.Value),
                new SqlParameter("@IsActive", isActive)
            };

            await foreach (IDataRecord dr in dbService.GetDataReaderAsync("[dbo].[sp_Product_Create]", parameters))
            {
                errorCode = dr.GetInt32("ErrorCode") ?? 0;
                errorMessage = dr.GetString("ErrorMessage");
                if (errorCode == 0)
                {
                    model = GetModel(dr);
                }
            }

            return (model, errorCode, errorMessage);
        }
        catch (SqlException ex)
        {
            return (null, -1, ex.Message);
        }
    }

    public async Task<(ProductResponseDTO? Product, int ErrorCode, string? ErrorMessage)> UpdateAsync(
        int id,
        string name,
        string? description,
        decimal price,
        int categoryId,
        string? imageUrl,
        bool isActive)
    {
        ProductResponseDTO? model = null;
        int errorCode = -1;
        string? errorMessage = "Failed to update product.";

        try
        {
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Id", id),
                new SqlParameter("@Name", name),
                new SqlParameter("@Description", (object?)description ?? DBNull.Value),
                new SqlParameter("@Price", decimal.Round(price, 2)),
                new SqlParameter("@CategoryId", categoryId),
                new SqlParameter("@ImageUrl", (object?)imageUrl ?? DBNull.Value),
                new SqlParameter("@IsActive", isActive)
            };

            await foreach (IDataRecord dr in dbService.GetDataReaderAsync("[dbo].[sp_Product_Update]", parameters))
            {
                errorCode = dr.GetInt32("ErrorCode") ?? 0;
                errorMessage = dr.GetString("ErrorMessage");
                if (errorCode == 0)
                {
                    model = GetModel(dr);
                }
            }

            return (model, errorCode, errorMessage);
        }
        catch (SqlException ex)
        {
            return (null, -1, ex.Message);
        }
    }

    public async Task<(int ErrorCode, string? ErrorMessage, string? DeletedImageUrl)> DeleteAsync(int id)
    {
        int errorCode = -1;
        string? errorMessage = "Failed to delete product.";
        string? deletedImageUrl = null;

        try
        {
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Id", id)
            };

            await foreach (IDataRecord dr in dbService.GetDataReaderAsync("[dbo].[sp_Product_Delete]", parameters))
            {
                errorCode = dr.GetInt32("ErrorCode") ?? 0;
                errorMessage = dr.GetString("ErrorMessage");
                deletedImageUrl = dr.GetString("DeletedImageUrl");
            }

            return (errorCode, errorMessage, deletedImageUrl);
        }
        catch (SqlException ex)
        {
            return (-1, ex.Message, null);
        }
    }

    private ProductResponseDTO GetModel(IDataRecord dr)
    {
        return new ProductResponseDTO
        {
            Id = dr.GetInt32("Id") ?? 0,
            Name = dr.GetString("Name") ?? string.Empty,
            Description = dr.GetString("Description"),
            Price = dr.GetDecimal("Price") ?? 0m,
            CategoryId = dr.GetInt32("CategoryId") ?? 0,
            CategoryName = dr.GetString("CategoryName") ?? string.Empty,
            ImageUrl = dr.GetString("ImageUrl"),
            IsActive = dr.GetBoolean("IsActive"),
            CreatedAt = dr.GetDateTime("CreatedAt") ?? DateTime.UtcNow,
            UpdatedAt = dr.GetDateTime("UpdatedAt") ?? DateTime.UtcNow
        };
    }
}
