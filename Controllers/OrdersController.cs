using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS_API.DTOs.APIResponseDTO;
using MIS_API.Repos.CommonRepository;
using PackmanOrderApi.DTOs.OrderDTO;
using PackmanOrderApi.Repos.IRepository;

namespace PackmanOrderApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OrdersController : Controller
{
    private readonly IOrderRepository _orderRepository;

    public OrdersController(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    [HttpGet]
    public async Task<ActionResult> GetAll()
    {
        try
        {
            var orders = await _orderRepository.SelectAsync();
            return ApiResponseRepository.CreateResponse(orders);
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
            var rows = await _orderRepository.SelectAsync(id: id);
            var order = rows.FirstOrDefault();
            return ApiResponseRepository.CreateResponse<object>(order, HttpStatusCode.OK, "Order not found.");
        }
        catch (Exception ex)
        {
            return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CreateOrderRequestDTO request)
    {
        try
        {
            if (request.Items is null || request.Items.Count == 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new APIResponse<object>
                {
                    statusCode = HttpStatusCode.BadRequest,
                    isSuccess = false,
                    message = "At least one product is required to save an order.",
                    errorMessages = new List<string> { "At least one product is required to save an order." }
                });
            }

            int? userId = null;
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(idClaim, out var parsedUserId))
            {
                userId = parsedUserId;
            }

            var (order, errorCode, errorMessage) = await _orderRepository.CreateAsync(userId, request.Items);

            if (errorCode != 0 || order is null)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new APIResponse<object>
                {
                    statusCode = HttpStatusCode.BadRequest,
                    isSuccess = false,
                    message = errorMessage,
                    errorMessages = new List<string> { errorMessage ?? "Unable to save order." }
                });
            }

            return StatusCode(StatusCodes.Status201Created, new APIResponse<OrderHeaderResponseDTO>
            {
                statusCode = HttpStatusCode.Created,
                isSuccess = true,
                message = "Order saved successfully.",
                result = order
            });
        }
        catch (Exception ex)
        {
            return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, ex.Message);
        }
    }
}
