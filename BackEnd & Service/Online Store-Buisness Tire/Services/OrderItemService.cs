using Online_Store_Buisness_Tire.Interfaces;
using Online_Store_DataAccess_Tire.DTOs;
using  ContractsLayer.OnlineStore.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Online_Store_Buisness_Tire.Services
{
    public class OrderItemService : IOrderItemService
    {
        readonly private IOrderItemData _orderItemData;

        public OrderItemService(IOrderItemData orderItemData)
        {
            _orderItemData = orderItemData;
        }
        public async Task<List<clsTopProductResponse>> GetTopSellingProducts(int TopN, DateTime StartDate, DateTime EndDate)
        {
            return await _orderItemData.GetTopSellingProducts(TopN, StartDate, EndDate);
        }

        public async Task<List<clsOrderItemResponse>> GetByOrderID(int OrderID)
        {
            return await _orderItemData.GetByOrderID(OrderID);
        }

        public async Task<clsOrderItemResponse?> GetByID(int OrderItemID)
        {
            return await _orderItemData.GetByID(OrderItemID);
        }

        public async Task<int> AddOrderItemAsync(InsertOrderItemRequest request)
        {
            return await _orderItemData.InsertAsync(request);
        }

        public async Task<bool> UpdateOrderItemAsync(UpdateOrderItemRequest request)
        {
            return await _orderItemData.UpdateAsync(request);
        }

        public async Task<bool> DeleteAsync(int OrderItemID)
        {
            return await _orderItemData.DeleteAsync(OrderItemID);
        }

    }
}
