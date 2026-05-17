using ContractsLayer.OnlineStore.Shared.DTOs;
using Online_Store.Classes;
using Online_Store.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Online_Store.Services
{
    public class CartApiService : ICartApiService
    {
        private readonly HttpClient _httpClient;

        public CartApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("OnlineStoreApi");
        }


        public async Task<List<clsCartItemResponse>> GetMyCartAsync(int userId)
        {
            var response = await _httpClient.GetAsync($"api/Cart/MyCart/{userId}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<clsCartItemResponse>>();
            }

            return new List<clsCartItemResponse>();
        }

        // إضافة منتج للسلة
        public async Task<bool> AddToCartAsync(clsCartItemRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Cart/Add", request);
            return response.IsSuccessStatusCode;
        }

        // حذف منتج من السلة
        public async Task<bool> RemoveFromCartAsync(int itemId)
        {


            var deleteRequest = new clsDeleteCartItemRequest(ItemID: itemId, UserID: 0);

            // لإرسال Body مع Delete نستخدم طريقة الـ SendAsync
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Delete,
                RequestUri = new Uri(_httpClient.BaseAddress + $"api/Cart/Remove/{itemId}"),
                Content = JsonContent.Create(deleteRequest)
            };

            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }


        public async Task<bool> UpdateCartItemQuantityAsync(int itemId, int newQuantity)
        {
            var updateRequest = new UpdateQuantityDtRequest( itemId,AppSession.CurrentUserId ,newQuantity);
            var response = await _httpClient.PutAsJsonAsync("api/Cart/update-quantity", updateRequest);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EmptyCart(int userId)
        {
            var response = await _httpClient.DeleteAsync($"api/Cart/EmptyCart/{userId}");
            return response.IsSuccessStatusCode;
        }



    }
}
