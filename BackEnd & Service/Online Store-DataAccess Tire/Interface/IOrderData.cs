using  ContractsLayer.OnlineStore.Shared.DTOs;

namespace Online_Store_DataAccess_Tire.Interface
{
    public interface IOrderData
    {
        Task<bool> DeleteOrderAsync(int orderId);
        Task<List<clsOrderResponse>> GetAllOrdersAsync(int pageNumber, int pageSize);
        Task<clsOrderResponse?> GetOrderByIdAsync(int orderId);
        Task<List<clsOrderResponse>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate, string Priority, int PageNumber, int PageSize);
        Task<List<clsOrderResponse>> GetOrdersByUserIDAsync(int userId, int PageNumber, int PageSize);
        Task<List<clsOrderResponse>> GetPendingShipmentAsync();
        Task<clsSalesSummaryResponse?> GetSalesSummaryAsync(DateTime StartDate, DateTime EndDate);
        Task<int> InsertOrderAsync(int Userid,clsOrderCreateRequest orderRequest);
        Task<bool> UpdateOrderAsync(clsOrderUpdateRequest orderRequest);

        Task<bool> MarkOrderAsShippedAsync(int orderId);
    }

}