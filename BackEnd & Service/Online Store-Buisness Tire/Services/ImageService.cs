using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Online_Store_Buisness_Tire.Interfaces;

namespace Online_Store_Buisness_Tire.Services;

public class ImageService : IImageService
{
    private const string FolderName = "Online_Store_Images";
    private readonly string _imagesFolder;

    public ImageService(IWebHostEnvironment environment)
    {
        // 1. نأخذ م��ار الـ wwwroot، وإذا كان null (غير موجود)، نصنعه نحن من مسار المشروع الأساسي
        string webRootPath = environment.WebRootPath;

        if (string.IsNullOrWhiteSpace(webRootPath))
        {
            webRootPath = Path.Combine(environment.ContentRootPath, "wwwroot");
        }

        // 2. الآن ندمج المسار الآمن مع مجلد الصور الخاص بنا
        _imagesFolder = Path.Combine(webRootPath, FolderName);

        // 3. إنشاء المجلدات إذا لم تكن موجودة (سينشئ wwwroot و Online_Store_Images معاً)
        if (!Directory.Exists(_imagesFolder))
        {
            Directory.CreateDirectory(_imagesFolder);
        }
    }

    public async Task<string?> SaveImageAsync(IFormFile? image)
    {
        // 1. إذا لم يرفع المستخدم صورة، نرجع null بهدوء (المنتج بدون صورة)
        if (image == null || image.Length == 0)
            return null;

        // 2. التحقق من الحجم والامتداد
        ValidateImage(image);

        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        var newFileName = $"{Guid.NewGuid()}{extension}";

        var fullPath = Path.Combine(_imagesFolder, newFileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await image.CopyToAsync(stream);

        // 3. إضافة ( / ) في البداية ليكون الرابط جاهزاً للويب
        return $"/{FolderName}/{newFileName}";
    }

    public void DeleteImage(string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath)) return;

        try
        {
            // الحل الآمن: استخراج اسم الملف فقط (مثال: 1234-5678.jpg)
            var fileName = Path.GetFileName(imagePath);

            // دمجه مع مجلد الصور الثابت
            var fullPath = Path.Combine(_imagesFolder, fileName);

            // الحذف بكل أمان
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
        catch (Exception ex)
        {
            // يفضل طباعة الخطأ في الكونسول حتى لا ينهار النظام لو فشل الحذف
            Console.WriteLine($"Error deleting image: {ex.Message}");
        }
    }

    // ─────────────────────────────────────────────────────────────
    // Validation
    // ─────────────────────────────────────────────────────────────
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    private static void ValidateImage(IFormFile image)
    {
        if (image.Length > MaxFileSizeBytes)
            throw new ArgumentException("Image size must be less than 5 MB.");

        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            throw new ArgumentException($"Only {string.Join(", ", AllowedExtensions)} files are allowed.");
    }
}