using Online_Store_DataAccess_Tire.DTOs;
using  ContractsLayer.OnlineStore.Shared.DTOs;

public interface IOrderItemData
{
    Task<bool> DeleteAsync(int OrderItemID);
    Task<clsOrderItemResponse?> GetByID(int OrderItemID);
    Task<List<clsOrderItemResponse>> GetByOrderID(int OrderID);
    Task<List<clsTopProductResponse>> GetTopSellingProducts(int TopN, DateTime StartDate, DateTime EndDate);
    Task<int> InsertAsync(InsertOrderItemRequest request);
    Task<bool> UpdateAsync(UpdateOrderItemRequest request);
}