using Online_Store_DataAccess_Tire.DataAccessClass;
using Online_Store_DataAccess_Tire.DTOs;
using  ContractsLayer.OnlineStore.Shared.DTOs;
using Online_Store___Contracts_Layer.Models;

namespace Online_Store_Buisness_Tire.Interfaces
{
    public interface ITokenService
    {
        Task<bool> DeleteToken(string RefreshTokenID);
        Task<clsRefreshTokenModel> GetTokenInfoByToken(string token);
        Task<clsTokenResponse> GetTokensInfoByUserId(int userId);
        Task<int> InsertToken(int userId, string token, DateTime ExpirDate);
        Task<bool> RevokeToken(string RefreshTokenID);
        Task<bool> RevokeTokensAllByUserID(int UserID);
        Task<ValidateAndRotateResult?> ValidateAndRotateToken(string oldToken, string newToken, DateTime newExpires);
    }
}