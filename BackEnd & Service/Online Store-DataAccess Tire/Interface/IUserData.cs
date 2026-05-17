using ContractsLayer.OnlineStore.Shared.DTOs;
using Online_Store___Contracts_Layer.Models;

namespace Online_Store_DataAccess_Tire.DataAccessClass
{
    public interface IUserData
    {
        Task<bool> DeleteUserAsync(int ID);
        Task<List<clsUserResponse>> GetAllUsersAsync(int pageNumber, int pageSize);
        Task<clsUserModel> GetUserByEmailAsync(string Email);
        Task<clsUserModel> GetUserByUserIDAsync(int ID);
        Task<int> InsertUserAsync(clsUserCreateRequest UserRequest);
        Task<bool> UpdateUserAsync(clsUserUpdateRequest request);
        Task<bool> UpdateUserPasswordAsync(int UserID, string NewPasswordHash);
    }
}