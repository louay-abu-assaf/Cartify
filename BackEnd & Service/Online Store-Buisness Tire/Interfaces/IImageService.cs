using Microsoft.AspNetCore.Http;

namespace Online_Store_Buisness_Tire.Interfaces
{
    public interface IImageService
    {
        void DeleteImage(string? imagePath);
        Task<string> SaveImageAsync(IFormFile image);
    }
}