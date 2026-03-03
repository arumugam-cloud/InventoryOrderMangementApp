using DAL_Layer;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DALayer
{
    public class ProductRepo
    {
        public static bool SaveProduct(Product product)
        {
            try
            {
                using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
                {
                    string Query = "INSERT INTO Product(ProductName, SKU, Price, Quantity, ReOrderLevel, SupplierID) VALUES (@ProductName, @SKU, @UnitPrice, @QuantityOnHand, @ReOrderLevel, @SupplierID)";
                    using (var command = new SqlCommand(Query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductID", product.ProductID);
                        command.Parameters.AddWithValue("@ProductName", product.ProName);
                        command.Parameters.AddWithValue("@SKU", product.SKU);
                        command.Parameters.AddWithValue("@UnitPrice", product.UnitPrice);
                        command.Parameters.AddWithValue("@QuantityOnHand", product.QuantityOnHand);
                        command.Parameters.AddWithValue("@ReOrderLevel", product.ReOrderLevel);
                        command.Parameters.AddWithValue("@SupplierID", product.SupplierID);
                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Error Adding Product: " + ex.Message);
            }
            return true;
        }
        public static bool UpdateProduct(int ProductID, string ProductName, string SKU, int UnitPrice, int QuantityOnHand, int ReOrderLevel )
        {
            var result = default(bool);
            int rowsupdated;
            try
            {
                using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
                {
                    string Query = "UPDATE Product SET ProductName = @ProductName, SKU=@SKU, Price = @UnitPrice, Quantity=@QuantityOnHand, ReOrderLevel=@ReOrderLevel WHERE ProductID = @ProductID";
                    using (var command = new SqlCommand(Query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductID", ProductID);
                        command.Parameters.AddWithValue("@ProductName", ProductName);
                        command.Parameters.AddWithValue("@SKU", SKU);
                        command.Parameters.AddWithValue("@UnitPrice", UnitPrice);
                        command.Parameters.AddWithValue("@QuantityOnHand", QuantityOnHand);
                        command.Parameters.AddWithValue("@ReOrderLevel", ReOrderLevel);
                        connection.Open();
                        rowsupdated = command.ExecuteNonQuery();
                        if (rowsupdated > 0)
                        {
                            result = true;
                        }
                        else
                        {
                            result = false;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
               throw new ArgumentException("Error Updating Product: " + ex.Message);
            }
            return result;
        }
        public static bool DeleteProduct(int ? ProductID)
        {
            var result = default(bool);
            int rowsDeleted;
            try
            {
                using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
                {
                    string Query = "DELETE FROM Product WHERE ProductID = @ProductID";
                    using (var command = new SqlCommand(Query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductID", ProductID);

                        connection.Open();
                        rowsDeleted = command.ExecuteNonQuery();
                        if (rowsDeleted > 0)
                        {
                            result = true;
                        }
                        else
                        {
                            result = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
               throw new ArgumentException("Error Deleting Product: " + ex.Message);
            }
            return result;
        }
       

    }
}
