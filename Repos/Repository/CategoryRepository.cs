using System.Data;
using AuthAPI.Data;
using Microsoft.Data.SqlClient;
using MIS_API.Repos.CommonRepository;
using PackmanOrderApi.DTOs.CategoryDTO;
using PackmanOrderApi.Repos.IRepository;

namespace PackmanOrderApi.Repos.Repository;

public class CategoryRepository : ICategoryRepository
{
    private readonly IDBService dbService;

    public CategoryRepository(IDBService _dbService)
    {
        dbService = _dbService;
    }

    public async Task<IEnumerable<dynamic>> SelectAsync(int? id = null, bool activeOnly = false)
    {
        List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@Id", (object?)id ?? DBNull.Value),
            new SqlParameter("@ActiveOnly", activeOnly)
        };

        return dbService.GetDynamicDataReaderDTFunction("[dbo].[sp_Category_Select]", parameters).ToList();
    }

    public async Task<(CategoryResponseDTO? Category, int ErrorCode, string? ErrorMessage)> CreateAsync(
        string name,
        string? description,
        string? imageUrl,
        bool isActive)
    {
        CategoryResponseDTO? model = null;
        int errorCode = -1;
        string? errorMessage = "Failed to create category.";

        try
        {
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Name", name),
                new SqlParameter("@Description", (object?)description ?? DBNull.Value),
                new SqlParameter("@ImageUrl", (object?)imageUrl ?? DBNull.Value),
                new SqlParameter("@IsActive", isActive)
            };

            await foreach (IDataRecord dr in dbService.GetDataReaderAsync("[dbo].[sp_Category_Create]", parameters))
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

    public async Task<(CategoryResponseDTO? Category, int ErrorCode, string? ErrorMessage)> UpdateAsync(
        int id,
        string name,
        string? description,
        string? imageUrl,
        bool isActive)
    {
        CategoryResponseDTO? model = null;
        int errorCode = -1;
        string? errorMessage = "Failed to update category.";

        try
        {
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Id", id),
                new SqlParameter("@Name", name),
                new SqlParameter("@Description", (object?)description ?? DBNull.Value),
                new SqlParameter("@ImageUrl", (object?)imageUrl ?? DBNull.Value),
                new SqlParameter("@IsActive", isActive)
            };

            await foreach (IDataRecord dr in dbService.GetDataReaderAsync("[dbo].[sp_Category_Update]", parameters))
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
        string? errorMessage = "Failed to delete category.";
        string? deletedImageUrl = null;

        try
        {
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@Id", id)
            };

            await foreach (IDataRecord dr in dbService.GetDataReaderAsync("[dbo].[sp_Category_Delete]", parameters))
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

    private CategoryResponseDTO GetModel(IDataRecord dr)
    {
        return new CategoryResponseDTO
        {
            Id = dr.GetInt32("Id") ?? 0,
            Name = dr.GetString("Name") ?? string.Empty,
            Description = dr.GetString("Description"),
            ImageUrl = dr.GetString("ImageUrl"),
            IsActive = dr.GetBoolean("IsActive"),
            ProductCount = dr.GetInt32("ProductCount") ?? 0,
            CreatedAt = dr.GetDateTime("CreatedAt") ?? DateTime.UtcNow,
            UpdatedAt = dr.GetDateTime("UpdatedAt") ?? DateTime.UtcNow
        };
    }
}
