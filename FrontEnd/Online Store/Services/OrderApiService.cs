using ContractsLayer.OnlineStore.Shared.DTOs;
using Online_Store.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Online_Store.Services
{
    public class OrderApiService : IOrderApiService
    {
        private readonly HttpClient _httpClient;

        public OrderApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("OnlineStoreApi");
        }


        public async Task<List<clsOrderResponse>> GetAllOrdersAsync(int pageNumber = 1, int pageSize = 20)
        {
            try
            {
                // 1. بناء الرابط مع بارامترات الصفحة
                var url = $"api/Orders/All?pageNumber={pageNumber}&pageSize={pageSize}";

                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<List<clsOrderResponse>>();
                    return result ?? new List<clsOrderResponse>();
                }

                return new List<clsOrderResponse>();
            }
            catch (Exception)
            {
                return new List<clsOrderResponse>();
            }
        }

        public async Task<clsOrderResponse> GetOrderByIdAsync(int orderId)
        {
            var response = await _httpClient.GetAsync($"api/Orders/{orderId}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<clsOrderResponse>();
            }
            return null;
        }


        public async Task<bool> DeleteOrderAsync(int OrderId)
        {
            var response = await _httpClient.DeleteAsync($"api/Orders/Delete/{OrderId}");
            return response.IsSuccessStatusCode;
        }


        public async Task<int> AddOrderAsync(clsOrderCreateRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Orders/Add", request);
            if (response.IsSuccessStatusCode)
            {
                var createdOrder = await response.Content.ReadFromJsonAsync<clsOrderResponse>();
                return createdOrder?.OrderID ?? -1;
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception(errorContent);
            
        }

        public async Task<bool> UpdateOrderAsync(clsOrderUpdateRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Orders/Update", request);
            return response.IsSuccessStatusCode;

        }

        public async Task<List<clsOrderResponse>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var response = await _httpClient.GetAsync($"api/Orders/ByDateRange?start={startDate:O}&end={endDate:O}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<clsOrderResponse>>();
            }
            return new List<clsOrderResponse>();
        }


        public async Task<List<clsOrderResponse>> GetOrdersByUserIdAsync(int userId)
        {
            var response = await _httpClient.GetAsync($"api/Orders/User/{userId}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<clsOrderResponse>>();
            }
            return new List<clsOrderResponse>();

        }

        public async Task<List<clsOrderResponse>> GetPendingShipmentAsync()
        {
            var response = await _httpClient.GetAsync($"api/Orders/PendingShipments");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<clsOrderResponse>>();
            }
            return new List<clsOrderResponse>();

        }


        public async Task<clsSalesSummaryResponse> GetSalesSummaryAsync()
        {
            var response = await _httpClient.GetAsync($"api/Orders/SalesSummary");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<clsSalesSummaryResponse>();
            }
            return null;
        }


        public async Task<bool> MarkOrderAsShippedAsync(int orderId)
        {
            var response = await _httpClient.PatchAsync($"api/Orders/MarkAsShipped/{orderId}", null);
            return response.IsSuccessStatusCode;
        }


    }
}
