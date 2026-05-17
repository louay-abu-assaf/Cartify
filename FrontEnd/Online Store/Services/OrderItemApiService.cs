using ContractsLayer.OnlineStore.Shared.DTOs;
using Online_Store.Interfaces;
using Online_Store_DataAccess_Tire.DTOs;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Online_Store.Services
{
    public class OrderItemApiService : IOrderItemApiService
    {
        private readonly HttpClient _httpClient;

        public OrderItemApiService(IHttpClientFactory httpClientFactory)
        {
            // استخدام نفس العميل المسمى لضمان توحيد الإعدادات مثل BaseAddress
            _httpClient = httpClientFactory.CreateClient("OnlineStoreApi"); 
        }

        // 1. جلب المنتجات الأكثر مبيعاً
        public async Task<List<clsOrderItemResponse>> GetTopSellingProductsAsync(int topN, DateTime startDate, DateTime endDate)
        {
            // تنسيق التاريخ ليتوافق مع الـ API
            string start = startDate.ToString("O");
            string end = endDate.ToString("O");

            var response = await _httpClient.GetAsync($"api/OrderItems/TopSelling?TopN={topN}&StartDate={start}&EndDate={end}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<clsOrderItemResponse>>();
            }
            return new List<clsOrderItemResponse>();
        }

        // 2. جلب جميع عناصر طلب معين بواسطة OrderID
        public async Task<List<clsOrderItemResponse>> GetOrderItemsByOrderIdAsync(int orderId)
        {
            var response = await _httpClient.GetAsync($"api/OrderItems/ByOrderID/{orderId}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<clsOrderItemResponse>>();
            }
            return new List<clsOrderItemResponse>();
        }

        // 3. جلب عنصر طلب معين بواسطة معرفه الخاص
        public async Task<clsOrderItemResponse> GetOrderItemByIdAsync(int orderItemId)
        {
            var response = await _httpClient.GetAsync($"api/OrderItems/{orderItemId}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<clsOrderItemResponse>();
            }
            return null;
        }

        // 4. إضافة عنصر جديد للطلب
        public async Task<int> AddOrderItemAsync(InsertOrderItemRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/OrderItems/Add", request);

            if (response.IsSuccessStatusCode)
            {
                // الـ Controller يرجع كائن يحتوي على الـ OrderItemID الجديد
                var result = await response.Content.ReadFromJsonAsync<dynamic>();
                return (int)result?.orderItemId;
            }
            return -1;
        }

        // 5. تحديث عنصر موجود
        public async Task<bool> UpdateOrderItemAsync(UpdateOrderItemRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync("api/OrderItems/Update", request);
            return response.IsSuccessStatusCode;
        }

        // 6. حذف عنصر من الطلب
        public async Task<bool> DeleteOrderItemAsync(int orderItemId)
        {
            var response = await _httpClient.DeleteAsync($"api/OrderItems/Delete/{orderItemId}");
            return response.IsSuccessStatusCode;
        }
    }
}