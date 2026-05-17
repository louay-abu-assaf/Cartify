using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using Online_Store___Contracts_Layer.Models;

using  ContractsLayer.OnlineStore.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Online_Store_DataAccess_Tire.Mappers;

namespace Online_Store_DataAccess_Tire.DataAccessClass
{
    public class clsUserData : IUserData
    {
        private readonly string _connectionString;

        public clsUserData(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }


        public async Task<List<clsUserResponse>> GetAllUsersAsync(int pageNumber, int pageSize)
        {
            var users = new List<clsUserResponse>();

            await using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (var cmd = new SqlCommand("sp_Users_GetAll", connection))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);

                    await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            // 👈 استخدام الـ Mapper الاحترافي الخاص بك
                            users.Add(clsUserMapper.Map(reader));
                        }
                    }
                    return users;
                }
            }
        }

        public async Task<int> InsertUserAsync(clsUserCreateRequest UserRequest)
        {
            await using (var Connection = new SqlConnection(_connectionString))
            {
                await Connection.OpenAsync();
                await using (var cmd = new SqlCommand("sp_Users_Insert", Connection))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FullName", UserRequest.FullName);
                    cmd.Parameters.AddWithValue("@Email", UserRequest.Email);
                    cmd.Parameters.AddWithValue("@PasswordHash", UserRequest.Password);
                    cmd.Parameters.AddWithValue("@Role", UserRequest.Role);

                    var result = await cmd.ExecuteScalarAsync();

                    return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
                }
            }
        }

        public async Task<bool> UpdateUserAsync(clsUserUpdateRequest request)
        {
            await using (var Connection = new SqlConnection(_connectionString))
            {
                await Connection.OpenAsync();

                await using (var cmd = new SqlCommand("sp_Users_Update", Connection))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", request.UserID);
                    cmd.Parameters.AddWithValue("@FullName", request.FullName);
                    cmd.Parameters.AddWithValue("@Email", request.Email);
                    cmd.Parameters.AddWithValue("@Role", request.Role);
                    var rowsAffected = await cmd.ExecuteNonQueryAsync();

                    return rowsAffected > 0;
                }
            }
        }

        public async Task<bool> DeleteUserAsync(int ID)
        {
            await using (var Connection = new SqlConnection(_connectionString))
            {
                await Connection.OpenAsync();
                using (var cmd = new SqlCommand("sp_Users_Delete", Connection))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", ID);
                    var rowsAffected = await cmd.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }

        public async Task<clsUserModel> GetUserByUserIDAsync(int ID)
        {
            await using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                await using (var cmd = new SqlCommand("sp_Users_GetByID", connection))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", ID);
                    await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return MapUser(reader);
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }


        public async Task<clsUserModel> GetUserByEmailAsync(string Email)
        {
            await using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                await using (var cmd = new SqlCommand("sp_Users_GetByEmail", connection))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Email", Email);
                    await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return MapUser(reader);
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }

        public async Task<bool> UpdateUserPasswordAsync(int UserID, string NewPasswordHash)
        {
            await using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                await using (var cmd = new SqlCommand("sp_Users_UpdatePassword", connection))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserID", UserID);
                    cmd.Parameters.AddWithValue("@NewPasswordHash", NewPasswordHash);
                    var rowsAffected = await cmd.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }

        private static clsUserModel MapUser(SqlDataReader r)
        {
            // 1. نتأكد هل الـ SQL أرسل PasswordHash أم لا؟
            string passwordHash = string.Empty;
            for (int i = 0; i < r.FieldCount; i++)
            {
                if (r.GetName(i).Equals("PasswordHash", StringComparison.OrdinalIgnoreCase))
                {
                    passwordHash = r.IsDBNull(i) ? string.Empty : r.GetString(i);
                    break;
                }
            }

            // 2. نقوم بتعبئة الموديل بأمان
            return new clsUserModel()
            {
                UserID = r.GetInt32(r.GetOrdinal("UserID")),
                FullName = r.GetString(r.GetOrdinal("FullName")),
                Email = r.GetString(r.GetOrdinal("Email")),
                PasswordHash = passwordHash, // ✅ الآن سيأخذ القيمة إن وُجدت، أو يبقى فارغاً إن لم تُوجد
                Role = r.GetString(r.GetOrdinal("Role")),
                CreatedDate = r.GetDateTime(r.GetOrdinal("CreatedDate"))
            };
        }
    }
}
