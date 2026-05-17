using Online_Store_DataAccess_Tire.Interface;
using  ContractsLayer.OnlineStore.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Online_Store_Buisness_Tire.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderData _orderData;

        public OrderService(IOrderData orderData)
        {
            _orderData = orderData;
        }

        public async Task<int> AddOrderAsync(int UserID,clsOrderCreateRequest orderRequest)
        {
            return await _orderData.InsertOrderAsync(UserID, orderRequest);
        }
        public async Task<bool> UpdateOrderAsync(clsOrderUpdateRequest orderRequest)
        {
            return await _orderData.UpdateOrderAsync(orderRequest);
        }

        public async Task<clsOrderResponse?> GetOrderByIdAsync(int orderId)
        {
            return await _orderData.GetOrderByIdAsync(orderId);
        }

        public async Task<List<clsOrderResponse>> GetAllOrdersAsync(int pageNumber, int pageSize)
        {
            return await _orderData.GetAllOrdersAsync(pageNumber, pageSize);
        }

        public async Task<bool> DeleteOrderAsync(int orderId)
        {
            return await _orderData.DeleteOrderAsync(orderId);
        }

        public async Task<List<clsOrderResponse>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate, string Priority, int PageNumber, int PageSize)
        {
            return await _orderData.GetOrdersByDateRangeAsync(startDate, endDate, Priority, PageNumber, PageSize);
        }

        public async Task<List<clsOrderResponse>> GetOrdersByUserIDAsync(int userId, int PageNumber, int PageSize)
        {
            return await _orderData.GetOrdersByUserIDAsync(userId, PageNumber, PageSize);
        }

        public async Task<List<clsOrderResponse>> GetPendingShipmentAsync()
        {
            return await _orderData.GetPendingShipmentAsync();
        }

        public async Task<clsSalesSummaryResponse?> GetSalesSummaryAsync(DateTime StartDate, DateTime EndDate)
        {
            return await _orderData.GetSalesSummaryAsync(StartDate, EndDate);
        }
        public async Task<List<clsOrderResponse>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate, int PageNumber, int PageSize)
        {
            return await _orderData.GetOrdersByDateRangeAsync(startDate, endDate, "All", PageNumber, PageSize);
        }

        public async Task<List<clsOrderResponse>> GetOrdersByPriorityAsync(string Priority, int PageNumber, int PageSize)
        {
            return await _orderData.GetOrdersByDateRangeAsync(DateTime.MinValue, DateTime.MaxValue, Priority, PageNumber, PageSize);
        }
        public async Task<bool> MarkOrderAsShippedAsync(int orderId)
        {
            // يمكنك لاحقاً إضافة لوجيك هنا، مثلاً: التأكد من حالة الطلب قبل إرساله للـ DAL
            return await _orderData.MarkOrderAsShippedAsync(orderId);
        }

    }
}
