using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace DAL_Layer
{
    public  class SupplierRepo
    {
        public static bool SaveSupplier(Supplier supplier)
        {
            try
            {
                using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
                {
                    string Query = "INSERT INTO Supplier (SupplierName, ContactNumber, Email) VALUES (@SupplierName, @ContactNumber, @Email)";
                    using (var command = new SqlCommand(Query, connection))
                    {
                        command.Parameters.AddWithValue("@SupplierName", supplier.SupplierName);
                        command.Parameters.AddWithValue("@ContactNumber", supplier.ContNo);
                        command.Parameters.AddWithValue("@Email", supplier.ContactEmail);
                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
               throw new ArgumentException("Error Adding Supplier: " + ex.Message);
            }
            return true;
        }
        public static async Task UpdateDatabaseAsync(int SupplierID, string SupplierName, int ContactNumber, string Email)
        {
            using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
            {
                string query = "UPDATE Supplier SET SupplierName = @SupplierName, ContactNumber=@ContactNumber, Email=@Email WHERE SupplierID = @SupplierID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@SupplierName", SupplierName);
                cmd.Parameters.AddWithValue("@SupplierID", SupplierID);
                cmd.Parameters.AddWithValue("@ContactNumber", ContactNumber);
                cmd.Parameters.AddWithValue("@Email", Email);
                await connection.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                
            }
        }

        public static async Task DeleteFromDatabaseAsync(int SupplierID)
        {
            using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
            {
                string query = "DELETE FROM Supplier WHERE SupplierID = @SupplierID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@SupplierID", SupplierID);

                await connection.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
                
            }
        }
        public static List<Supplier> GetSupplierDetails(int SupplierID)
        {
            var supplierList = new List<Supplier>();
            string query = "SELECT * FROM Supplier WHERE SupplierID = @SupplierID";
            try
            {
                using (var Connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
                {
                    using (var command = new SqlCommand(query, Connection))
                    {
                        command.Parameters.AddWithValue("@SupplierID", SupplierID);
                        Connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            var supplier = new Supplier()
                            {
                                SuppID =Convert.ToInt32(reader["SupplierID"].ToString()),
                                SupplierName = reader["SupplierName"].ToString(),
                                ContNo = Convert.ToInt32(reader["ContactNumber"].ToString()),
                                ContactEmail = reader["Email"].ToString()
                            };
                            supplierList.Add(supplier);
                        }
                        if (supplierList.Count > 0)
                        {
                            return supplierList;
                        }
                        else
                        {
                            throw new ArgumentException("Record Not Found");
                        }
                        reader.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Error accessing database: " + ex.Message);
            }

            return default;
        }


    }
}
