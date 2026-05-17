using ContractsLayer.OnlineStore.Shared.DTOs;

public class ShoppingCartService : IShoppingCartService
{
    private readonly IShoppingCartData shoppingCart;

    public ShoppingCartService(IShoppingCartData shoppingCart)
    {
        this.shoppingCart = shoppingCart;
    }

    public async Task<bool> AddItemAsync(clsCartItemRequest request)
    {
        // هنا يمكن إضافة Business Logic (مثلاً: التأكد من توفر الكمية في المخزن قبل الإضافة)
        return await shoppingCart.AddToCart(request);
    }

    public async Task<List<clsCartItemResponse>> GetUserCartAsync(int userId)
    {
        return await shoppingCart.GetCartItems(userId);
    }

    public async Task<bool> RemoveItemAsync(clsDeleteCartItemRequest request)
    {
        // كود حذف عنصر من السلة
        return await shoppingCart.DeleteCartItem(request);
    }

    public async Task<bool> EmptyCartAsync(int userId)
    {
        // كود إفراغ السلة
        return await shoppingCart.EmptyCartItem(userId);
    }

    public async Task<bool> UpdateCartItemQuantityAsync(UpdateQuantityDtRequest request)
    {
        // كود تحديث كمية عنصر في السلة
        return await shoppingCart.UpdateCartItemQuantity(request);
    }
}