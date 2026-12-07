using PackmanOrderApi.DTOs.OrderDTO;

namespace PackmanOrderApi.Repos.IRepository;

public interface IOrderRepository
{
    Task<IEnumerable<dynamic>> SelectAsync(int? id = null);
    Task<(OrderHeaderResponseDTO? Order, int ErrorCode, string? ErrorMessage)> CreateAsync(int? createdByUserId, List<CreateOrderItemRequestDTO> items);
}
