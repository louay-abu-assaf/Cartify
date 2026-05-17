using ContractsLayer.OnlineStore.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Online_Store_Project.Model;
using System.Security.Claims;

[Authorize]
[Route("api/Cart")]
[ApiController]
public class ShoppingCartController : ControllerBase
{
    private readonly IShoppingCartService _cartService;
    private readonly IAuthorizationService _authorizationService;

    public ShoppingCartController(IShoppingCartService cartService, IAuthorizationService authorizationService)
    {
        _cartService = cartService;
        _authorizationService = authorizationService;
    }

    private int CurrentUserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

    // 1. جلب السلة
    [HttpGet("MyCart/{UserID}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetMyCart(int UserID)
    {
        var authResult = await _authorizationService.AuthorizeAsync(User, UserID, "UserOwnerOrAdmin");
        if (!authResult.Succeeded) return Forbid();

        var items = await _cartService.GetUserCartAsync(UserID);
        return Ok(items);
    }

    // 2. الإضافة للسلة (تعديل بسيط هنا أيضاً لضمان الأمان)
    [HttpPost("Add")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddToCart([FromBody] clsCartItemRequest request)
    {
        // 💡 ملاحظة مهمة: في AddItemRequest الخاص بك، هل يوجد UserID؟ 
        // إذا كان موجوداً، يجب أن تتأكد من الكتابة فوقه بالـ CurrentUserId للأمان
        // إذا لم يكن موجوداً وكنت تمرره كباراميتر منفصل، فهذا أفضل. 
        // سأفترض أنك عدلت الـ Service لتستقبل الـ Request فقط كما ذكرت في تعليقك السابق.

        // الأمان المطلق: إنشاء DTO جديد نظيف لضمان أن الـ UserID هو صاحب التوكن فعلاً
        // (إذا كان الـ DTO الخاص بك يحتوي على UserID)
        var secureRequest = new clsCartItemRequest(
            ProductID: request.ProductID,
            Quantity: request.Quantity,
            UserID: CurrentUserId // 👈 إجبار استخدام الـ ID الموثوق
        );

        var result = await _cartService.AddItemAsync(secureRequest);

        if (result)
            return Ok(new { message = "Product added to cart successfully." });

        return BadRequest(new { message = "Failed to add item to cart. Check product availability." });
    }

    // 3. الحذف من السلة (التعديل الجوهري هنا)
    [HttpDelete("Remove/{itemId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveFromCart(int itemId) // استقبلنا فقط itemId من الرابط
    {
        // 1. لا داعي لـ AuthorizeAsync هنا للـ UserOwnerOrAdmin لأننا سنستخدم CurrentUserId حصراً.
        // (إذا كان أدمن، سنسمح له بتجاوز شرط المالك في الـ DataAccess، سأشرحها لك إذا احتجتها لاحقاً)

        // 2. السيرفر هو من يقوم بإنشاء الـ DTO للأمان، ولا يأخذه من المستخدم!
        var secureDeleteRequest = new clsDeleteCartItemRequest(
            ItemID: itemId,
            UserID: CurrentUserId // 👈 الهوية مؤكدة من التوكن ولا يمكن تزويرها
        );

        // 3. نرسل الـ DTO الموثوق للـ Service
        var result = await _cartService.RemoveItemAsync(secureDeleteRequest);

        if (result)
            return Ok(new { message = "Item removed from cart." });

        return NotFound(new { message = "Item not found in your cart." });
    }

    [HttpDelete("EmptyCart/{userId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> EmptyCart(int userId)
    {
        // 1. التحقق من الصلاحية: هل المستخدم يمسح سلته الخاصة أم هو أدمن؟
        // نستخدم نفس السياسة التي استعملتها في التحديث "UserOwnerOrAdmin"
        var authResult = await _authorizationService.AuthorizeAsync(User, userId, "UserOwnerOrAdmin");

        if (!authResult.Succeeded)
        {
            return Forbid(); // منع الوصول إذا كان يحاول مسح سلة غيره
        }

        // 2. تنفيذ عملية المسح عبر السيرفس
        var result = await _cartService.EmptyCartAsync(userId);

        if (result)
        {
            return Ok(new { Message = "Cart has been cleared successfully." });
        }

        // 3. في حال حدوث خطأ غير متوقع في قاعدة البيانات
        return BadRequest("An error occurred while trying to empty the cart.");
    }



    [HttpPut("update-quantity")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateQuantity([FromBody] UpdateQuantityDtRequest request)
    {
        // 1. التحقق من الصلاحية أولاً (Authorization Check First)
        var authResult = await _authorizationService.AuthorizeAsync(User, request.UserID, "UserOwnerOrAdmin");

        if (!authResult.Succeeded)
            return Forbid(); // اطرده فوراً قبل أن يلمس قاعدة البيانات

        // 2. الآن فقط نفذ العملية (Business Logic)
        var result = await _cartService.UpdateCartItemQuantityAsync(request);

        if (result)
            return Ok(new { Message = "Quantity updated successfully" });

        // 3. إذا لم ينجح، قد يكون العنصر غير موجود
        return NotFound("Cart item not found or could not be updated.");
    }



}