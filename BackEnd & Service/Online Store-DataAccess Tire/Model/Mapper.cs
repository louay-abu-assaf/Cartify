using Microsoft.Data.SqlClient;
using  ContractsLayer.OnlineStore.Shared.DTOs;
using System.Data;

namespace Online_Store_DataAccess_Tire.Mappers;

// ================================================================
//  كيف تستخدم الـ Mappers
//
//  بدل ما تكرر كود القراءة بكل method:
//
//  ❌ قبل — مكرر بكل method
//  var user = new clsUserResponse(
//      r.GetInt32(r.GetOrdinal("UserID")),
//      r.GetString(r.GetOrdinal("FullName")),
//      ...
//  );
//
//  ✅ هلق — سطر وحد
//  var user = clsUserMapper.Map(reader);
//
// ================================================================


// ================================================================
//  USER MAPPER
//  يستخدم مع:
//    sp_Users_GetAll / sp_Users_GetByID
//    sp_Users_GetByEmail / sp_Users_Search
// ================================================================
public static class clsUserMapper
{
    public static clsUserResponse Map(SqlDataReader r) => new(
        UserID: r.GetInt32(r.GetOrdinal("UserID")),
        FullName: r.GetString(r.GetOrdinal("FullName")),
        Email: r.GetString(r.GetOrdinal("Email")),
        Role: r.GetString(r.GetOrdinal("Role")),
        CreatedDate: r.GetDateTime(r.GetOrdinal("CreatedDate"))
    );

    // sp_Users_GetByEmail بس — بترجع PasswordHash كمان
    public static string MapPasswordHash(SqlDataReader r)
    {
        var ordinal = r.GetOrdinal("PasswordHash");
        return r.IsDBNull(ordinal) ? string.Empty : r.GetString(ordinal);
    }
}


// ================================================================
//  PRODUCT MAPPER
//  يستخدم مع:
//    sp_Products_GetAll / sp_Products_GetByID
//    sp_Products_Search / sp_Products_GetLowStock
// ================================================================
public static class clsProductMapper
{
    public static clsProductResponse Map(SqlDataReader r) => new(
        ProductID: r.GetInt32(r.GetOrdinal("ProductID")),
        ProductName: r.GetString(r.GetOrdinal("ProductName")),
        Price: r.GetDecimal(r.GetOrdinal("Price")),
        Quantity: r.GetInt32(r.GetOrdinal("Quantity")),
        CreatedDate: r.GetDateTime(r.GetOrdinal("CreatedDate")),
        ImagePath : r.GetString(r.GetOrdinal("ImagePath"))
    );
}


// ================================================================
//  ORDER MAPPER
//  يستخدم مع:
//    sp_Orders_GetAll / sp_Orders_GetByID
//    sp_Orders_GetByUserID / sp_Orders_GetByDateRange
//    sp_Orders_GetPendingShipment
//
//  ملاحظة: بعض الـ SPs ما بترجع FullName/Email
//  الـ mapper بيتحقق تلقائياً
// ================================================================
public static class clsOrderMapper
{
    public static clsOrderResponse MapHeader(SqlDataReader r)
    {
        var shippedOrdinal = r.GetOrdinal("ShippedDate");

        // بعض الـ SPs ما بترجع FullName/Email — نتحقق
        var fullName = TryGet(r, "FullName");
        var email = TryGet(r, "Email");

        return new clsOrderResponse(
            OrderID: r.GetInt32(r.GetOrdinal("OrderID")),
            UserID: r.GetInt32(r.GetOrdinal("UserID")),
            FullName: fullName,
            Email: email,
            Destination: r.GetString(r.GetOrdinal("Destination")),
            TotalPrice: r.GetDecimal(r.GetOrdinal("TotalPrice")),
            CreatedDate: r.GetDateTime(r.GetOrdinal("CreatedDate")),
            ShippedDate: r.IsDBNull(shippedOrdinal) ? null : r.GetDateTime(shippedOrdinal),
            OrderPriority: r.GetString(r.GetOrdinal("OrderPriority")),
            Items: new List<clsOrderItemResponse>()
        );
    }

    public static clsOrderItemResponse MapItem(SqlDataReader reader)
    {
        return new clsOrderItemResponse(
            OrderItemID : reader.GetInt32(reader.GetOrdinal("OrderItemID")),
            OrderID: reader.GetInt32(reader.GetOrdinal("OrderID")),
            ProductID: reader.GetInt32(reader.GetOrdinal("ProductID")),
            ProductName: reader.GetString(reader.GetOrdinal("ProductName")),
            Quantity: reader.GetInt32(reader.GetOrdinal("Quantity")),
            Price: reader.GetDecimal(reader.GetOrdinal("Price")),
            LineTotal: reader.GetDecimal(reader.GetOrdinal("LineTotal")),
            ImagePath: reader.GetString(reader.GetOrdinal("ImagePath"))
        );
    }
    // مساعدة — بترجع string.Empty لو الـ column مش موجود
    private static string TryGet(SqlDataReader r, string column)
    {
        for (var i = 0; i < r.FieldCount; i++)
            if (r.GetName(i).Equals(column, StringComparison.OrdinalIgnoreCase))
                return r.IsDBNull(i) ? string.Empty : r.GetString(i);
        return string.Empty;
    }
}


// ================================================================
//  ORDER ITEM MAPPER
//  يستخدم مع:
//    sp_OrderItems_GetByOrderID / sp_OrderItems_GetByID
//    وكمان داخل sp_Orders_GetByID (result set الثاني)
// ================================================================
public static class clsOrderItemMapper
{
    public static clsOrderItemResponse Map(SqlDataReader r) => new(
        OrderItemID: r.GetInt32(r.GetOrdinal("OrderItemID")),
        OrderID : r.GetInt32(r.GetOrdinal("OrderID")),
        ProductID: r.GetInt32(r.GetOrdinal("ProductID")),
        ProductName: r.GetString(r.GetOrdinal("ProductName")),
        Quantity: r.GetInt32(r.GetOrdinal("Quantity")),
        Price: r.GetDecimal(r.GetOrdinal("Price")),
        LineTotal: r.GetDecimal(r.GetOrdinal("LineTotal")),
        ImagePath : r.GetString(r.GetOrdinal("ImagePath"))
    );

    // sp_OrderItems_GetTopSellingProducts
    public static clsTopProductResponse MapTopProduct(SqlDataReader r) => new(
        ProductID: r.GetInt32(r.GetOrdinal("ProductID")),
        ProductName: r.GetString(r.GetOrdinal("ProductName")),
        TotalUnitsSold: r.GetInt32(r.GetOrdinal("TotalUnitsSold")),
        TotalRevenue: r.GetDecimal(r.GetOrdinal("TotalRevenue"))
    );
}


// ================================================================
//  REFRESH TOKEN MAPPER
//  يستخدم مع:
//    sp_Tokens_GetByToken / sp_Tokens_GetByUserID
//
//  ملاحظة: sp_Tokens_GetByToken بترجع FullName/Email/Role
//  sp_Tokens_GetByUserID ما بترجعهن — الـ mapper بيتحقق
// ================================================================
public static class clsTokenMapper
{
    public static clsTokenResponse Map(SqlDataReader r)
    {
        var revokedOrdinal = r.GetOrdinal("Revoked");

        return new clsTokenResponse(
            RefreshTokenID: r.GetInt32(r.GetOrdinal("RefreshTokenID")),
            UserID: r.GetInt32(r.GetOrdinal("UserID")),
            Token: r.GetString(r.GetOrdinal("Token")),
            Expires: r.GetDateTime(r.GetOrdinal("Expires")),
            IsActive: r.GetBoolean(r.GetOrdinal("isActive"))
        );
    }
}


// ================================================================
//  DASHBOARD MAPPER
//  يستخدم مع:
//    sp_Dashboard_GetSummary
//    sp_Reports_MonthlySales
//    sp_Reports_CustomerOrderHistory
// ================================================================
public static class clsDashboardMapper
{
    // sp_Dashboard_GetSummary
    public static clsDashboardResponse MapSummary(SqlDataReader r) => new(
        TotalUsers: r.GetInt32(r.GetOrdinal("TotalUsers")),
        TotalProducts: r.GetInt32(r.GetOrdinal("TotalProducts")),
        OutOfStockProducts: r.GetInt32(r.GetOrdinal("OutOfStockProducts")),
        TotalOrders: r.GetInt32(r.GetOrdinal("TotalOrders")),
        PendingOrders: r.GetInt32(r.GetOrdinal("PendingOrders")),
        TotalRevenue: r.GetDecimal(r.GetOrdinal("TotalRevenue")),
        OrdersToday: r.GetInt32(r.GetOrdinal("OrdersToday")),
        RevenueToday: r.GetDecimal(r.GetOrdinal("RevenueToday"))
    );

    // sp_Reports_MonthlySales
    public static clsMonthlySalesResponse MapMonthlySales(SqlDataReader r) => new(
        Month: r.GetInt32(r.GetOrdinal("Month")),
        OrderCount: r.GetInt32(r.GetOrdinal("OrderCount")),
        Revenue: r.GetDecimal(r.GetOrdinal("Revenue"))
    );

    // sp_Orders_GetSalesSummary
    public static clsSalesSummaryResponse MapSalesSummary(SqlDataReader r) => new clsSalesSummaryResponse
    {
        TotalOrders = r.GetInt32(r.GetOrdinal("TotalOrders")),
        TotalRevenue = r.GetDecimal(r.GetOrdinal("TotalRevenue")),
        AvgOrderValue = r.GetDecimal(r.GetOrdinal("AvgOrderValue")),
        MinOrder = r.GetDecimal(r.GetOrdinal("MinOrder")),
        MaxOrder = r.GetDecimal(r.GetOrdinal("MaxOrder")),


        PendingOrders = r.GetInt32(r.GetOrdinal("PendingOrders")),
        ShippedOrders = r.GetInt32(r.GetOrdinal("ShippedOrders"))
    };
}
