using  ContractsLayer.OnlineStore.Shared.DTOs;

namespace Online_Store_Buisness_Tire.Services
{
    public interface IOrderService
    {
        Task<int> AddOrderAsync(int UserID, clsOrderCreateRequest orderRequest);
        Task<bool> DeleteOrderAsync(int orderId);
        Task<List<clsOrderResponse>> GetAllOrdersAsync(int pageNumber, int pageSize);
        Task<clsOrderResponse?> GetOrderByIdAsync(int orderId);
        Task<List<clsOrderResponse>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate, int PageNumber, int PageSize);
        Task<List<clsOrderResponse>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate, string Priority, int PageNumber, int PageSize);
        Task<List<clsOrderResponse>> GetOrdersByPriorityAsync(string Priority, int PageNumber, int PageSize);
        Task<List<clsOrderResponse>> GetOrdersByUserIDAsync(int userId, int PageNumber, int PageSize);
        Task<List<clsOrderResponse>> GetPendingShipmentAsync();
        Task<clsSalesSummaryResponse?> GetSalesSummaryAsync(DateTime StartDate, DateTime EndDate);
        Task<bool> UpdateOrderAsync(clsOrderUpdateRequest orderRequest);

        Task<bool> MarkOrderAsShippedAsync(int orderId);
    }
}