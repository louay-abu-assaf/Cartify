using Online_Store_DataAccess_Tire.DTOs;
using  ContractsLayer.OnlineStore.Shared.DTOs;

namespace Online_Store_Buisness_Tire.Interfaces
{
    public interface IOrderItemService
    {
        Task<int> AddOrderItemAsync(InsertOrderItemRequest request);
        Task<bool> DeleteAsync(int OrderItemID);
        Task<clsOrderItemResponse?> GetByID(int OrderItemID);
        Task<List<clsOrderItemResponse>> GetByOrderID(int OrderID);
        Task<List<clsTopProductResponse>> GetTopSellingProducts(int TopN, DateTime StartDate, DateTime EndDate);
        Task<bool> UpdateOrderItemAsync(UpdateOrderItemRequest request);
    }
}