using ContractsLayer.OnlineStore.Shared.DTOs;

public interface IShoppingCartData
{
    Task<bool> AddToCart(clsCartItemRequest request);
    Task<List<clsCartItemResponse>> GetCartItems(int userId);
    Task<bool> DeleteCartItem(clsDeleteCartItemRequest request);

    Task <bool> EmptyCartItem(int UserID);
    Task<bool> UpdateCartItemQuantity(UpdateQuantityDtRequest request);
}