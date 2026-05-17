using ContractsLayer.OnlineStore.Shared.DTOs;

namespace Online_Store.Interfaces
{
    public interface IOrderApiService
    {
        Task<int> AddOrderAsync(clsOrderCreateRequest request);
        Task<bool> DeleteOrderAsync(int OrderId);
        Task<List<clsOrderResponse>> GetAllOrdersAsync(int pageNumber = 1, int pageSize = 20);
        Task<clsOrderResponse> GetOrderByIdAsync(int orderId);
        Task<List<clsOrderResponse>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<List<clsOrderResponse>> GetOrdersByUserIdAsync(int userId);
        Task<List<clsOrderResponse>> GetPendingShipmentAsync();
        Task<clsSalesSummaryResponse> GetSalesSummaryAsync();
        Task<bool> MarkOrderAsShippedAsync(int orderId);
        Task<bool> UpdateOrderAsync(clsOrderUpdateRequest request);
    }
}