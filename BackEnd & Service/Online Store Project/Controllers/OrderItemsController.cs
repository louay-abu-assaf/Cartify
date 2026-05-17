using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Online_Store_Buisness_Tire.Interfaces;
using Online_Store_Buisness_Tire.Services;
using Online_Store_DataAccess_Tire.DTOs;
using Online_Store_Project.Model;

namespace Online_Store_Project.Controllers
{
    [Route("api/OrderItems")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        // 1. عدلنا الاسم ليكون Service بدلاً من Data
        private readonly IOrderItemService _orderItemService;

        public OrderItemsController(IOrderItemService orderItemService)
        {
            _orderItemService = orderItemService;
        }

        // -------------------------------------------------------------------------

        [Authorize(Roles = "Admin")]
        // 2. تعديل اسم الرابط ليعبر عن الوظيفة الحقيقية
        [HttpGet("TopSelling", Name = "GetTopSellingProducts")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTopSellingProducts(int TopN, DateTime StartDate, DateTime EndDate)
        {
            if (EndDate.TimeOfDay == TimeSpan.Zero)
            {
                EndDate = EndDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
            }

            var topProducts = await _orderItemService.GetTopSellingProducts(TopN, StartDate, EndDate);
            if (topProducts == null || topProducts.Count == 0)
            {
                return NotFound("No top selling products found."); // 3. استخدام NotFound
            }
            return Ok(topProducts);
        }



        [Authorize(Roles = "Admin,User")]
        [HttpGet("ByOrderID/{OrderID}", Name = "GetByOrderID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByOrderID(
      int OrderID,
      [FromServices] IAuthorizationService authorizationService,
      [FromServices] IOrderService orderService) 
        {
            // 1. نجلب الطلب الأصلي أولاً لنعرف من هو صاحبه
            var order = await orderService.GetOrderByIdAsync(OrderID);
            if (order == null)
            {
                return NotFound(new { message = $"Order with ID {OrderID} not found." });
            }

            // 2. السحر هنا: نمرر (order.UserID) لحارس الأمان بدلاً من (OrderID)!
            // استخدمنا اسم البوليسي كنص "UserOwnerOrAdmin" لكي يطابق Program.cs
            var authResult = await authorizationService.AuthorizeAsync(User, order.UserID, "UserOwnerOrAdmin");

            if (!authResult.Succeeded)
            {
                return Forbid(); // ليس طلبك، لا يمكنك رؤية محتوياته!
            }

            // 3. بعد أن نجح الفحص وتأكدنا أنه صاحب الطلب (أو أدمن)، نجلب العناصر
            var items = await _orderItemService.GetByOrderID(OrderID);

            if (items == null || !items.Any())
            {
                // يفضل إرجاع مصفوفة فارغة 200 OK بدلاً من 404 إذا كان الطلب موجوداً ولكن فارغاً
                return Ok(items);
            }

            return Ok(items);
        }


        // -----------------------------------------------------------------------------------------------


        [Authorize(Roles = "Admin,User")]
        [HttpGet("{OrderItemID}", Name = "GetByID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByID(
            int OrderItemID,
            [FromServices] IAuthorizationService authorizationService,
            [FromServices] IOrderService orderService)
        {
            // 1. نجلب عنصر الطلب أولاً (الحفيد)
            var item = await _orderItemService.GetByID(OrderItemID);
            if (item == null)
            {
                return NotFound(new { message = $"No item found with ID {OrderItemID}." });
            }

            // 2. السحر هنا: الآن أصبحنا نملك item.OrderID بفضل التعديل الذي قمت به!
            // نجلب الطلب الأساسي (الأب) باستخدام هذا الـ OrderID
            var order = await orderService.GetOrderByIdAsync(item.OrderID);
            if (order == null)
            {
                return NotFound(new { message = "Parent order not found." });
            }

            // 3. نرسل رقم صاحب الطلب (الجد) لحارس الأمان!
            var authResult = await authorizationService.AuthorizeAsync(User, order.UserID, "UserOwnerOrAdmin");

            if (!authResult.Succeeded)
            {
                return Forbid(); // طرد فوري (403)!
            }

            // 4. عرض البيانات
            return Ok(item);
        }




        [Authorize(Roles = "Admin,User")]
        [HttpPost("Add", Name = "AddOrderItem")]
        [ProducesResponseType(StatusCodes.Status201Created)] // في الإضافة نستخدم 201
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddOrderItemAsync(InsertOrderItemRequest request, [FromServices] IAuthorizationService authorizationHandler ,[FromServices] IOrderService orderService)
        {
            var order = await orderService.GetOrderByIdAsync(request.OrderID);

            if (order == null)
            {
                return NotFound(new { message = $"Order with ID {request.OrderID} not found." });
            }

            var authResult = await authorizationHandler.AuthorizeAsync(User, order.UserID, "UserOwnerOrAdmin");

            if (!authResult.Succeeded)
            {
                return Forbid(); // طرد فوري (403)!
            }

            int newOrderItemId = await _orderItemService.AddOrderItemAsync(request);
            if (newOrderItemId > 0)
            {
                // 4. تم إصلاح المشكلة هنا: كتابة OrderItemID بدلاً من id لتطابق ميثود GetByID
                return CreatedAtAction(nameof(GetByID), new { OrderItemID = newOrderItemId }, new { message = "Order item added successfully.", OrderItemID = newOrderItemId });
            }
            return BadRequest(new { message = "Failed to add order item." });
        }





        [Authorize(Roles = "Admin,User")]
        [HttpPut("Update", Name = "UpdateOrderItem")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // أضفناها للتوثيق
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateOrderItemAsync(
            UpdateOrderItemRequest request,
            [FromServices] IAuthorizationService authorizationHandler,
            [FromServices] IOrderService orderService)
        {
            // 1. نجلب العنصر المراد تعديله لنتأكد أنه موجود ونعرف رقم الطلب الخاص به
            var existingItem = await _orderItemService.GetByID(request.OrderItemID);
            if (existingItem == null)
            {
                return NotFound(new { message = $"Order item with ID {request.OrderItemID} not found." });
            }

            // 2. نجلب الطلب الأصلي لنعرف من صاحبه
            var order = await orderService.GetOrderByIdAsync(existingItem.OrderID);
            if (order == null)
            {
                return NotFound(new { message = "Parent order not found." });
            }

            // 3. فحص الصلاحية (هل هو صاحب الطلب؟)
            var authResult = await authorizationHandler.AuthorizeAsync(User, order.UserID, "UserOwnerOrAdmin");
            if (!authResult.Succeeded)
            {
                return Forbid(); // طرد فوري إذا كان يحاول تعديل سلة شخص آخر!
            }

            // 4. التعديل الفعلي بعد نجاح الفحص
            bool isUpdated = await _orderItemService.UpdateOrderItemAsync(request);
            if (isUpdated)
            {
                return Ok(new { message = "Order item updated successfully." });
            }
            return BadRequest(new { message = "Failed to update order item." });
        }

        // --------------------------------------------------------------------------------------

        [Authorize(Roles = "Admin,User")]
        [HttpDelete("Delete/{OrderItemID}", Name = "DeleteOrderItem")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteAsync(
            int OrderItemID,
            [FromServices] IAuthorizationService authorizationHandler,
            [FromServices] IOrderService orderService)
        {
            // 1. نجلب العنصر المراد حذفه لنتأكد أنه موجود ونعرف رقم الطلب
            var existingItem = await _orderItemService.GetByID(OrderItemID);
            if (existingItem == null)
            {
                return NotFound(new { message = $"Order item with ID {OrderItemID} not found." });
            }

            // 2. نجلب الطلب الأصلي
            var order = await orderService.GetOrderByIdAsync(existingItem.OrderID);
            if (order == null)
            {
                return NotFound(new { message = "Parent order not found." });
            }

            // 3. فحص الصلاحية
            var authResult = await authorizationHandler.AuthorizeAsync(User, order.UserID, "UserOwnerOrAdmin");
            if (!authResult.Succeeded)
            {
                return Forbid(); // طرد فوري إذا كان يحاول حذف منتج من سلة شخص آخر!
            }

            // 4. الحذف الفعلي بعد الأمان
            bool isDeleted = await _orderItemService.DeleteAsync(OrderItemID);
            if (isDeleted)
            {
                return Ok(new { message = "Order item deleted successfully." });
            }
            return BadRequest(new { message = "Failed to delete order item." });
        }



    }
}