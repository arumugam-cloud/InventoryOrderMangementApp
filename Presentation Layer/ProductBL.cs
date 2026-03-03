
using Services;
using Microsoft.Data.SqlClient;
using DALayer;
using System.Drawing;
using System.Windows;


namespace BLL_Layer
{
    public class ProductBL
    {
        public static bool CheckAvailability(int? ProdID)
        {
            List<Product> products;
            var result = default(bool);
            try
            {
                if (ProdID is not null)
                {
                    products = GetProductDetails(ProdID);
                    if (products is not null)
                    {
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Error Displaying Product" + ex.Message);
            }
            return result;
        }
        public static List<Product> GetProductDetails(int? ProductID)
        {
            var productList = new List<Product>();
            string query = "SELECT * FROM ProductManage WHERE ProductID = @ProductID";
            try
            {
                using (var Connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
                {
                    using (var command = new SqlCommand(query, Connection))
                    {
                        command.Parameters.AddWithValue("@ProductID", ProductID);
                        Connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        while (reader.Read())
                        {
                            var product = new Product()
                            {
                                ProductID = Convert.ToInt32(reader["ProductID"].ToString()),
                                ProName = reader["ProductName"].ToString(),
                                SKU = reader["SKU"].ToString(),
                                UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                                QuantityOnHand = Convert.ToInt32(reader["QuantityOnHand"]),
                                ReOrderLevel = Convert.ToInt32(reader["ReOrderLevel"]),
                                SupplierID = Convert.ToInt32(reader["SupplierID"].ToString())
                            };
                            productList.Add(product);
                        }
                        if (productList.Count > 0)
                        {
                            return productList;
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

        public static bool ProdValidation(Product product, string btnClick)
        {
            bool EmptyCheck, ZeroCheck, Result;

            if (product.ReOrderLevel <= 0 | product.QuantityOnHand <= 0)
            {
                throw new Exception("ReOrderlevel, QuantityOnHand must be greater than zero.");
            }
            else
            {
                ZeroCheck = true;
            }

            if (ZeroCheck == true & btnClick == "Save")
            {
                Result = ProductRepo.SaveProduct(product);
            }
            else if (ZeroCheck == true & btnClick == "Update")
            {
                Result = ProductRepo.UpdateProduct(product);
            }
            else if (ZeroCheck == true & btnClick == "Delete")
            {
                Result = ProductRepo.DeleteProduct(product.ProductID);
            }
            else
            {
                Result = false;
            }
            return Result;
        }



    }
}


