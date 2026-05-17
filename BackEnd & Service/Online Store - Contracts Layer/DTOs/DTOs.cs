

using Microsoft.AspNetCore.Http;

namespace ContractsLayer.OnlineStore.Shared.DTOs;

// ================================================================
//  SHARED
// ================================================================

// نتيجة كل عملية CRUD
public record clsResult(bool Success, string Message)
{
    public static clsResult Ok(string message = "") => new(true, message);
    public static clsResult Fail(string message) => new(false, message);
}

public record clsResult<T>(bool Success, string Message, T? Data)
{
    public static clsResult<T> Ok(T data, string message = "") => new(true, message, data);
    public static clsResult<T> Fail(string message) => new(false, message, default);
}

// نتيجة أي استعلام مع Pagination
public record clsPagedResult<T>(List<T> Items, int TotalCount);


// ================================================================
//  USERS
// ================================================================

// ── sp_Users_Insert ─────────────────────────────────────────────
public record clsUserRegisterRequest(
    string FullName,
    string Email,
    string Password
);

// 2. DTO خاص بلوحة تحكم الآدمن (يحتوي على Role ليتمكن الآدمن من تحديده)
public record clsAdminCreateUserRequest(
    string FullName,
    string Email,
    string Password,
    string Role
);

// 3. DTO الداخلي الذي يذهب لطبقة البيانات Data Access (هذا نفس القديم الخاص بك)
public record clsUserCreateRequest(
    string FullName,
    string Email,
    string Password, // في هذه المرحلة سيكون مشفراً
    string Role
);




// ── sp_Users_Update ─────────────────────────────────────────────
// 1. DTO خاص بالزبون لتحديث ملفه الشخصي (لا يحتوي على Role)
public record clsUserProfileUpdateRequest(
    int UserID,
    string FullName,
    string Email
);

// 2. DTO خاص بالآدمن لتحديث بيانات أي مستخدم (يحتوي على Role)
public record clsAdminUserUpdateRequest(
    int UserID,
    string FullName,
    string Email,
    string Role
);

// 3. الـ DTO الأساسي الذي يذهب لطبقة الـ Data Access (القديم الخاص بك يظل كما هو)
public record clsUserUpdateRequest(
    int UserID,
    string FullName,
    string Email,
    string Role
);

// ── sp_Users_UpdatePassword ─────────────────────────────────────
public record clsChangePasswordRequest(
    int UserID,
    string NewPassword      // plain text — البزنس يعمل hash
);

// ── sp_Users_Delete ─────────────────────────────────────────────
// بس بتمرر int userId — ما تحتاج record

// ── sp_Users_GetAll ─────────────────────────────────────────────
public record clsUserPageRequest(
    int PageNumber = 1,
    int PageSize = 20
);

// ── sp_Users_GetByID ────────────────────────────────────────────
// بس بتمرر int userId — ما تحتاج record

// ── sp_Users_GetByEmail ─────────────────────────────────────────
// بس بتمرر string email — ما تحتاج record

// ── sp_Users_Search ─────────────────────────────────────────────
public record clsUserSearchRequest(
    string Keyword,
    string? Role = null,
    int PageNumber = 1,
    int PageSize = 20
);

// ── Login (Business logic) ───────────────────────────────────────
public record clsLoginRequest(
    string Email,
    string Password
);

// ── Responses ───────────────────────────────────────────────────
public record clsUserResponse(
    int UserID,
    string FullName,
    string Email,
    string Role,
    DateTime CreatedDate
);

public record clsLoginResponse(
    bool Success,
    string Message,
    string Token,           // 👈 أضفنا هذا
    string RefreshToken,    // 👈 وأضفنا هذا
    int UserID,
    string FullName,
    string Role
);

// ================================================================
//  PRODUCTS
// ================================================================

// ── sp_Products_Insert ──────────────────────────────────────────
public record clsProductCreateRequest(
    string ProductName,
    decimal Price,
    int Quantity,
    string ImagePath      // nullable — المنتج ممكن ما يكون عنده صورة
);

// ── sp_Products_Update (مع صورة) ────────────────────────────────
public record clsProductUpdateRequest(
    int ProductID,
    string ProductName,
    decimal Price,
    int Quantity,
    string ImagePath     // null = ما تغيرت الصورة
);

// ── sp_Products_Delete ──────────────────────────────────────────
// بس بتمرر int productId — ما تحتاج record

// ── sp_Products_GetAll ──────────────────────────────────────────
public record clsProductPageRequest(
    int PageNumber = 1,
    int PageSize = 20
);

// ── sp_Products_GetByID ─────────────────────────────────────────
// بس بتمرر int productId — ما تحتاج record

// ── sp_Products_Search ──────────────────────────────────────────
public record clsProductSearchRequest(
    string Keyword,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    bool InStockOnly = false,
    int PageNumber = 1,
    int PageSize = 20
);

// ── sp_Products_UpdateStock ─────────────────────────────────────
public record clsUpdateStockRequest(
    int ProductID,
    int Quantity        // موجب = إضافة ، سالب = تخفيض
);

// ── sp_Products_GetLowStock ─────────────────────────────────────
public record clsLowStockRequest(
    int Threshold = 10
);

// ── Responses ───────────────────────────────────────────────────
public record clsProductResponse(
    int ProductID,
    string ProductName,
    decimal Price,
    int Quantity,
    string? ImagePath,          // nullable — ممكن ما يكون عنده صورة
    DateTime CreatedDate
);


// ================================================================
//  ORDERS
// ================================================================

// ── sp_Orders_Insert ────────────────────────────────────────────
public record clsOrderCreateRequest(
    string Destination,
    string OrderPriority,
    List<clsOrderItemRequest> Items
);

public record clsOrderItemRequest(
    int ProductID,
    int Quantity,
    decimal Price
);

// ── sp_Orders_Update ────────────────────────────────────────────
public record clsOrderUpdateRequest(
    int OrderID,
    string Destination,
    string OrderPriority,
    DateTime? ShippedDate = null
);

// ── sp_Orders_Delete ────────────────────────────────────────────
// بس بتمرر int orderId — ما تحتاج record

// ── sp_Orders_GetAll ────────────────────────────────────────────
public record clsOrderPageRequest(
    int PageNumber = 1,
    int PageSize = 20
);

// ── sp_Orders_GetByID ───────────────────────────────────────────
// بس بتمرر int orderId — ما تحتاج record

// ── sp_Orders_GetByUserID ───────────────────────────────────────
public record clsOrderByUserRequest(
    int UserID,
    int PageNumber = 1,
    int PageSize = 20
);

// ── sp_Orders_UpdateShippedDate ─────────────────────────────────
public record clsMarkShippedRequest(
    int OrderID,
    DateTime ShippedDate
);

// ── sp_Orders_GetByDateRange ────────────────────────────────────
public record clsOrderDateRangeRequest(
    DateTime StartDate,
    DateTime EndDate,
    string? Priority = null,
    int PageNumber = 1,
    int PageSize = 50
);

// ── sp_Orders_GetPendingShipment ────────────────────────────────
// ما تحتاج record — بدون parameters

// ── sp_Orders_GetSalesSummary ───────────────────────────────────
public record clsSalesReportRequest(
    DateTime StartDate,
    DateTime EndDate
);

// ── Responses ───────────────────────────────────────────────────
public record clsOrderResponse(
    int OrderID,
    int UserID,
    string FullName,
    string Email,
    string Destination,
    decimal TotalPrice,
    DateTime CreatedDate,
    DateTime? ShippedDate,
    string OrderPriority,
    List<clsOrderItemResponse> Items
);

public class clsSalesSummaryResponse
{
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AvgOrderValue { get; set; }
    public decimal MinOrder { get; set; }
    public decimal MaxOrder { get; set; }
    public int PendingOrders { get; set; }
    public int ShippedOrders { get; set; }
}


// ================================================================
//  ORDER ITEMS
// ================================================================

// ── sp_OrderItems_Insert ────────────────────────────────────────
public record clsOrderItemAddRequest(
    int OrderID,
    int ProductID,
    int Quantity,
    decimal Price
);

// ── sp_OrderItems_Update ────────────────────────────────────────
public record clsOrderItemUpdateRequest(
    int OrderItemID,
    int Quantity,
    decimal Price
);

// ── sp_OrderItems_Delete ────────────────────────────────────────
// بس بتمرر int orderItemId — ما تحتاج record

// ── sp_OrderItems_GetByOrderID ──────────────────────────────────
// بس بتمرر int orderId — ما تحتاج record

// ── sp_OrderItems_GetByID ───────────────────────────────────────
// بس بتمرر int orderItemId — ما تحتاج record

// ── sp_OrderItems_GetTopSellingProducts ─────────────────────────
public record clsTopProductsRequest(
    int TopN = 10,
    DateTime? StartDate = null,
    DateTime? EndDate = null
);

// ── Responses ───────────────────────────────────────────────────
public record clsOrderItemResponse(
    int OrderItemID,
    int OrderID,
    int ProductID,
    string ProductName,
    int Quantity,
    decimal Price,
    decimal LineTotal,
    string ImagePath
);

public record clsTopProductResponse(
    int ProductID,
    string ProductName,
    int TotalUnitsSold,
    decimal TotalRevenue
);


// ================================================================
//  REFRESH TOKENS
// ================================================================

// ── sp_Tokens_Insert ────────────────────────────────────────────
public record clsTokenIssueRequest(
    int UserID,
    string Token,
    DateTime Expires
);

// ── sp_Tokens_GetByToken ────────────────────────────────────────
// بس بتمرر string token — ما تحتاج record

// ── sp_Tokens_GetByUserID ───────────────────────────────────────
public record clsTokenByUserRequest(
    int UserID,
    bool ActiveOnly = false
);

// ── sp_Tokens_Revoke ────────────────────────────────────────────
// بس بتمرر string token — ما تحتاج record

// ── sp_Tokens_RevokeAllByUserID ─────────────────────────────────
// بس بتمرر int userId — ما تحتاج record

// ── sp_Tokens_Delete ────────────────────────────────────────────
// بس بتمرر int refreshTokenId — ما تحتاج record

// ── sp_Tokens_CleanupExpired ────────────────────────────────────
// ما تحتاج record — بدون parameters

// ── sp_Tokens_ValidateAndRotate ─────────────────────────────────
public record clsTokenRotateRequest(
    string OldToken,
    string NewToken,
    DateTime NewExpires
);

// ── Responses ───────────────────────────────────────────────────
public record clsTokenResponse(
    int RefreshTokenID,
    int UserID,
    string Token,
    DateTime Expires,
    bool IsActive
);

public record clsTokenRotateResponse(
    int UserID,
    string Role,
    int NewTokenID
);

public record clsCleanupResult(
    int DeletedTokensCount
);


// ================================================================
//  DASHBOARD & REPORTS
// ================================================================

// ── sp_Dashboard_GetSummary ─────────────────────────────────────
// ما تحتاج record — بدون parameters

// ── sp_Reports_MonthlySales ─────────────────────────────────────
public record clsMonthlySalesRequest(
    int? Year = null        // null = السنة الحالية
);

// ── sp_Reports_CustomerOrderHistory ────────────────────────────
// بس بتمرر int userId — ما تحتاج record

// ── Responses ───────────────────────────────────────────────────
public record clsDashboardResponse(
    int TotalUsers,
    int TotalProducts,
    int OutOfStockProducts,
    int TotalOrders,
    int PendingOrders,
    decimal TotalRevenue,
    int OrdersToday,
    decimal RevenueToday
);

public record clsMonthlySalesResponse(
    int Month,
    int OrderCount,
    decimal Revenue
);

public record clsCustomerHistoryResponse(
    int UserID,
    string FullName,
    string Email,
    int TotalOrders,
    decimal TotalSpent,
    DateTime FirstOrder,
    DateTime LastOrder,
    List<clsOrderResponse> RecentOrders
);


// Shopping Cart DTOs 
public record clsCartItemRequest(int UserID,int ProductID, int Quantity);


public record clsDeleteCartItemRequest(int UserID,int ItemID);
// لعرض العناصر في السلة
public record clsCartItemResponse(
    int ItemID,
    int ProductID, 
    string ProductName,
    decimal Price,
    int Quantity,
    decimal TotalPrice,
    string ImagePath
);

public record UpdateQuantityDtRequest(int CartItemID, int UserID, int NewQuantity);


public record ProductCreateApiRequest(
    string ProductName,
    decimal Price,
    int Quantity,
    IFormFile? ImageFile 
);


public record ProductUpdateApiRequest(
int ProductID,
string ProductName,
decimal Price,
int Quantity,
IFormFile? ImageFile // اختياري: إذا لم يرفع صورة جديدة، سيبقى null
);

