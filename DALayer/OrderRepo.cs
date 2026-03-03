using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace DAL_Layer
{
    public class OrderRepo
    {
        public static bool SaveOrder(Order order)
        {
            try
            {
                using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
                {
                    string Query = "INSERT INTO OrderManage (OrderDate, TotalAmount, CustomerID, OrderStatus) VALUES (@OrderDate, @TotalAmount, @CustomerID, @OrderStatus)";
                    using (var command = new SqlCommand(Query, connection))
                    {
                        command.Parameters.AddWithValue("@OrderDate", order.OrdDate);
                        command.Parameters.AddWithValue("@TotalAmount", order.TotalAmt);
                        command.Parameters.AddWithValue("@CustomerID", order.CustID);
                        command.Parameters.AddWithValue("@OrderStatus", order.OrdStatus);
                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Error Adding Order: " + ex.Message);
            }
            return true;
        }
        public static async Task UpdateDatabaseAsync(int OrderID, string OrderDate, string OrderStatus, int TotalAmount, int CustomerID)
        {
            using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
            {
                string query = "UPDATE OrderManage SET OrderDate = @OrderDate, TotalAmount=@TotalAmount, CustomerID=@CustomerID, OrderStatus=@OrderStatus WHERE OrderID = @OrderID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@OrderDate", OrderDate);
                cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                cmd.Parameters.AddWithValue("@CustomerID", CustomerID);
                cmd.Parameters.AddWithValue("@OrderStatus", OrderStatus);
                await connection.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

            }
        }

        public static async Task DeleteFromDatabaseAsync(int OrderID)
        {
            using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
            {
                string query = "DELETE FROM OrderManage WHERE OrderID = @OrderID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@OrderID", OrderID);

                await connection.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

            }
        }
        public static string GetCustomerNameAsync(int CustomerID)
        {
            string CustomerName = "";
            string queryString = "SELECT CustomerName FROM Customer WHERE CustomerID = @CustomerID";

            using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
            {
                 connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(queryString, connection))
                {
                    command.Parameters.AddWithValue("@CustomerID", CustomerID);

                    try
                    {

                        var result =  command.ExecuteScalarAsync();

                        if (result != null)
                        {
                            CustomerName = (result.ToString());
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error retrieving Customer Name: " + ex.Message);
                        throw;
                    }
                    return CustomerName;
                }
            }

        }
    }
}
