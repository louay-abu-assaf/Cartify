using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Windows.Forms;
using System;
using Online_Store.Classes;

namespace Online_Store.Handlers
{
    public class JwtAuthHandler : DelegatingHandler
    {
        private readonly IConfiguration _configuration;

        // نحقن الإعدادات لنجلب رابط الـ API
        public JwtAuthHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            try
            {
                // 1. إضافة التوكن الحالي للطلب
                if (AppSession.IsLoggedIn)
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AppSession.JwtToken);
                }

                // 2. محاولة إرسال الطلب (هنا قد يضرب الخطأ إذا كان السيرفر مطفأ)
                var response = await base.SendAsync(request, cancellationToken);

                // 3. معالجة الـ Unauthorized (401)
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && AppSession.IsLoggedIn)
                {
                    bool isRefreshed = await RefreshTokenSilentlyAsync();

                    if (isRefreshed)
                    {
                        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AppSession.JwtToken);
                        // إعادة المحاولة بعد التجديد
                        response = await base.SendAsync(request, cancellationToken);
                    }
                    else
                    {
                        AppSession.Logout();
                        MessageBox.Show("time out for session.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Application.Restart();
                    }
                }

                return response;
            }
            catch (HttpRequestException)
            {

                MessageBox.Show("Unable to connect to the server! Please ensure the API is running or check your network connection.",
                                "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // نعيد استجابة وهمية (Internal Server Error) لكي لا ينهار التطبيق في الطبقات الأعلى
                return new HttpResponseMessage(System.Net.HttpStatusCode.ServiceUnavailable);
            }
            catch (Exception ex)
            {
                // لأي خطأ غير متوقع آخر
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError);
            }
        }

        private async Task<bool> RefreshTokenSilentlyAsync()
        {
            try
            {
                // ننشئ HttpClient جديد ومستقل (لكي لا يدخل في حلقة مفرغة مع هذا الحارس)
                using var client = new HttpClient();
                client.BaseAddress = new Uri(_configuration["ApiSettings:BaseUrl"]);

                var requestBody = new { RefreshToken = AppSession.RefreshToken };

                // نكلم الـ Endpoint الخاص بالتجديد في الـ API تبعك
                var response = await client.PostAsJsonAsync("api/Auth/refresh", requestBody);

                if (response.IsSuccessStatusCode)
                {
                    // نقرأ التوكنات الجديدة التي أرجعها الـ API
                    var result = await response.Content.ReadFromJsonAsync<RefreshResponseDto>();

                    if (result != null && !string.IsNullOrEmpty(result.Token))
                    {
                        // نحدث الجلسة بالتوكنات الجديدة!
                        AppSession.JwtToken = result.Token;
                        AppSession.RefreshToken = result.RefreshToken;
                        return true;
                    }
                }
            }
            catch
            {
            }

            return false;
        }
    }


    
    // كلاس مساعد لقراءة النتيجة من دالة Refresh
    public class RefreshResponseDto
    {
        public string Message { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
    }
}