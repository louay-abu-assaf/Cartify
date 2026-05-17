using System;
using System.Collections.Generic;
using System.Text;

namespace Online_Store_DataAccess_Tire.DTOs
{
    public sealed record DashboardSummaryResult(
        int TotalUsers,
        int TotalProducts,
        int OutOfStockProducts,
        int TotalOrders,
        int PendingOrders,
        decimal TotalRevenue,
        int OrdersToday,
        decimal RevenueToday
    );

    public sealed record MonthlySalesResult(
        int Month,
        int OrderCount,
        decimal Revenue
    );

    public sealed record CustomerOrderHistoryResult(
        int UserID,
        string FullName,
        string Email,
        int TotalOrders,
        decimal TotalSpent,
        DateTime FirstOrder,
        DateTime LastOrder
    );
}
