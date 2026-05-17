using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Online_Store_DataAccess_Tire.DTOs;
using Online_Store___Contracts_Layer.Models;
using  ContractsLayer.OnlineStore.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Text;
using Online_Store_DataAccess_Tire.Mappers;


public class clsOrderItemData : IOrderItemData
{
    //OrderItemID,OrderID,ProductID,Quantity,Price

    private readonly string _connectionString;

    public clsOrderItemData(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }


    public async Task<List<clsTopProductResponse>> GetTopSellingProducts(int TopN, DateTime StartDate, DateTime EndDate)
    {
        var topProducts = new List<clsTopProductResponse>();

        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new SqlCommand("sp_OrderItems_GetTopSellingProducts", connection);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@TopN", TopN);
            command.Parameters.AddWithValue("@StartDate", StartDate);
            command.Parameters.AddWithValue("@EndDate", EndDate);

            await using (SqlDataReader reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                    topProducts.Add(clsOrderItemMapper.MapTopProduct(reader));
            }

            return topProducts;
        }
        catch (Exception e)
        {
            Console.WriteLine("Error Happen " + e.Message);
            return topProducts;
        }
    }


    public async Task<List<clsOrderItemResponse>> GetByOrderID(int OrderID)
    {
        var items = new List<clsOrderItemResponse>();
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var command = new SqlCommand("sp_OrderItems_GetByOrderID", connection);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@OrderID", OrderID);
            await using (SqlDataReader reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                    items.Add(clsOrderItemMapper.Map(reader));
            }
            return items;
        }
        catch (Exception e)
        {
            Console.WriteLine("Error Happen " + e.Message);
            return items;
        }
    }

    public async Task<clsOrderItemResponse?> GetByID(int OrderItemID)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var command = new SqlCommand("sp_OrderItems_GetByID", connection);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@OrderItemID", OrderItemID);
            await using (SqlDataReader reader = await command.ExecuteReaderAsync())
            {
                if (await reader.ReadAsync())
                    return clsOrderItemMapper.Map(reader);
            }
            return null;
        }
        catch (Exception e)
        {
            Console.WriteLine("Error Happen " + e.Message);
            return null;
        }
    }


    public async Task<int> InsertAsync(InsertOrderItemRequest request)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var command = new SqlCommand("sp_OrderItems_Insert", connection);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@OrderID", request.OrderID);
            command.Parameters.AddWithValue("@ProductID", request.ProductID);
            command.Parameters.AddWithValue("@Quantity", request.Quantity);
            command.Parameters.AddWithValue("@Price", request.Price);
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }
        catch (Exception e)
        {
            Console.WriteLine("Error Happen " + e.Message);
            return -1;
        }

    }


    public async Task<bool> UpdateAsync(UpdateOrderItemRequest request)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var command = new SqlCommand("sp_OrderItems_Update", connection);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@OrderItemID", request.OrderItemID);
            command.Parameters.AddWithValue("@Quantity", request.Quantity);
            command.Parameters.AddWithValue("@Price", request.Price);
            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }
        catch (Exception e)
        {
            Console.WriteLine("Error Happen " + e.Message);
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int OrderItemID)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var command = new SqlCommand("sp_OrderItems_Delete", connection);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@OrderItemID", OrderItemID);
            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }
        catch (Exception e)
        {
            Console.WriteLine("Error Happen " + e.Message);
            return false;
        }
    }





}

