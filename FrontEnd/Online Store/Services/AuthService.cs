using ContractsLayer.OnlineStore.Shared.DTOs; // مسار الـ DTOs الخاص بك
using Online_Store.Classes;
using Online_Store.Interfaces;
using System.Net.Http.Json;

namespace OnlineStore.WinForms.Services
{
    public class AuthApiService : IAuthApiService
    {
        private readonly HttpClient _httpClient;

        public AuthApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("OnlineStoreApi");
        }

        public async Task<bool> LoginAsync(string email, string password)
        {
            // نستخدم clsLoginRequest الخاص بك
            var loginRequest = new clsLoginRequest(email, password);

            var response = await _httpClient.PostAsJsonAsync("api/Auth/login", loginRequest);

            if (response.IsSuccessStatusCode)
            {
                // نقرأ النتيجة باستخدام clsLoginResponse الخاص بك
                var result = await response.Content.ReadFromJsonAsync<clsLoginResponse>();

                if (result != null && result.Success)
                {
                    // نحفظ كل البيانات في الجلسة (Session)
                    AppSession.JwtToken = result.Token;
                    AppSession.RefreshToken = result.RefreshToken;
                    AppSession.CurrentUserId = result.UserID;
                    AppSession.CurrentUserRole = result.Role;
                    // AppSession.CurrentFullName = result.FullName; // يمكنك إضافتها للـ Session لتعرض اسم المستخدم في الشاشة!

                    return true;
                }
            }
            return false;
        }

        public async Task LogoutAsync()
        {
            if (AppSession.IsLoggedIn)
            {
                // يمكنك إنشاء clsLogoutRequest في DTOs لو أحببت
                await _httpClient.PostAsJsonAsync("Auth/logout", new { RefreshToken = AppSession.RefreshToken });
                AppSession.Logout();
            }
        }
    }
}