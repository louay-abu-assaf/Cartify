using Online_Store_DataAccess_Tire.DTOs;
using  ContractsLayer.OnlineStore.Shared.DTOs;
using Online_Store___Contracts_Layer.Models;

namespace Online_Store_DataAccess_Tire.DataAccessClass
{
    public interface ITokenData
    {
        Task<bool> DeleteToken(string RefreshTokenID);
        Task<clsTokenResponse> GetTokenByUserID(int UserID, bool ActiveOnly = true);
        Task<clsRefreshTokenModel> GetTokenInfoByToken(string token);
        Task<int> InsertToken(int userId, string token, DateTime ExpirDate);
        Task<bool> RevokeToken(string token);
        Task<bool> RevokeTokensAllByUserID(int UserID);
        Task<ValidateAndRotateResult?> ValidateAndRotateToken(string oldToken, string newToken, DateTime newExpires);
    }
}