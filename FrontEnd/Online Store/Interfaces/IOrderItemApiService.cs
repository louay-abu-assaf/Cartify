using ContractsLayer.OnlineStore.Shared.DTOs;
using Online_Store_DataAccess_Tire.DTOs;

namespace Online_Store.Interfaces
{
    public interface IOrderItemApiService
    {
        Task<int> AddOrderItemAsync(InsertOrderItemRequest request);
        Task<bool> DeleteOrderItemAsync(int orderItemId);
        Task<clsOrderItemResponse> GetOrderItemByIdAsync(int orderItemId);
        Task<List<clsOrderItemResponse>> GetOrderItemsByOrderIdAsync(int orderId);
        Task<List<clsOrderItemResponse>> GetTopSellingProductsAsync(int topN, DateTime startDate, DateTime endDate);
        Task<bool> UpdateOrderItemAsync(UpdateOrderItemRequest request);
    }
}