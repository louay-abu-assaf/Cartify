using System.Text.Json.Serialization;

namespace Online_Store___Contracts_Layer.Models;

public class clsUserModel
{
    public int UserID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // وضعنا هذا السطر لمنع إرسال الباسورد للـ Frontend بالخطأ
    [JsonIgnore]
    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "User";
    public DateTime CreatedDate { get; set; }
}
public class clsProductModel
{
    public int ProductID { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedDate { get; set; }

    public string ImagePath { get; set; }
}

public class clsOrderModel
{
    public int OrderID { get; set; }
    public int UserID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ShippedDate { get; set; }
    public string OrderPriority { get; set; } = "Normal";
    public List<clsOrderItemModel> Items { get; set; } = new();
}

public class clsOrderItemModel
{
    public int OrderItemID { get; set; }
    public int OrderID { get; set; }
    public int ProductID { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal LineTotal { get; set; }
}

public class clsRefreshTokenModel
{
    public int RefreshTokenID { get; set; }
    public int UserID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime Expires { get; set; }
    public DateTime Created { get; set; }
    public DateTime? Revoked { get; set; }
    public bool IsActive { get; set; }
}

public class Models<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
}

public class clsSalesSummaryModel
{
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AvgOrderValue { get; set; }
    public decimal MinOrder { get; set; }
    public decimal MaxOrder { get; set; }
    public int PendingOrders { get; set; }
    public int ShippedOrders { get; set; }
}

public class clsDashboardSummaryModel
{
    public int TotalUsers { get; set; }
    public int TotalProducts { get; set; }
    public int OutOfStockProducts { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public int OrdersToday { get; set; }
    public decimal RevenueToday { get; set; }
}

public class clsMonthlySalesModel
{
    public int Month { get; set; }
    public int OrderCount { get; set; }
    public decimal Revenue { get; set; }
}

public class clsCustomerHistoryModel
{
    public int UserID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int TotalOrders { get; set; }
    public decimal TotalSpent { get; set; }
    public DateTime FirstOrder { get; set; }
    public DateTime LastOrder { get; set; }
}

public class clsTopProductModel
{
    public int ProductID { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int TotalUnitsSold { get; set; }
    public decimal TotalRevenue { get; set; }
}
