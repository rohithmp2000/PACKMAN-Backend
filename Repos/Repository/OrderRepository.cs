using System.Data;
using System.Dynamic;
using AuthAPI.Data;
using Microsoft.Data.SqlClient;
using MIS_API.Repos.CommonRepository;
using PackmanOrderApi.DTOs.OrderDTO;
using PackmanOrderApi.Repos.IRepository;

namespace PackmanOrderApi.Repos.Repository;

public class OrderRepository : IOrderRepository
{
    private readonly IDBService dbService;

    public OrderRepository(IDBService _dbService)
    {
        dbService = _dbService;
    }

    public async Task<IEnumerable<dynamic>> SelectAsync(int? id = null)
    {
        List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@Id", (object?)id ?? DBNull.Value)
        };

        var rows = dbService.GetDynamicDataReaderDTFunction("[dbo].[sp_Order_Select]", parameters);
        return GroupOrders(rows);
    }

    public async Task<(OrderHeaderResponseDTO? Order, int ErrorCode, string? ErrorMessage)> CreateAsync(
        int? createdByUserId,
        List<CreateOrderItemRequestDTO> items)
    {
        OrderHeaderResponseDTO? header = null;
        int errorCode = 0;
        string? errorMessage = null;

        try
        {
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@CreatedByUserId", (object?)createdByUserId ?? DBNull.Value),
                new SqlParameter("@Items", items.ToDataTable())
            };

            await foreach (IDataRecord dr in dbService.GetDataReaderAsync("[dbo].[sp_Order_Create]", parameters))
            {
                errorCode = dr.GetInt32("ErrorCode") ?? 0;
                errorMessage = dr.GetString("ErrorMessage");
                if (errorCode != 0)
                {
                    return (null, errorCode, errorMessage);
                }

                header ??= GetHeaderModel(dr);

                var item = GetItemModel(dr);
                if (item is not null)
                {
                    header.Items.Add(item);
                }
            }

            if (header is null)
            {
                return (null, -1, "Failed to save order.");
            }

            return (header, 0, null);
        }
        catch (SqlException ex)
        {
            return (null, -1, ex.Message);
        }
    }

    private static IEnumerable<dynamic> GroupOrders(IEnumerable<dynamic> rows)
    {
        var orderMap = new Dictionary<int, IDictionary<string, object?>>();
        var orderedIds = new List<int>();

        foreach (dynamic row in rows)
        {
            var dict = (IDictionary<string, object?>)row;
            int headerId = Convert.ToInt32(dict["Id"] ?? 0);

            if (!orderMap.TryGetValue(headerId, out var header))
            {
                header = new ExpandoObject() as IDictionary<string, object?>;
                header["Id"] = headerId;
                header["OrderNumber"] = dict["OrderNumber"];
                header["OrderDateTime"] = dict["OrderDateTime"];
                header["Subtotal"] = dict["Subtotal"];
                header["GrandTotal"] = dict["GrandTotal"];
                header["CreatedByUsername"] = dict["CreatedByUsername"];
                header["Items"] = new List<dynamic>();

                orderMap[headerId] = header;
                orderedIds.Add(headerId);
            }

            if (dict.TryGetValue("ItemId", out var itemIdObj) && itemIdObj is not null)
            {
                var item = new ExpandoObject() as IDictionary<string, object?>;
                item["Id"] = itemIdObj;
                item["ProductId"] = dict["ProductId"];
                item["ProductName"] = dict["ProductName"];
                item["UnitPrice"] = dict["UnitPrice"];
                item["Quantity"] = dict["Quantity"];
                item["LineTotal"] = dict["LineTotal"];

                ((List<dynamic>)header["Items"]!).Add(item);
            }
        }

        return orderedIds.Select(id => (dynamic)orderMap[id]).ToList();
    }

    private OrderHeaderResponseDTO GetHeaderModel(IDataRecord dr)
    {
        return new OrderHeaderResponseDTO
        {
            Id = dr.GetInt32("Id") ?? 0,
            OrderNumber = dr.GetString("OrderNumber") ?? string.Empty,
            OrderDateTime = dr.GetDateTime("OrderDateTime") ?? DateTime.UtcNow,
            Subtotal = dr.GetDecimal("Subtotal") ?? 0m,
            GrandTotal = dr.GetDecimal("GrandTotal") ?? 0m,
            CreatedByUsername = dr.GetString("CreatedByUsername"),
            Items = new List<OrderItemResponseDTO>()
        };
    }

    private OrderItemResponseDTO? GetItemModel(IDataRecord dr)
    {
        var itemId = dr.GetInt32("ItemId");
        if (!itemId.HasValue)
        {
            return null;
        }

        return new OrderItemResponseDTO
        {
            Id = itemId.Value,
            ProductId = dr.GetInt32("ProductId") ?? 0,
            ProductName = dr.GetString("ProductName") ?? string.Empty,
            UnitPrice = dr.GetDecimal("UnitPrice") ?? 0m,
            Quantity = dr.GetInt32("Quantity") ?? 0,
            LineTotal = dr.GetDecimal("LineTotal") ?? 0m
        };
    }
}
