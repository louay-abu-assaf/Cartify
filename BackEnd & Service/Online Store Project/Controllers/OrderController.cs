using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Online_Store_Buisness_Tire.Services;
using Online_Store_Project.Model;
using  ContractsLayer.OnlineStore.Shared.DTOs;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Online_Store_Project.Controllers
{
    [Route("api/Orders")] 
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // -----------------------------------------------------------------------

        [Authorize(Roles = "Admin")]
        [HttpGet("All", Name = "GetAllOrders")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllOrdersAsync([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var orders = await _orderService.GetAllOrdersAsync(pageNumber, pageSize);
            if (orders == null || !orders.Any())
            {
                return NotFound(new { message = "No orders found." });
            }
            return Ok(orders);
        }

        // ------------------------------------------------------------------------

        [Authorize(Roles = "Admin,User")]
        [HttpGet("{orderId}", Name = "GetOrderById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrderByIdAsync(int orderId, [FromServices] IAuthorizationService authorizationService)
        {

            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order == null)
            {
                return NotFound(new { message = $"Order with ID {orderId} not found." });
            }

            var authResult = await authorizationService.AuthorizeAsync(User, order.UserID, "UserOwnerOrAdmin");
            if (!authResult.Succeeded)
            {
                return Forbid();
            }

            return Ok(order);
        }

        // -----------------------------------------------------------------------


        [Authorize(Roles = "Admin,User")]

        [HttpDelete("Delete/{orderId}", Name = "DeleteOrder")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteOrderAsync(int orderId)
        {
            var result = await _orderService.DeleteOrderAsync(orderId);
            if (!result)
            {
                return NotFound(new { message = $"Order with ID {orderId} not found or could not be deleted." });
            }
            return Ok(new { message = "Order deleted successfully." }); // إرجاع رسالة واضحة أفضل من إرجاع true/false
        }

        // -----------------------------------------------------------------------


        [Authorize(Roles = "Admin,User")]
        [HttpPost("Add", Name = "AddOrder")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddOrderAsync([FromBody] clsOrderCreateRequest requestWithoutUser)
        {
            // 1. استخراج هوية المستخدم من التوكن بأمان
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int realUserId))
            {
                return Unauthorized(new { message = "Invalid token claims." });
            }

            // 2. إرسال الهوية والبيانات لطبقة البزنس
            int newOrderId = await _orderService.AddOrderAsync(realUserId, requestWithoutUser);

            if (newOrderId > 0)
            {
                return CreatedAtAction("GetOrderById", new { orderId = newOrderId }, new { message = "Order added successfully.", orderId = newOrderId });
            }
            return BadRequest(new { message = "Failed to add order." });
        }

        // -----------------------------------------------------------------------

        [Authorize(Roles = "Admin,User")]

        [HttpPut("Update", Name = "UpdateOrder")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateOrderAsync([FromBody] clsOrderUpdateRequest orderRequest)
        {
            try
            {
                bool isUpdated = await _orderService.UpdateOrderAsync(orderRequest);
                if (isUpdated)
                {
                    return Ok(new { message = "Order updated successfully." });
                }
                return NotFound(new { message = $"Order with ID {orderRequest.OrderID} not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // -----------------------------------------------------------------------

        [Authorize(Roles = "Admin")]

        [HttpGet("ByDateRange", Name = "GetOrdersByDateRange")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrdersByDateRangeAsync([FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] string Priority, [FromQuery] int PageNumber = 1, [FromQuery] int PageSize = 20 )
        {
            var orders = await _orderService.GetOrdersByDateRangeAsync(startDate, endDate, Priority, PageNumber, PageSize);
            if (orders == null || !orders.Any())
            {
                return NotFound(new { message = "No orders found for the specified date range and priority." });
            }
            return Ok(orders);
        }

        // -----------------------------------------------------------------------

        [Authorize(Roles = "Admin,User")]
        [HttpGet("User/{userId}", Name = "GetOrdersByUserID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrdersByUserIDAsync([FromServices] IAuthorizationService authorizationService, int userId, [FromQuery] int PageNumber = 1, [FromQuery] int PageSize = 20)
        {
            var authResult = await authorizationService.AuthorizeAsync(User, userId, "UserOwnerOrAdmin");
            if (!authResult.Succeeded)
            {
                return Forbid();
            }

            var orders = await _orderService.GetOrdersByUserIDAsync(userId, PageNumber, PageSize);
            if (orders == null || !orders.Any())
            {
                return NotFound(new { message = $"No orders found for user ID {userId}." });
            }

            return Ok(orders);
        }

        // -----------------------------------------------------------------------

        [Authorize(Roles = "Admin")]
        [HttpGet("PendingShipments", Name = "GetPendingShipments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPendingShipmentAsync()
        {
            var orders = await _orderService.GetPendingShipmentAsync();
            if (orders == null || !orders.Any())
            {
                return NotFound(new { message = "No pending shipments found." });
            }
            return Ok(orders);
        }

        // -----------------------------------------------------------------------

        [Authorize(Roles = "Admin")]
        [HttpGet("SalesSummary", Name = "GetSalesSummary")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<IActionResult> GetSalesSummaryAsync([FromQuery] DateTime StartDate, [FromQuery] DateTime EndDate)
        {
            var summary = await _orderService.GetSalesSummaryAsync(StartDate, EndDate);
            if (summary == null)
            {
                return NotFound(new { message = "No sales summary found for the specified date range." });
            }
            return Ok(summary);
        }


        [Authorize(Roles = "Admin")] 
        [HttpPatch("MarkAsShipped/{orderId}", Name = "MarkOrderAsShipped")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> MarkOrderAsShipped(int orderId)
        {
            bool isSuccess = await _orderService.MarkOrderAsShippedAsync(orderId);

            if (isSuccess)
            {
                return Ok(new { message = $"Order #{orderId} has been successfully marked as shipped." });
            }

            return BadRequest(new { message = $"Failed to ship Order #{orderId}. It might not exist or is already shipped." });
        }
    }
}