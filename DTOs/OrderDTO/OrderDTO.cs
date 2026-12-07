using System.ComponentModel.DataAnnotations;

namespace PackmanOrderApi.DTOs.OrderDTO;

public class CreateOrderItemRequestDTO
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, 10000)]
    public int Quantity { get; set; }
}

public class CreateOrderRequestDTO
{
    [Required]
    [MinLength(1)]
    public List<CreateOrderItemRequestDTO> Items { get; set; } = new();
}

public class OrderItemResponseDTO
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}

public class OrderHeaderResponseDTO
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDateTime { get; set; }
    public decimal Subtotal { get; set; }
    public decimal GrandTotal { get; set; }
    public string? CreatedByUsername { get; set; }
    public List<OrderItemResponseDTO> Items { get; set; } = new();
}
