using  ContractsLayer.OnlineStore.Shared.DTOs;

namespace Online_Store_DataAccess_Tire.Interface
{
    public interface IProductData
    {
        Task<bool> DeleteAsync(int productId);
        Task<clsPagedResult<clsProductResponse>> GetAllAsync(int pageNumber = 1, int pageSize = 20);
        Task<clsProductResponse?> GetByIdAsync(int productId);
        Task<clsProductResponse?> GetByNameAsync(string productName);
        Task<List<clsProductResponse>> GetLowStockAsync(int threshold = 10);
        Task<int> InsertProductAsync(clsProductCreateRequest product);
        Task<List<clsProductResponse>> SearchAsync(clsProductSearchRequest product);
        Task<bool> UpdateAsync(clsProductUpdateRequest update);
        Task<bool> UpdateStockAsync(clsUpdateStockRequest request);
    }
}