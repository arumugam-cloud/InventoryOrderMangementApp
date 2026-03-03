using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
namespace DAL_Layer
{
    public class CustomerRepo
    {
        public static bool SaveCustomer(Customer customer)
        {
            try
            {
                using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
                {
                    string Query = "INSERT INTO Customer(CustomerName, Email, Phone, IsActive) VALUES (@CustomerName, @Email, @Phone, @IsActive)";
                    using (var command = new SqlCommand(Query, connection))
                    {
                        command.Parameters.AddWithValue("@CustomerName", customer.CustomerName);
                        command.Parameters.AddWithValue("@Email", customer.CustomerEmail);
                        command.Parameters.AddWithValue("@Phone", customer.CustomerPhone);
                        command.Parameters.AddWithValue("@IsActive", customer.IsActive);
                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Error Adding Customer: " + ex.Message);
            }
            return true;
        }
        public static async Task UpdateDatabaseAsync(int CustomerID, string CustomerName, string CustomerEmail, string CustomerPhone, string IsActive)
        {
            using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
            {
                string query = "UPDATE Supplier SET CustomerName = @CustomerName, CustomerEmail=@CustomerEmail, CustomerPhone=@CustomerPhone, IsActive=@IsActive WHERE CustomerID = @CustomerID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@CustomerID", CustomerID);
                cmd.Parameters.AddWithValue("@CustomerName", CustomerName);
                cmd.Parameters.AddWithValue("@CustomerEmail", CustomerEmail);
                cmd.Parameters.AddWithValue("@CustomerPhone", CustomerPhone);
                cmd.Parameters.AddWithValue("@IsActive", IsActive);
                await connection.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

            }
        }

        public static async Task DeleteFromDatabaseAsync(int CustomerID)
        {
            using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
            {
                string query = "DELETE FROM Customer WHERE CustomerID = @CustomerID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@CustomerID", CustomerID);

                await connection.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

            }
        }

    }
}
