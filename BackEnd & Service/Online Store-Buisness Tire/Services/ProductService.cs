using Online_Store_Buisness_Tire.Interfaces;
using Online_Store_DataAccess_Tire.Interface;
using  ContractsLayer.OnlineStore.Shared.DTOs;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Online_Store_Buisness_Tire.Services;

public class ProductService : IProductService
{
    private readonly IProductData _productData;
    private readonly IImageService _imageService;

    // تم إصلاح الـ Constructor النظيف
    public ProductService(IProductData productData, IImageService imageService)
    {
        _productData = productData;
        _imageService = imageService;
    }

    // ─────────────────────────────────────────────────────────────
    // Add Product (نظيف جداً - يستقبل الـ DTO المليء بالمسار ويمرره)
    // ─────────────────────────────────────────────────────────────
    public async Task<int> AddProductAsync(clsProductCreateRequest request)
    {
        // لم نعد نحتاج لمعالجة الصورة هنا، الكنترولر قام بالواجب ووضع المسار في الـ request
        return await _productData.InsertProductAsync(request);
    }

    // ─────────────────────────────────────────────────────────────
    // Update Product (نظيف جداً)
    // ─────────────────────────────────────────────────────────────
    public async Task<bool> UpdateProductAsync(clsProductUpdateRequest request)
    {
        // الكنترولر قام برفع الصورة الجديدة وحذف القديمة ووضع المسار النهائي في الـ request
        return await _productData.UpdateAsync(request);
    }

    // ─────────────────────────────────────────────────────────────
    // Delete Product
    // ─────────────────────────────────────────────────────────────
    public async Task<bool> DeleteAsync(int productId)
    {
        // هنا دور الـ ImageService ضروري! نحذف المنتج، وإذا نجح نحذف صورته
        var product = await _productData.GetByIdAsync(productId);

        if (product == null) return false;

        bool deleted = await _productData.DeleteAsync(productId);

        if (deleted && !string.IsNullOrEmpty(product.ImagePath))
        {
            _imageService.DeleteImage(product.ImagePath);
        }

        return deleted;
    }

    // ─────────────────────────────────────────────────────────────
    // GetAll
    // ─────────────────────────────────────────────────────────────
    public async Task<clsPagedResult<clsProductResponse>> GetAllProductsAsync(int page = 1, int size = 20)
    {
        return await _productData.GetAllAsync(page, size);
    }

    // ─────────────────────────────────────────────────────────────
    // Find by ID
    // ─────────────────────────────────────────────────────────────
    public async Task<clsProductResponse?> FindAsync(int productId)
    {
        return await _productData.GetByIdAsync(productId);
    }

    // ─────────────────────────────────────────────────────────────
    // Find by Name
    // ─────────────────────────────────────────────────��───────────
    public async Task<clsProductResponse?> FindAsync(string productName)
    {
        return await _productData.GetByNameAsync(productName);
    }

    // ─────────────────────────────────────────────────────────────
    // UpdateStock
    // ─────────────────────────────────────────────────────────────
    public async Task<bool> UpdateStockAsync(int productId, int newQuantity)
    {
        return await _productData.UpdateStockAsync(new clsUpdateStockRequest(productId, newQuantity));
    }

    public async Task<List<clsProductResponse>> SearchProductsAsync(clsProductSearchRequest request)
    {
        return await _productData.SearchAsync(request);
    }
}