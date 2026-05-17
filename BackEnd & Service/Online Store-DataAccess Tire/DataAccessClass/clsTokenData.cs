using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Online_Store_DataAccess_Tire.DTOs;
using Online_Store___Contracts_Layer.Models;
using  ContractsLayer.OnlineStore.Shared.DTOs;
using System;
using System.Data;
using System.Threading.Tasks;
using Online_Store_DataAccess_Tire.Mappers;

namespace Online_Store_DataAccess_Tire.DataAccessClass
{
    public class clsTokenData : ITokenData
    {
        private readonly string _connectionString;

        public clsTokenData(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // --------------------------------------------------

        public async Task<int> InsertToken(int userId, string token, DateTime ExpirDate)
        {
            await using var connection = new SqlConnection(_connectionString);
            var command = new SqlCommand("sp_Tokens_Insert", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@UserID", userId);
            command.Parameters.AddWithValue("@Token", token);
            command.Parameters.AddWithValue("@Expires", ExpirDate);

            var newTokenId = new SqlParameter("@NewTokenID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(newTokenId);

            await connection.OpenAsync(); // <-- تمت الإضافة هنا
            await command.ExecuteNonQueryAsync();

            return (int)newTokenId.Value;
        }

        // --------------------------------------------------

        public async Task<bool> DeleteToken(string RefreshTokenID)
        {
            await using var connection = new SqlConnection(_connectionString);
            var command = new SqlCommand("sp_Tokens_Delete", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@RefreshTokenID", RefreshTokenID);

            await connection.OpenAsync(); // <-- تمت الإضافة هنا
            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        // --------------------------------------------------

        public async Task<clsRefreshTokenModel> GetTokenInfoByToken(string token)
        {
            await using var connection = new SqlConnection(_connectionString);
            var command = new SqlCommand("sp_Tokens_GetByToken", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Token", token);

            await connection.OpenAsync(); // <-- تمت الإضافة هنا
            await using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new clsRefreshTokenModel
                {
                    RefreshTokenID = reader.GetInt32(reader.GetOrdinal("RefreshTokenID")),
                    UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName")),
                    Email = reader.GetString(reader.GetOrdinal("Email")),
                    Role = reader.GetString(reader.GetOrdinal("Role")),
                    Token = reader.GetString(reader.GetOrdinal("Token")),
                    Expires = reader.GetDateTime(reader.GetOrdinal("Expires")),
                    Created = reader.GetDateTime(reader.GetOrdinal("Created")),
                    Revoked = reader.IsDBNull(reader.GetOrdinal("Revoked")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("Revoked")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                };
            }
            return null;
        }

        // --------------------------------------------------

        public async Task<clsTokenResponse> GetTokenByUserID(int UserID, bool ActiveOnly = true)
        {
            clsTokenResponse response = null;
            await using var connection = new SqlConnection(_connectionString);
            var command = new SqlCommand("sp_Tokens_GetByUserID", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@ActiveOnly", ActiveOnly);

            await connection.OpenAsync(); // <-- تمت الإضافة هنا
            await using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                response = clsTokenMapper.Map(reader);
            }
            return response; // <-- تم التصحيح: إرجاع response بدلاً من null
        }

        // --------------------------------------------------

        public async Task<bool> RevokeToken(string token)
        {
            await using var connection = new SqlConnection(_connectionString);
            var command = new SqlCommand("sp_Tokens_Revoke", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Token", token);

            await connection.OpenAsync(); // <-- تمت الإضافة هنا
            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        // --------------------------------------------------

        public async Task<bool> RevokeTokensAllByUserID(int UserID)
        {
            await using var connection = new SqlConnection(_connectionString);
            var command = new SqlCommand("sp_Tokens_RevokeAllByUserID", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@UserID", UserID);

            await connection.OpenAsync(); // <-- تمت الإضافة هنا
            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        // --------------------------------------------------

        public async Task<ValidateAndRotateResult?> ValidateAndRotateToken(string oldToken, string newToken, DateTime newExpires)
        {
            await using var connection = new SqlConnection(_connectionString);
            var command = new SqlCommand("sp_Tokens_ValidateAndRotate", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@OldToken", oldToken);
            command.Parameters.AddWithValue("@NewToken", newToken);
            command.Parameters.AddWithValue("@NewExpires", newExpires);

            var userIdParam = new SqlParameter("@UserID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            var roleParam = new SqlParameter("@Role", SqlDbType.NVarChar, 50)
            {
                Direction = ParameterDirection.Output
            };
            var newTokenIdParam = new SqlParameter("@NewTokenID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            command.Parameters.Add(userIdParam);
            command.Parameters.Add(roleParam);
            command.Parameters.Add(newTokenIdParam);

            await connection.OpenAsync(); 
            await command.ExecuteNonQueryAsync();

            if (userIdParam.Value == DBNull.Value)
                return null;

            return new ValidateAndRotateResult(
                (int)userIdParam.Value,
                (string)roleParam.Value,
                (int)newTokenIdParam.Value
            );
        }
    }
}