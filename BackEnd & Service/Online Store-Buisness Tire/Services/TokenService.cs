using Online_Store_Buisness_Tire.Interfaces;
using Online_Store_DataAccess_Tire.DataAccessClass;
using Online_Store_DataAccess_Tire.DTOs;
using  ContractsLayer.OnlineStore.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Text;
using Online_Store___Contracts_Layer.Models;

namespace Online_Store_Buisness_Tire.Services
{
    public class TokenService : ITokenService
    {
        private readonly ITokenData _tokenData;

        public TokenService(ITokenData tokenData)
        {
            _tokenData = tokenData;
        }

        public async Task<int> InsertToken(int userId, string token, DateTime ExpirDate)
        {
            return await _tokenData.InsertToken(userId, token, ExpirDate);
        }

        public async Task<bool> DeleteToken(string RefreshTokenID)
        {
            return await _tokenData.DeleteToken(RefreshTokenID);
        }

        public async Task<clsRefreshTokenModel> GetTokenInfoByToken(string token)
        {
            return await _tokenData.GetTokenInfoByToken(token);
        }

        public async Task<clsTokenResponse> GetTokensInfoByUserId(int userId)
        {
            return await _tokenData.GetTokenByUserID(userId);
        }

        public async Task<bool> RevokeToken(string RefreshTokenID)
        {
            return await _tokenData.RevokeToken(RefreshTokenID);
        }

        public async Task<bool> RevokeTokensAllByUserID(int UserID)
        {
            return await _tokenData.RevokeTokensAllByUserID(UserID);
        }

        public async Task<ValidateAndRotateResult?> ValidateAndRotateToken(string oldToken, string newToken, DateTime newExpires)
        {
            return await _tokenData.ValidateAndRotateToken(oldToken, newToken, newExpires);
        }



    }
}
