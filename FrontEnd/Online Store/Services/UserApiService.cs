using ContractsLayer.OnlineStore.Shared.DTOs;
using Online_Store.Interfaces;
using Online_Store___Contracts_Layer.Models;
using System.Net.Http.Json;

namespace OnlineStore.WinForms.Services
{
    public class UserApiService : IUserApiService
    {
        private readonly HttpClient _httpClient;

        public UserApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("OnlineStoreApi");
        }

        // 1. جلب كل المستخدمين
        public async Task<List<clsUserResponse>> GetAllUsersAsync(int pageNumber = 1, int pageSize = 10)
        {
            var response = await _httpClient.GetAsync($"api/User/All?pageNumber={pageNumber}&pageSize={pageSize}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<clsUserResponse>>() ?? new List<clsUserResponse>();
            }
            return new List<clsUserResponse>();
        }

        // 2. جلب مستخدم بالـ ID (يرجع clsUserModel كما صممتها أنت)
        public async Task<clsUserModel> GetUserByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/User/{id}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<clsUserModel>();
            }
            return null;
        }

        // 3. جلب مستخدم بالإيميل
        public async Task<clsUserModel> GetUserByEmailAsync(string email)
        {
            var response = await _httpClient.GetAsync($"api/User/ByEmail/{email}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<clsUserModel>();
            }
            return null;
        }

        // 4. تسجيل زبون جديد
        public async Task<int> RegisterCustomerAsync(clsUserRegisterRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/User/Register", request);
            if (response.IsSuccessStatusCode)
            {
                return 1; // نجاح
            }
            return -1; // فشل
        }

        // 5. إضافة مستخدم بواسطة الآدمن
        public async Task<int> CreateUserByAdminAsync(clsAdminCreateUserRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/User/Admin/Add", request);
            if (response.IsSuccessStatusCode)
            {
                return 1; // نجاح
            }
            return -1; // فشل
        }

        // 6. تحديث ملف الزبون
        public async Task<bool> UpdateUserProfileAsync(int id, clsUserProfileUpdateRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/User/{id}/Profile", request);
            return response.IsSuccessStatusCode;
        }

        // 7. تحديث مستخدم بواسطة الآدمن
        public async Task<bool> UpdateUserByAdminAsync(int id, clsAdminUserUpdateRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/User/Admin/Update/{id}", request);
            return response.IsSuccessStatusCode;
        }

        // 8. تحديث كلمة المرور (استخدمنا PatchAsJsonAsync لأنك في الباك-إند تستخدم HttpPatch)
        public async Task<bool> UpdateUserPasswordAsync(int userId, string newPassword)
        {
            var response = await _httpClient.PatchAsJsonAsync($"api/User/UpdatePassword/{userId}", newPassword);
            return response.IsSuccessStatusCode;
        }

        // 9. حذف مستخدم
        public async Task<bool> DeleteUserAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/User/Delete/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}