using ContractsLayer.OnlineStore.Shared.DTOs;
using Online_Store.Interfaces;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace OnlineStore.WinForms.Services
{
    public class ProductApiService : IProductApiService
    {
        private readonly HttpClient _httpClient;

        public ProductApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("OnlineStoreApi");
        }

        // 1. جلب المنتجات (نفس كودك مع التأكد من المسار)
        public async Task<clsPagedResult<clsProductResponse>> GetAllProductsAsync(int pageNumber, int pageSize)
        {
            try
            {
                // إرسال رقم الصفحة والحجم في الرابط
                var url = $"api/Products/All?pageNumber={pageNumber}&pageSize={pageSize}";
                var result = await _httpClient.GetFromJsonAsync<clsPagedResult<clsProductResponse>>(url);

                return result ?? new clsPagedResult<clsProductResponse>(new List<clsProductResponse>(), 0);
            }
            catch
            {
                return new clsPagedResult<clsProductResponse>(new List<clsProductResponse>(), 0);
            }
        }

        public async Task<bool> CreateProductAsync(clsProductCreateRequest product)
        {
            try
            {
                using var content = new MultipartFormDataContent();

                // 1. إضافة البيانات النصية (تأكد من مطابقة الأسماء لما ينتظره الـ API)
                content.Add(new StringContent(product.ProductName), "ProductName");
                content.Add(new StringContent(product.Price.ToString(System.Globalization.CultureInfo.InvariantCulture)), "Price");
                content.Add(new StringContent(product.Quantity.ToString()), "Quantity");

                // 2. التحقق من مسار الصورة (استخدام ImagePath بدلاً من FileName)
                if (!string.IsNullOrEmpty(product.ImagePath) && File.Exists(product.ImagePath))
                {
                    // فتح الملف كـ Stream
                    var fileStream = new FileStream(product.ImagePath, FileMode.Open, FileAccess.Read);
                    var fileContent = new StreamContent(fileStream);

                    // تحديد نوع المحتوى بناءً على اللاحقة
                    string extension = Path.GetExtension(product.ImagePath).ToLower();
                    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(extension == ".png" ? "image/png" : "image/jpeg");

                    // ملاحظة: "ImageFile" يجب أن يطابق اسم الخاصية في الـ DTO الخاص بالـ API
                    content.Add(fileContent, "ImageFile", Path.GetFileName(product.ImagePath));
                }

                // 3. إرسال الطلب إلى السيرفر
                var response = await _httpClient.PostAsync("api/Products/Add", content);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ للمساعدة في التصحيح مستقبلاً
                Console.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }



        // 3. تحديث منتج (إضافة الـ ProductID داخل الـ Form ليتخطى فحص الـ Mismatch)
        public async Task<bool> UpdateProductAsync(clsProductUpdateRequest updatedProduct)
        {
            try
            {
                using var content = new MultipartFormDataContent();

                // إضافة الحقول النصية والرقمية
                content.Add(new StringContent(updatedProduct.ProductID.ToString()), "ProductID");
                content.Add(new StringContent(updatedProduct.ProductName), "ProductName");
                content.Add(new StringContent(updatedProduct.Price.ToString()), "Price");
                content.Add(new StringContent(updatedProduct.Quantity.ToString()), "Quantity");

                // التعامل مع الصورة
                if (!string.IsNullOrEmpty(updatedProduct.ImagePath))
                {
                    // قراءة الصورة من المسار وتحويلها إلى مصفوفة بايتات
                    byte[] imageBytes = System.IO.File.ReadAllBytes(updatedProduct.ImagePath);
                    var imageContent = new ByteArrayContent(imageBytes);

                    // تحديد نوع المحتوى كصورة (يفضل تحديد النوع بدقة مثل image/jpeg)
                    imageContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");

                    // إضافتها للمحتوى بنفس الاسم الذي يتوقعه الـ API
                    content.Add(imageContent, "ImageFile", System.IO.Path.GetFileName(updatedProduct.ImagePath));
                }

                // إرسال طلب PUT إلى الـ API لتحديث المنتج بناءً على معرفه
                var response = await _httpClient.PutAsync($"api/Products/Update/{updatedProduct.ProductID}", content);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                // يمكنك طباعة الخطأ هنا للتشخيص أثناء التطوير
                // Console.WriteLine(ex.Message);
                return false;
            }
        }

        // 4. الحذف
        public async Task<bool> DeleteProductAsync(int productId)
        {
            var response = await _httpClient.DeleteAsync($"api/Products/Delete/{productId}");
            return response.IsSuccessStatusCode;
        }

        // 5. البحث بالـ ID
        public async Task<clsProductResponse?> GetProductByIdAsync(int productId)
        {
            try { return await _httpClient.GetFromJsonAsync<clsProductResponse>($"api/Products/FindById/{productId}"); }
            catch { return null; }
        }

        // 6. البحث بالاسم
        public async Task<clsProductResponse?> GetProductByNameAsync(string productName)
        {
            try { return await _httpClient.GetFromJsonAsync<clsProductResponse>($"api/Products/FindByName/{productName}"); }
            catch { return null; }
        }

        // 7. تحديث المخزون فقط (PATCH)
        public async Task<bool> UpdateStockAsync(int productId, int newQuantity)
        {
            try
            {
                var response = await _httpClient.PatchAsJsonAsync($"api/Products/UpdateStock/{productId}", newQuantity);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        public async Task<List<clsProductResponse>> SearchProductsAsync(clsProductSearchRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/Products/Search", request);
                if (response.IsSuccessStatusCode)
                {
                    // في كود الواجهة (SearchProductsAsync)
                    var resultsList = await response.Content.ReadFromJsonAsync<List<clsProductResponse>>();
                    return resultsList ?? new List<clsProductResponse>();
                }
                return new List<clsProductResponse>();

            }
            catch
            {
                return new List<clsProductResponse>();
            }
        }



    }
}