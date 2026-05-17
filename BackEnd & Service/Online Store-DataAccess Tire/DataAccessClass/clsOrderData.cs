using  ContractsLayer.OnlineStore.Shared.DTOs;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Online_Store___Contracts_Layer.Models;
using Online_Store_DataAccess_Tire.Interface;
using Online_Store_DataAccess_Tire.Mappers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;


namespace Online_Store_DataAccess_Tire.DataAccessClass
{
    public class clsOrderData : IOrderData
    {
        private readonly string connectionString;

        public clsOrderData(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<List<clsOrderResponse>> GetAllOrdersAsync(int pageNumber, int pageSize)
        {
            List<clsOrderResponse> orders = new List<clsOrderResponse>();

            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            using var cmd = new SqlCommand("sp_Orders_GetAll", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
            cmd.Parameters.AddWithValue("@PageSize", pageSize);

            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            // Result Set 1: اقرأ الـ Orders بدون Items
            while (await reader.ReadAsync())
            {
                orders.Add(clsOrderMapper.MapHeader(reader));
            }

            // Result Set 2: اقرأ الـ Items
            await reader.NextResultAsync();

            var itemsDict = new Dictionary<int, List<clsOrderItemResponse>>();

            while (await reader.ReadAsync())
            {
                var item = clsOrderMapper.MapItem(reader);

                if (!itemsDict.ContainsKey(item.OrderID))
                    itemsDict[item.OrderID] = new List<clsOrderItemResponse>();

                itemsDict[item.OrderID].Add(item);
            }

            // Result Set 3: التجاهل (TotalCount)
            await reader.NextResultAsync();

            // أعد بناء الـ Orders مع الـ Items باستخدام "with"
            orders = orders.Select(o => o with
            {
                Items = itemsDict.TryGetValue(o.OrderID, out var items)
                        ? items
                        : new List<clsOrderItemResponse>()
            }).ToList();

            return orders;
        }

        // أضفنا int userId كمتغير أول
        public async Task<int> InsertOrderAsync(int userId, clsOrderCreateRequest orderRequest)
        {
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            await using (var cmd = new SqlCommand("sp_Orders_Insert", connection))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                // 🔥 نأخذ الـ UserID من المتغير المنفصل وليس من الـ orderRequest
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@Destination", orderRequest.Destination);
                cmd.Parameters.AddWithValue("@OrderPriority", orderRequest.OrderPriority);


                // -----------------------------------------------------------
                // 🔥 هنا السحر: تحويل الـ List إلى نص XML ليفهمه الـ SQL Server
                var xmlBuilder = new System.Text.StringBuilder();
                xmlBuilder.Append("<Items>");
                foreach (var item in orderRequest.Items)
                {
                    xmlBuilder.Append($"<Item ProductID=\"{item.ProductID}\" Quantity=\"{item.Quantity}\" Price=\"{item.Price}\"/>");
                }
                xmlBuilder.Append("</Items>");

                // نمرر الـ XML الجاهز للداتا بيز
                cmd.Parameters.AddWithValue("@ItemsXML", xmlBuilder.ToString());
                // -----------------------------------------------------------

                var outputParam = new SqlParameter("@NewOrderID", System.Data.SqlDbType.Int)
                {
                    Direction = System.Data.ParameterDirection.Output
                };
                cmd.Parameters.Add(outputParam);

                await cmd.ExecuteNonQueryAsync();

                return (int)outputParam.Value;
            }
        }

        public async Task<clsOrderResponse?> GetOrderByIdAsync(int orderId)
        {
            clsOrderResponse? order = null;

            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            // نستخدم الـ SP الذي يحتوي على الـ SELECT للرأس والـ SELECT للتفاصيل معاً
            using (var cmd = new SqlCommand("sp_Orders_GetByID", connection))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@OrderID", orderId);

                await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    // 1. قراءة النتيجة الأولى (الرأس Header)
                    if (await reader.ReadAsync())
                    {
                        order = clsOrderMapper.MapHeader(reader);
                    }

                    // 2. الانتقال للنتيجة الثانية (التفاصيل Items) وقراءتها
                    if (order != null && await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var item = new clsOrderItemResponse(
                                Convert.ToInt32(reader["OrderItemID"]),

                                orderId, // ✅ السحر هنا: استخدمنا المتغير الجاهز بدلاً من القراءة من reader

                                Convert.ToInt32(reader["ProductID"]),
                                Convert.ToString(reader["ProductName"]),
                                Convert.ToInt32(reader["Quantity"]),
                                Convert.ToDecimal(reader["Price"]),
                                Convert.ToDecimal(reader["LineTotal"]),
                                Convert.ToString(reader["ImagePath"])
                            );

                            order.Items.Add(item);
                        }
                    }
                }
            }

            return order;
        }

        public async Task<bool> UpdateOrderAsync(clsOrderUpdateRequest orderRequest)
        {
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            await using (var cmd = new SqlCommand("sp_Orders_Update", connection))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@OrderID", orderRequest.OrderID);
                cmd.Parameters.AddWithValue("@Destination", orderRequest.Destination);
                cmd.Parameters.AddWithValue("@OrderPriority", orderRequest.OrderPriority);
                cmd.Parameters.AddWithValue("@ShippedDate", orderRequest.ShippedDate ?? (object)DBNull.Value); // حماية في حال كان التاريخ null

                var rowsAffected = await cmd.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
        }

        public async Task<bool> DeleteOrderAsync(int orderId)
        {
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            await using (var cmd = new SqlCommand("sp_Orders_Delete", connection))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@OrderID", orderId);

                var rowsAffected = await cmd.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
        }

        public async Task<clsSalesSummaryResponse?> GetSalesSummaryAsync(DateTime StartDate, DateTime EndDate)
        {
            clsSalesSummaryResponse? summary = null;

            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            using (var cmd = new SqlCommand("sp_Orders_GetSalesSummary", connection))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StartDate", StartDate);
                cmd.Parameters.AddWithValue("@EndDate", EndDate);

                await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        summary = new clsSalesSummaryResponse();
                        // تم تنظيف الكود لتجنب التكرار
                        summary.TotalOrders = Convert.ToInt32(reader["TotalOrders"]);
                        summary.PendingOrders = Convert.ToInt32(reader["PendingOrders"]);
                        summary.ShippedOrders = Convert.ToInt32(reader["ShippedOrders"]);

                        summary.TotalRevenue = reader["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(reader["TotalRevenue"]) : 0m;
                        summary.AvgOrderValue = reader["AvgOrderValue"] != DBNull.Value ? Convert.ToDecimal(reader["AvgOrderValue"]) : 0m;
                        summary.MinOrder = reader["MinOrder"] != DBNull.Value ? Convert.ToDecimal(reader["MinOrder"]) : 0m;
                        summary.MaxOrder = reader["MaxOrder"] != DBNull.Value ? Convert.ToDecimal(reader["MaxOrder"]) : 0m;
                    }
                }
            }
            return summary;
        }

        public async Task<List<clsOrderResponse>> GetPendingShipmentAsync()
        {
            List<clsOrderResponse> orders = new List<clsOrderResponse>();

            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            using (var cmd = new SqlCommand("sp_Orders_GetPendingShipment", connection))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    // 4. إصلاح if إلى while لأننا نريد كل الطلبات المعلقة
                    while (await reader.ReadAsync())
                    {
                        orders.Add(clsOrderMapper.MapHeader(reader));
                    }
                }
            }
            return orders;
        }

        public async Task<List<clsOrderResponse>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate, string Priority, int PageNumber, int PageSize)
        {
            List<clsOrderResponse> orders = new List<clsOrderResponse>();

            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            using (var cmd = new SqlCommand("sp_Orders_GetByDateRange", connection))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                // 5. إصلاح خطأ نسيان إضافة الـ Parameters
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);
                cmd.Parameters.AddWithValue("@Priority", Priority);
                cmd.Parameters.AddWithValue("@PageNumber", PageNumber);
                cmd.Parameters.AddWithValue("@PageSize", PageSize);

                await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    // 6. إصلاح if إلى while 
                    while (await reader.ReadAsync())
                    {
                        orders.Add(clsOrderMapper.MapHeader(reader));
                    }
                }
            }
            return orders;
        }

        public async Task<List<clsOrderResponse>> GetOrdersByUserIDAsync(int userId, int PageNumber, int PageSize)
        {
            List<clsOrderResponse> orders = new List<clsOrderResponse>();

            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            using (var cmd = new SqlCommand("sp_Orders_GetByUserID", connection))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@PageNumber", PageNumber);
                cmd.Parameters.AddWithValue("@PageSize", PageSize);

                await using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {

                    while (await reader.ReadAsync())
                    {
                        orders.Add(clsOrderMapper.MapHeader(reader));
                    } 


                    if (orders.Count > 0 && await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            int orderId = Convert.ToInt32(reader["OrderID"]);
                            var order = orders.FirstOrDefault(o => o.OrderID == orderId);

                            if (order != null)
                            {
                                var item = new clsOrderItemResponse(
                                    Convert.ToInt32(reader["OrderItemID"]),
                                    orderId,
                                    Convert.ToInt32(reader["ProductID"]),
                                    Convert.ToString(reader["ProductName"]),
                                    Convert.ToInt32(reader["Quantity"]),
                                    Convert.ToDecimal(reader["Price"]),
                                    Convert.ToDecimal(reader["LineTotal"]),
                                    Convert.ToString(reader["ImagePath"])
                                );

                                order.Items.Add(item);
                            }
                        }
                    }
                }
            }
            return orders;
        }

        public async Task<bool> MarkOrderAsShippedAsync(int orderId)
        {
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            // 1. تنفيذ الـ Stored Procedure لتحديث حالة الطلب
            await using var cmd = new SqlCommand("sp_Orders_MarkShipped", connection)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@OrderID", orderId);

            var rowsAffected = await cmd.ExecuteNonQueryAsync();

            // 2. إذا نجح التحديث، نقوم بإضافة سجل في جدول الـ Queue
            if (rowsAffected > 0)
            {
                try
                {
                    // جلب إيميل واسم الزبون بناءً على الـ OrderID
                    // ملاحظة: افترضت أن لديك كود يجلب البيانات، سأكتبه هنا بشكل مباشر للتبسيط
                    string getCustomerQuery = @"SELECT u.Email, u.FullName 
                                      FROM Orders o 
                                      JOIN Users u ON o.UserID = u.UserID 
                                      WHERE o.OrderID = @OrderID";

                    string customerEmail = "";
                    string customerName = "";

                    await using (var cmdGet = new SqlCommand(getCustomerQuery, connection))
                    {
                        cmdGet.Parameters.AddWithValue("@OrderID", orderId);
                        using (var reader = await cmdGet.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                customerEmail = reader["Email"].ToString();
                                customerName = reader["FullName"].ToString();
                            }
                        }
                    }

                    // 3. إضافة مهمة الإرسال إلى جدول الـ NotificationQueue
                    if (!string.IsNullOrEmpty(customerEmail))
                    {
                        string insertQueueQuery = @"INSERT INTO NotificationQueue (RecipientEmail, Subject, Body) 
                                          VALUES (@Email, @Subject, @Body)";

                        await using (var cmdQueue = new SqlCommand(insertQueueQuery, connection))
                        {
                            cmdQueue.Parameters.AddWithValue("@Email", customerEmail);
                            cmdQueue.Parameters.AddWithValue("@Subject", $" Order Number #{orderId} in the Way To You ! 🚚");
                            cmdQueue.Parameters.AddWithValue("@Body", $"hello  {customerName}، Your Order has been Shipped Successfully and is on its way.");

                            await cmdQueue.ExecuteNonQueryAsync();
                        }
                    }
                }
                catch (Exception ex)
                {
                    // يفضل تسجيل الخطأ في Log
                    Console.WriteLine("Error adding to NotificationQueue: " + ex.Message);
                }

                return true;
            }

            return false;
        }


    }
}