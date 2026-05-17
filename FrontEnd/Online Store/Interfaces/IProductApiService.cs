using ContractsLayer.OnlineStore.Shared.DTOs;

namespace Online_Store.Interfaces
{
    public interface IProductApiService
    {
        Task<bool> CreateProductAsync(clsProductCreateRequest product);
        Task<bool> DeleteProductAsync(int productId);
        Task<clsPagedResult<clsProductResponse>> GetAllProductsAsync(int pageNumber, int pageSize);
        Task<clsProductResponse?> GetProductByIdAsync(int productId);
        Task<clsProductResponse?> GetProductByNameAsync(string productName);
        Task<bool> UpdateProductAsync(clsProductUpdateRequest updatedProduct);
        Task<bool> UpdateStockAsync(int productId, int newQuantity);

        Task<List<clsProductResponse>> SearchProductsAsync(clsProductSearchRequest request);
    }
}