using ContractsLayer.OnlineStore.Shared.DTOs;
using Online_Store___Contracts_Layer.Models;

namespace Online_Store.Interfaces
{
    public interface IUserApiService
    {
        Task<int> CreateUserByAdminAsync(clsAdminCreateUserRequest request);
        Task<bool> DeleteUserAsync(int id);
        Task<List<clsUserResponse>> GetAllUsersAsync(int pageNumber = 1, int pageSize = 10);
        Task<clsUserModel> GetUserByEmailAsync(string email);
        Task<clsUserModel> GetUserByIdAsync(int id);
        Task<int> RegisterCustomerAsync(clsUserRegisterRequest request);
        Task<bool> UpdateUserByAdminAsync(int id, clsAdminUserUpdateRequest request);
        Task<bool> UpdateUserPasswordAsync(int userId, string newPassword);
        Task<bool> UpdateUserProfileAsync(int id, clsUserProfileUpdateRequest request);
    }
}