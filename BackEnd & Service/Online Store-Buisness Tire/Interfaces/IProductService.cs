using Microsoft.AspNetCore.Http;
using  ContractsLayer.OnlineStore.Shared.DTOs;

namespace Online_Store_Buisness_Tire.Services
{
    public interface IProductService
    {
        Task<int> AddProductAsync(clsProductCreateRequest request);
        Task<bool> UpdateProductAsync(clsProductUpdateRequest request);
        Task<bool> DeleteAsync(int productId);
        Task<clsProductResponse?> FindAsync(int productId);
        Task<clsProductResponse?> FindAsync(string productName);
        Task<clsPagedResult<clsProductResponse>> GetAllProductsAsync(int page = 1, int size = 20);
        Task<bool> UpdateStockAsync(int productId, int newQuantity);
        Task<List<clsProductResponse>> SearchProductsAsync(clsProductSearchRequest request);
    }
}