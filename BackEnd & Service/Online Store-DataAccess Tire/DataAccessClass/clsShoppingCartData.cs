using ContractsLayer.OnlineStore.Shared.DTOs;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

public class clsShoppingCartData : IShoppingCartData
{
    private readonly string _connectionString;


    public clsShoppingCartData(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    public async Task<bool> AddToCart(clsCartItemRequest request)
    {
        // استخدم مكتبة Dapper أو ADO.NET كما تفعل في مشروعك
        // هنا مثال ADO.NET مختصر
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("sp_AddToCart", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@UserID", request.UserID);
        command.Parameters.AddWithValue("@ProductID", request.ProductID);
        command.Parameters.AddWithValue("@Quantity", request.Quantity);

        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<List<clsCartItemResponse>> GetCartItems(int userId)
    {
        var items = new List<clsCartItemResponse>();
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("sp_GetCartItems", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@UserID", userId);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(new clsCartItemResponse(
                (int)reader["ItemID"], (int)reader["ProductID"],
                reader["ProductName"].ToString(), (decimal)reader["Price"],
                (int)reader["Quantity"], (decimal)reader["TotalPrice"],
                reader["ImagePath"].ToString()
            ));
        }
        return items;
    }

    public async Task<bool> DeleteCartItem(clsDeleteCartItemRequest request)
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("sp_DeleteCartItem", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@ItemID", request.ItemID);
            command.Parameters.AddWithValue("@UserID", request.UserID);

            await connection.OpenAsync();
            // سيعيد true إذا تم حذف صف واحد على الأقل
            return await command.ExecuteNonQueryAsync() > 0;
        }
        catch
        {
            return false;
        }
    }


    public async Task<bool> EmptyCartItem(int UserID)
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("sp_CartItemEmpty", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@UserID", UserID);

            await connection.OpenAsync();

            // حتى لو حذف 0 صفوف، نعتبرها نجاح لأن السلة أصبحت فارغة
            await command.ExecuteNonQueryAsync();
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("error" +  ex.ToString());
            return false;
        }
    }

    public async Task<bool> UpdateCartItemQuantity(UpdateQuantityDtRequest request)
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("sp_Cart_UpdateQuantity", connection);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@CartItemID", request.CartItemID);
            command.Parameters.AddWithValue("@UserID", request.UserID); // مرر الـ UserID هنا
            command.Parameters.AddWithValue("@NewQuantity", request.NewQuantity);

            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync() > 0;
        }
        catch
        {
            return false;
        }
    }

}