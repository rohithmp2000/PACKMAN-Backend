using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS_API.DTOs.APIResponseDTO;
using MIS_API.Repos.CommonRepository;
using PackmanOrderApi.DTOs.ProductDTO;
using PackmanOrderApi.Repos.IRepository;
using PackmanOrderApi.Services;

namespace PackmanOrderApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProductsController : Controller
{
    private readonly IProductRepository _productRepository;
    private readonly ImageStorageService _imageStorage;

    public ProductsController(IProductRepository productRepository, ImageStorageService imageStorage)
    {
        _productRepository = productRepository;
        _imageStorage = imageStorage;
    }

    [HttpGet]
    public async Task<ActionResult> GetAll(
        [FromQuery] int? categoryId = null,
        [FromQuery] string? search = null,
        [FromQuery] bool activeOnly = false)
    {
        try
        {
            var products = await _productRepository.SelectAsync(categoryId: categoryId, search: search, activeOnly: activeOnly);
            return ApiResponseRepository.CreateResponse(products);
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
            var rows = await _productRepository.SelectAsync(id: id);
            var product = rows.FirstOrDefault();
            return ApiResponseRepository.CreateResponse<object>(product, HttpStatusCode.OK, "Product not found.");
        }
        catch (Exception ex)
        {
            return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] ProductRequestDTO request)
    {
        try
        {
            var trimmedName = request.Name.Trim();
            if (string.IsNullOrWhiteSpace(trimmedName))
            {
                return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, "Product name is required.");
            }

            if (request.Price <= 0)
            {
                return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, "Product price must be greater than zero.");
            }

            string? imageUrl = null;
            if (!string.IsNullOrWhiteSpace(request.ImageBase64))
            {
                imageUrl = await _imageStorage.SaveBase64ImageAsync(request.ImageBase64, request.ImageFileName, "products");
            }

            var cleanDesc = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            var (product, errorCode, errorMessage) = await _productRepository.CreateAsync(
                trimmedName, cleanDesc, request.Price, request.CategoryId, imageUrl, request.IsActive);

            if (errorCode != 0 || product is null)
            {
                _imageStorage.DeleteImage(imageUrl);
                return StatusCode(StatusCodes.Status400BadRequest, new APIResponse<object>
                {
                    statusCode = HttpStatusCode.BadRequest,
                    isSuccess = false,
                    message = errorMessage,
                    errorMessages = new List<string> { errorMessage ?? "Unable to create product." }
                });
            }

            return StatusCode(StatusCodes.Status201Created, new APIResponse<ProductResponseDTO>
            {
                statusCode = HttpStatusCode.Created,
                isSuccess = true,
                message = "Product created successfully.",
                result = product
            });
        }
        catch (Exception ex)
        {
            return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] ProductRequestDTO request)
    {
        try
        {
            var trimmedName = request.Name.Trim();
            if (string.IsNullOrWhiteSpace(trimmedName))
            {
                return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, "Product name is required.");
            }

            if (request.Price <= 0)
            {
                return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, "Product price must be greater than zero.");
            }

            var cleanDesc = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            return await ApplyUpdateAsync(id, trimmedName, cleanDesc, request.Price, request.CategoryId, request.IsActive, request.RemoveImage, request.ImageBase64, request.ImageFileName);
        }
        catch (Exception ex)
        {
            return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, ex.Message);
        }
    }

    [HttpPatch("{id:int}")]
    public async Task<ActionResult> Patch(int id, [FromBody] ProductPatchRequestDTO request)
    {
        try
        {
            var existingRows = await _productRepository.SelectAsync(id: id);
            var existing = existingRows.FirstOrDefault();
            if (existing is null)
            {
                return ApiResponseRepository.CreateResponse<ProductResponseDTO>(null, HttpStatusCode.NotFound, "Product not found.");
            }

            var existingDict = (IDictionary<string, object?>)existing;
            var currentName = existingDict.TryGetValue("Name", out var nObj) ? nObj?.ToString() ?? string.Empty : string.Empty;
            var currentDesc = existingDict.TryGetValue("Description", out var dObj) ? dObj?.ToString() : null;
            var currentPrice = existingDict.TryGetValue("Price", out var pObj) && pObj is not null ? Convert.ToDecimal(pObj) : 0m;
            var currentCatId = existingDict.TryGetValue("CategoryId", out var cObj) && cObj is not null ? Convert.ToInt32(cObj) : 0;
            var currentActive = existingDict.TryGetValue("IsActive", out var aObj) && aObj is bool b ? b : true;

            var nextName = request.Name is not null ? request.Name.Trim() : currentName;
            if (string.IsNullOrWhiteSpace(nextName))
            {
                return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, "Product name cannot be empty.");
            }

            var nextPrice = request.Price ?? currentPrice;
            if (nextPrice <= 0)
            {
                return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, "Product price must be greater than zero.");
            }

            var nextDesc = request.Description is not null
                ? (string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim())
                : currentDesc;
            var nextCatId = request.CategoryId ?? currentCatId;
            var nextActive = request.IsActive ?? currentActive;

            return await ApplyUpdateAsync(id, nextName, nextDesc, nextPrice, nextCatId, nextActive, request.RemoveImage, request.ImageBase64, request.ImageFileName, existingDict);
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
            var (errorCode, errorMessage, deletedImageUrl) = await _productRepository.DeleteAsync(id);
            if (errorCode != 0)
            {
                var status = errorCode == -2 ? HttpStatusCode.NotFound : HttpStatusCode.BadRequest;
                return StatusCode((int)status, new APIResponse<object>
                {
                    statusCode = status,
                    isSuccess = false,
                    message = errorMessage,
                    errorMessages = new List<string> { errorMessage ?? "Unable to delete product." }
                });
            }

            _imageStorage.DeleteImage(deletedImageUrl);
            return ApiResponseRepository.CreateResponse(new { id }, HttpStatusCode.OK, successMessage: "Product deleted successfully.");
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
        decimal price,
        int categoryId,
        bool isActive,
        bool removeImage,
        string? imageBase64,
        string? imageFileName,
        IDictionary<string, object?>? preloadedDict = null)
    {
        var existingDict = preloadedDict;
        if (existingDict is null)
        {
            var existingRows = await _productRepository.SelectAsync(id: id);
            var existing = existingRows.FirstOrDefault();
            if (existing is null)
            {
                return ApiResponseRepository.CreateResponse<ProductResponseDTO>(null, HttpStatusCode.NotFound, "Product not found.");
            }
            existingDict = (IDictionary<string, object?>)existing;
        }

        var existingImageUrl = existingDict.TryGetValue("ImageUrl", out var imgObj) ? imgObj?.ToString() : null;
        var nextImageUrl = existingImageUrl;
        string? newlySavedImage = null;

        if (!string.IsNullOrWhiteSpace(imageBase64))
        {
            newlySavedImage = await _imageStorage.SaveBase64ImageAsync(imageBase64, imageFileName, "products");
            nextImageUrl = newlySavedImage;
        }
        else if (removeImage)
        {
            nextImageUrl = null;
        }

        var (updated, errorCode, errorMessage) = await _productRepository.UpdateAsync(
            id, name, description, price, categoryId, nextImageUrl, isActive);

        if (errorCode != 0 || updated is null)
        {
            _imageStorage.DeleteImage(newlySavedImage);
            var status = errorCode == -2 ? HttpStatusCode.NotFound : HttpStatusCode.BadRequest;
            return StatusCode((int)status, new APIResponse<object>
            {
                statusCode = status,
                isSuccess = false,
                message = errorMessage,
                errorMessages = new List<string> { errorMessage ?? "Unable to update product." }
            });
        }

        if (newlySavedImage is not null || removeImage)
        {
            _imageStorage.DeleteImage(existingImageUrl);
        }

        return ApiResponseRepository.CreateResponse(updated, HttpStatusCode.OK, successMessage: "Product updated successfully.");
    }
}
