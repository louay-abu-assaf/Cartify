using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Online_Store_DataAccess_Tire.Interface;
using  ContractsLayer.OnlineStore.Shared.DTOs;


namespace Online_Store_DataAccess_Tire.DataAccessClass;

public class clsProductData : IProductData
{
    private readonly string _connectionString;

    public clsProductData(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    // ─────────────────────────────────────────────────────────────
    // sp_Products_Insert
    // ─────────────────────────────────────────────────────────────
    public async Task<int> InsertProductAsync(clsProductCreateRequest product)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand("sp_Products_Insert", conn);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
        cmd.Parameters.AddWithValue("@Price", product.Price);
        cmd.Parameters.AddWithValue("@Quantity", product.Quantity);

        // ImagePath nullable
        var imageParam = new SqlParameter("@ImagePath", SqlDbType.NVarChar, 500);
        imageParam.Value = product.ImagePath is null ? DBNull.Value : product.ImagePath;
        cmd.Parameters.Add(imageParam);

        var outParam = new SqlParameter("@NewProductID", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };
        cmd.Parameters.Add(outParam);

        await cmd.ExecuteNonQueryAsync();

        return (int)outParam.Value;
    }

    // ─────────────────────────────────────────────────────────────
    // sp_Products_Update
    // ─────────────────────────────────────────────────────────────
    public async Task<bool> UpdateAsync(clsProductUpdateRequest update)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand("sp_Products_Update", conn);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = update.ProductID;
        cmd.Parameters.Add("@ProductName", SqlDbType.NVarChar, 100).Value = update.ProductName;
        cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = update.Price;
        cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = update.Quantity;

        // ImagePath nullable — null يعني ما تغيرت الصورة
        var imageParam = new SqlParameter("@ImagePath", SqlDbType.NVarChar, 500);
        imageParam.Value = update.ImagePath is null ? DBNull.Value : update.ImagePath;
        cmd.Parameters.Add(imageParam);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // ─────────────────────────────────────────────────────────────
    // sp_Products_Delete
    // ─────────────────────────────────────────────────────────────
    public async Task<bool> DeleteAsync(int productId)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand("sp_Products_Delete", conn);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@ProductID", productId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // ─────────────────────────────────────────────────────────────
    // sp_Products_GetAll  — بترجع PagedResult مع TotalCount
    // ─────────────────────────────────────────────────────────────
    public async Task<clsPagedResult<clsProductResponse>> GetAllAsync(int pageNumber = 1, int pageSize = 20)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand("sp_Products_GetAll", conn);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
        cmd.Parameters.AddWithValue("@PageSize", pageSize);

        await using var reader = await cmd.ExecuteReaderAsync();

        // Result set الأول: البيانات
        var items = new List<clsProductResponse>();
        while (await reader.ReadAsync())
            items.Add(MapProduct(reader));

        // Result set الثاني: العدد الكلي
        await reader.NextResultAsync();
        await reader.ReadAsync();
        var totalCount = reader.GetInt32(0);

        return new clsPagedResult<clsProductResponse>(items, totalCount);
    }

    // ─────────────────────────────────────────────────────────────
    // sp_Products_GetByID
    // ─────────────────────────────────────────────────────────────
    public async Task<clsProductResponse?> GetByIdAsync(int productId)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand("sp_Products_GetByID", conn);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@ProductID", productId);

        await using var reader = await cmd.ExecuteReaderAsync();

        return await reader.ReadAsync() ? MapProduct(reader) : null;
    }

    // ─────────────────────────────────────────────────────────────
    // sp_Products_GetByName
    // ─────────────────────────────────────────────────────────────
    public async Task<clsProductResponse?> GetByNameAsync(string productName)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand("sp_Products_GetByName", conn);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@ProductName", productName);

        await using var reader = await cmd.ExecuteReaderAsync();

        return await reader.ReadAsync() ? MapProduct(reader) : null;
    }

    // ─────────────────────────────────────────────────────────────
    // sp_Products_Search
    // ─────────────────────────────────────────────────────────────
    public async Task<List<clsProductResponse>> SearchAsync(clsProductSearchRequest product)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand("sp_Products_Search", conn);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@Keyword", product.Keyword);
        cmd.Parameters.AddWithValue("@InStockOnly", product.InStockOnly ? 1 : 0);
        cmd.Parameters.AddWithValue("@PageNumber", product.PageNumber);
        cmd.Parameters.AddWithValue("@PageSize", product.PageSize);

        var minParam = new SqlParameter("@MinPrice", SqlDbType.Decimal);
        minParam.Value = product.MinPrice.HasValue ? product.MinPrice.Value : DBNull.Value;
        cmd.Parameters.Add(minParam);

        var maxParam = new SqlParameter("@MaxPrice", SqlDbType.Decimal);
        maxParam.Value = product.MaxPrice.HasValue ? product.MaxPrice.Value : DBNull.Value;
        cmd.Parameters.Add(maxParam);

        await using var reader = await cmd.ExecuteReaderAsync();

        var items = new List<clsProductResponse>();
        while (await reader.ReadAsync())
            items.Add(MapProduct(reader));

        return items;
    }

    // ─────────────────────────────────────────────────────────────
    // sp_Products_UpdateStock
    // ─────────────────────────────────────────────────────────────
    public async Task<bool> UpdateStockAsync(clsUpdateStockRequest request)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand("sp_Products_UpdateStock", conn);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@ProductID", request.ProductID);
        cmd.Parameters.AddWithValue("@Quantity", request.Quantity);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // ─────────────────────────────────────────────────────────────
    // sp_Products_GetLowStock
    // ─────────────────────────────────────────────────────────────
    public async Task<List<clsProductResponse>> GetLowStockAsync(int threshold = 10)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand("sp_Products_GetLowStock", conn);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@Threshold", threshold);

        await using var reader = await cmd.ExecuteReaderAsync();

        var items = new List<clsProductResponse>();
        while (await reader.ReadAsync())
            items.Add(MapProduct(reader));

        return items;
    }

    // ─────────────────────────────────────────────────────────────
    // Mapper — يقرأ ImagePath بشكل nullable
    // ─────────────────────────────────────────────────────────────
    private static clsProductResponse MapProduct(SqlDataReader r)
    {
        var imageOrdinal = r.GetOrdinal("ImagePath");

        return new clsProductResponse(
            ProductID: r.GetInt32(r.GetOrdinal("ProductID")),
            ProductName: r.GetString(r.GetOrdinal("ProductName")),
            Price: r.GetDecimal(r.GetOrdinal("Price")),
            Quantity: r.GetInt32(r.GetOrdinal("Quantity")),
            ImagePath: r.IsDBNull(imageOrdinal) ? null : r.GetString(imageOrdinal),
            CreatedDate: r.GetDateTime(r.GetOrdinal("CreatedDate"))
        );
    }
}
