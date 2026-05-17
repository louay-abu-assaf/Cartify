using ContractsLayer.OnlineStore.Shared.DTOs;

public interface IShoppingCartService
{
    Task<bool> AddItemAsync(clsCartItemRequest request);
    Task<List<clsCartItemResponse>> GetUserCartAsync(int userId);
    Task<bool> RemoveItemAsync(clsDeleteCartItemRequest request);

    Task<bool> EmptyCartAsync(int userId);

    Task<bool> UpdateCartItemQuantityAsync(UpdateQuantityDtRequest request);
}