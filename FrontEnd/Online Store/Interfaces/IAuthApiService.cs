namespace Online_Store.Interfaces
{
    public interface IAuthApiService
    {
        Task<bool> LoginAsync(string email, string password);
        Task LogoutAsync();
    }
}