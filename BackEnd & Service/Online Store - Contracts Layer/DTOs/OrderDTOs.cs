using System;
using System.Collections.Generic;
using System.Text;

namespace Online_Store_DataAccess_Tire.DTOs
{
    public sealed class OrderItemXml(
        int ProductID,
        int Quantity,
        decimal Price
    );

    public sealed class InsertOrderRequest(
        int UserID,
        string Destination,
        string OrderPriority,
        IReadOnlyList<OrderItemXml> Items
    );

    public sealed class UpdateOrderRequest(
        int OrderID,
        string Destination,
        string OrderPriority,
        DateTime? ShippedDate = null
    );

    public sealed class GetOrdersByDateRangeRequest(
        DateTime StartDate,
        DateTime EndDate,
        string? Priority = null,
        int PageNumber = 1,
        int PageSize = 50
    );

    public sealed class SalesSummaryResult(
    int TotalOrders,
    decimal TotalRevenue,
    decimal AvgOrderValue,
    decimal MinOrder,
    decimal MaxOrder,
    int PendingOrders,
    int ShippedOrders
);
}
