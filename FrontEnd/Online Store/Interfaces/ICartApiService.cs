using ContractsLayer.OnlineStore.Shared.DTOs;

namespace Online_Store.Interfaces
{
    public interface ICartApiService
    {
        Task<bool> AddToCartAsync(clsCartItemRequest request);
        Task<List<clsCartItemResponse>> GetMyCartAsync(int userId);
        Task<bool> RemoveFromCartAsync(int itemId);

        Task<bool> UpdateCartItemQuantityAsync(int itemId, int newQuantity);

        Task<bool> EmptyCart(int userId);
    }
}