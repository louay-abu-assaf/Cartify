using System;
using System.Collections.Generic;
using System.Text;

namespace Online_Store_DataAccess_Tire.DTOs
{
    public sealed record InsertOrderItemRequest(
        int OrderID,
        int ProductID,
        int Quantity,
        decimal Price
    );

    public sealed record UpdateOrderItemRequest(
        int OrderItemID,
        int Quantity,
        decimal Price
    );

    public sealed record TopSellingProductResult(
        int ProductID,
        string ProductName,
        int TotalUnitsSold,
        decimal TotalRevenue
    );

}
