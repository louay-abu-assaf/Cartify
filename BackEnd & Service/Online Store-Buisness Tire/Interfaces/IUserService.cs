using Online_Store_DataAccess_Tire.Mappers;
using  ContractsLayer.OnlineStore.Shared.DTOs;
using Online_Store___Contracts_Layer.Models;


namespace Online_Store_Buisness_Tire.Interfaces
{
    public interface IUserService
    {
        Task<int> CreateUserByAdminAsync(clsAdminCreateUserRequest request);
        Task<bool> DeleteUserAsync(int id);
        Task<List<clsUserResponse>> GetAllUsersAsync(int pageNumber, int pageSize);
        Task<clsUserModel> GetUserByEmailAsync(string email);
        Task<clsUserModel> GetUserByIdAsync(int id);
        Task<int> RegisterCustomerAsync(clsUserRegisterRequest request);
        Task<bool> UpdateUserByAdminAsync(int id, clsAdminUserUpdateRequest request);
        Task<bool> UpdateUserProfileAsync(int id, clsUserProfileUpdateRequest request);
        Task<bool> UpdateUserPasswordAsync(int userId, string newPassword);
        bool VerifyPassword(string plainPassword, string hashedPassword);
    }
}