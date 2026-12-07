using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS_API.DTOs.APIResponseDTO;
using MIS_API.Repos.CommonRepository;
using PackmanOrderApi.DTOs.CategoryDTO;
using PackmanOrderApi.Repos.IRepository;
using PackmanOrderApi.Services;

namespace PackmanOrderApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CategoriesController : Controller
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ImageStorageService _imageStorage;

    public CategoriesController(ICategoryRepository categoryRepository, ImageStorageService imageStorage)
    {
        _categoryRepository = categoryRepository;
        _imageStorage = imageStorage;
    }

    [HttpGet]
    public async Task<ActionResult> GetAll([FromQuery] bool activeOnly = false)
    {
        try
        {
            var categories = await _categoryRepository.SelectAsync(activeOnly: activeOnly);
            return ApiResponseRepository.CreateResponse(categories);
        }
        catch (Exception ex)
        {
            return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, ex.Message);
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult> GetById(int id)
    {
        try
        {
            var rows = await _categoryRepository.SelectAsync(id: id);
            var category = rows.FirstOrDefault();
            return ApiResponseRepository.CreateResponse<object>(category, HttpStatusCode.OK, "Category not found.");
        }
        catch (Exception ex)
        {
            return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CategoryRequestDTO request)
    {
        try
        {
            var trimmedName = request.Name.Trim();
            if (string.IsNullOrWhiteSpace(trimmedName))
            {
                return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, "Category name is required.");
            }

            string? imageUrl = null;
            if (!string.IsNullOrWhiteSpace(request.ImageBase64))
            {
                imageUrl = await _imageStorage.SaveBase64ImageAsync(request.ImageBase64, request.ImageFileName, "categories");
            }

            var cleanDesc = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            var (category, errorCode, errorMessage) = await _categoryRepository.CreateAsync(trimmedName, cleanDesc, imageUrl, request.IsActive);

            if (errorCode != 0 || category is null)
            {
                _imageStorage.DeleteImage(imageUrl);
                var status = errorCode == -1 ? HttpStatusCode.Conflict : HttpStatusCode.BadRequest;
                return StatusCode((int)status, new APIResponse<object>
                {
                    statusCode = status,
                    isSuccess = false,
                    message = errorMessage,
                    errorMessages = new List<string> { errorMessage ?? "Unable to create category." }
                });
            }

            return StatusCode(StatusCodes.Status201Created, new APIResponse<CategoryResponseDTO>
            {
                statusCode = HttpStatusCode.Created,
                isSuccess = true,
                message = "Category created successfully.",
                result = category
            });
        }
        catch (Exception ex)
        {
            return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] CategoryRequestDTO request)
    {
        try
        {
            var trimmedName = request.Name.Trim();
            if (string.IsNullOrWhiteSpace(trimmedName))
            {
                return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, "Category name is required.");
            }

            var cleanDesc = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            return await ApplyUpdateAsync(id, trimmedName, cleanDesc, request.IsActive, request.RemoveImage, request.ImageBase64, request.ImageFileName);
        }
        catch (Exception ex)
        {
            return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, ex.Message);
        }
    }

    [HttpPatch("{id:int}")]
    public async Task<ActionResult> Patch(int id, [FromBody] CategoryPatchRequestDTO request)
    {
        try
        {
            var existingRows = await _categoryRepository.SelectAsync(id: id);
            var existing = existingRows.FirstOrDefault();
            if (existing is null)
            {
                return ApiResponseRepository.CreateResponse<CategoryResponseDTO>(null, HttpStatusCode.NotFound, "Category not found.");
            }

            var existingDict = (IDictionary<string, object?>)existing;
            var currentName = existingDict.TryGetValue("Name", out var nObj) ? nObj?.ToString() ?? string.Empty : string.Empty;
            var currentDesc = existingDict.TryGetValue("Description", out var dObj) ? dObj?.ToString() : null;
            var currentActive = existingDict.TryGetValue("IsActive", out var aObj) && aObj is bool b ? b : true;

            var nextName = request.Name is not null ? request.Name.Trim() : currentName;
            if (string.IsNullOrWhiteSpace(nextName))
            {
                return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, "Category name cannot be empty.");
            }

            var nextDesc = request.Description is not null
                ? (string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim())
                : currentDesc;
            var nextActive = request.IsActive ?? currentActive;

            return await ApplyUpdateAsync(id, nextName, nextDesc, nextActive, request.RemoveImage, request.ImageBase64, request.ImageFileName, existingDict);
        }
        catch (Exception ex)
        {
            return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            var (errorCode, errorMessage, deletedImageUrl) = await _categoryRepository.DeleteAsync(id);
            if (errorCode != 0)
            {
                var status = errorCode == -2 ? HttpStatusCode.NotFound : HttpStatusCode.BadRequest;
                return StatusCode((int)status, new APIResponse<object>
                {
                    statusCode = status,
                    isSuccess = false,
                    message = errorMessage,
                    errorMessages = new List<string> { errorMessage ?? "Unable to delete category." }
                });
            }

            _imageStorage.DeleteImage(deletedImageUrl);
            return ApiResponseRepository.CreateResponse(new { id }, HttpStatusCode.OK, successMessage: "Category deleted successfully.");
        }
        catch (Exception ex)
        {
            return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, ex.Message);
        }
    }

    private async Task<ActionResult> ApplyUpdateAsync(
        int id,
        string name,
        string? description,
        bool isActive,
        bool removeImage,
        string? imageBase64,
        string? imageFileName,
        IDictionary<string, object?>? preloadedDict = null)
    {
        var existingDict = preloadedDict;
        if (existingDict is null)
        {
            var existingRows = await _categoryRepository.SelectAsync(id: id);
            var existing = existingRows.FirstOrDefault();
            if (existing is null)
            {
                return ApiResponseRepository.CreateResponse<CategoryResponseDTO>(null, HttpStatusCode.NotFound, "Category not found.");
            }
            existingDict = (IDictionary<string, object?>)existing;
        }

        var existingImageUrl = existingDict.TryGetValue("ImageUrl", out var imgObj) ? imgObj?.ToString() : null;
        var nextImageUrl = existingImageUrl;
        string? newlySavedImage = null;

        if (!string.IsNullOrWhiteSpace(imageBase64))
        {
            newlySavedImage = await _imageStorage.SaveBase64ImageAsync(imageBase64, imageFileName, "categories");
            nextImageUrl = newlySavedImage;
        }
        else if (removeImage)
        {
            nextImageUrl = null;
        }

        var (updated, errorCode, errorMessage) = await _categoryRepository.UpdateAsync(id, name, description, nextImageUrl, isActive);

        if (errorCode != 0 || updated is null)
        {
            _imageStorage.DeleteImage(newlySavedImage);
            var status = errorCode == -2 ? HttpStatusCode.NotFound : errorCode == -1 ? HttpStatusCode.Conflict : HttpStatusCode.BadRequest;
            return StatusCode((int)status, new APIResponse<object>
            {
                statusCode = status,
                isSuccess = false,
                message = errorMessage,
                errorMessages = new List<string> { errorMessage ?? "Unable to update category." }
            });
        }

        if (newlySavedImage is not null || removeImage)
        {
            _imageStorage.DeleteImage(existingImageUrl);
        }

        return ApiResponseRepository.CreateResponse(updated, HttpStatusCode.OK, successMessage: "Category updated successfully.");
    }
}
