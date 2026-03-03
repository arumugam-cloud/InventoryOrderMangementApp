using DAL_Layer;
using DALayer;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PresentationLay
{
    public partial class ProductManage : Form
    {

        int ProductID = 0;
        string ProdName = "";
        string SKU = "";
        decimal UnitPrice = 0.0m;
        int QuantityOnHand = 0;
        int ReOrderLevel = 0;
        int SupplierID = 0;
        bool Result = false;
        public ProductManage()
        {
            InitializeComponent();
        }
        private async Task LoadProductDataAsync()
        {
            using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
            {
                string query = "SELECT ProductID, ProductName, SKU, Price, Quantity, ReorderLevel FROM Product";

                DataTable dataTable = new DataTable();

                try
                {
                    await connection.OpenAsync();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        await Task.Run(() => adapter.Fill(dataTable));
                    }

                    DisplayInDataGridView(dataTable);
                    dgvProduct.Columns["ProductID"].ReadOnly = true;
                    dgvProduct.Columns[0].Width = 200;
                    dgvProduct.Columns[1].Width = 200;
                    dgvProduct.Columns[2].Width = 150;
                    dgvProduct.Columns[3].Width = 150;
                    dgvProduct.Columns[4].Width = 150;
                    dgvProduct.Columns[5].Width = 150;
                    dgvProduct.Columns[6].Width = 100;
                    dgvProduct.Columns[7].Width = 100;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }

        private void DisplayInDataGridView(DataTable dataTable)
        {
            dgvProduct.AutoGenerateColumns = false;
            dgvProduct.Columns.Clear();

            DataGridViewTextBoxColumn ProductID = new DataGridViewTextBoxColumn();
            ProductID.Name = "ProductID";
            ProductID.HeaderText = "ProductID";
            ProductID.DataPropertyName = "ProductID";
            dgvProduct.Columns.Add(ProductID);

            DataGridViewTextBoxColumn ProductName = new DataGridViewTextBoxColumn();
            ProductName.Name = "ProductName";
            ProductName.HeaderText = "ProductName";
            ProductName.DataPropertyName = "ProductName";
            dgvProduct.Columns.Add(ProductName);

            DataGridViewTextBoxColumn SKU = new DataGridViewTextBoxColumn();
            SKU.Name = "SKU";
            SKU.HeaderText = "SKU";
            SKU.DataPropertyName = "SKU";
            dgvProduct.Columns.Add(SKU);

            DataGridViewTextBoxColumn Price = new DataGridViewTextBoxColumn();
            Price.Name = "Price";
            Price.HeaderText = "Price";
            Price.DataPropertyName = "Price";
            Price.Visible = true;
            dgvProduct.Columns.Add(Price);

            DataGridViewTextBoxColumn Quantity = new DataGridViewTextBoxColumn();
            Quantity.Name = "Quantity";
            Quantity.HeaderText = "Quantity";
            Quantity.DataPropertyName = "Quantity";
            Quantity.Visible = true;
            dgvProduct.Columns.Add(Quantity);

            DataGridViewTextBoxColumn ReorderLevel = new DataGridViewTextBoxColumn();
            ReorderLevel.Name = "ReorderLevel";
            ReorderLevel.HeaderText = "ReorderLevel";
            ReorderLevel.DataPropertyName = "ReorderLevel";
            ReorderLevel.Visible = true;
            dgvProduct.Columns.Add(ReorderLevel);

            DataGridViewButtonColumn editButtonColumn = new DataGridViewButtonColumn();
            editButtonColumn.Name = "Edit";
            editButtonColumn.HeaderText = "Edit";
            editButtonColumn.Text = "Edit";
            editButtonColumn.UseColumnTextForButtonValue = true;
            editButtonColumn.FlatStyle = FlatStyle.Standard;
            dgvProduct.Columns.Add(editButtonColumn);

            DataGridViewButtonColumn deleteButtonColumn = new DataGridViewButtonColumn();
            deleteButtonColumn.Name = "Delete";
            deleteButtonColumn.HeaderText = "Delete";
            deleteButtonColumn.Text = "Delete";
            deleteButtonColumn.UseColumnTextForButtonValue = true;
            deleteButtonColumn.FlatStyle = FlatStyle.Standard;
            dgvProduct.Columns.Add(deleteButtonColumn);

            dgvProduct.DataSource = dataTable;
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            {
                string BtnSaveClick = "Save";
                bool ResultAvailability;
                ProdName = TxtProductName.Text;
                SKU = TxtSKU.Text;
                UnitPrice = Convert.ToDecimal(TxtUnitPrice.Text);
                QuantityOnHand = Convert.ToInt32(TxtQOH.Text);
                ReOrderLevel = Convert.ToInt32(TxtROL.Text);
                string SupplierName = cbxSupplierName.Text;
                int SupplierID = await GetSupplierIDAsync(SupplierName);

                try
                {
                    var newProduct = new Product(ProductID, ProdName, SKU, UnitPrice, QuantityOnHand, ReOrderLevel, SupplierID);
                    ResultAvailability = CheckAvailability(ProductID);
                    if (ResultAvailability == false)
                    {
                        Result = ProdValidation(newProduct, BtnSaveClick);
                    }
                    else
                    {
                        MessageBox.Show(ProductID + " is already there in the database");
                    }
                    if (Result == true)
                    {
                        MessageBox.Show("Product Added Successfully!");
                        // ClearControls();
                        // refreshDataGVProduct();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error Adding Product: " + ex.Message);
                }
            }

        }

        private async void dgvProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            //if (e.RowIndex < 0) return;

            string colName = dgvProduct.Columns[e.ColumnIndex].Name;
            var row = dgvProduct.Rows[e.RowIndex];
            int recordId = Convert.ToInt32(row.Cells["ProductID"].Value);

            try
            {
                if (colName == "Edit")
                {
                    string ProductName = row.Cells["ProductName"].Value.ToString();
                    int Price = Convert.ToInt32(row.Cells["Price"].Value.ToString());
                    int Quantity = Convert.ToInt32(row.Cells["Quantity"].Value.ToString());
                    int ReorderLevel = Convert.ToInt32(row.Cells["ReorderLevel"].Value.ToString());
                    string SKU = row.Cells["SKU"].Value.ToString();
                    ProductRepo.UpdateProduct(recordId, ProductName, SKU, Price, Quantity, ReorderLevel);
                    MessageBox.Show("Record updated in database.");
                }
                else if (colName == "Delete")
                {
                    var confirm = MessageBox.Show("Delete from database?", "Confirm", MessageBoxButtons.YesNo);
                    if (confirm == DialogResult.Yes)
                    {
                      ProductRepo.DeleteProduct(recordId);
                      dgvProduct.Rows.RemoveAt(e.RowIndex);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}");
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        public static bool CheckAvailability(int? ProdID)
        {
            List<Product> products;
            var result = default(bool);
            try
            {
                if (ProdID is not null)
                {
                    products = GetProductDetails(ProdID);
                    if (products.Count > 0)
                    {
                        result = true;
                    }
                    else
                    {
                        result = false;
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
            string query = "SELECT * FROM Product WHERE ProductID = @ProductID";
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
                        //if (productList.Count > 0)
                        //{
                        return productList;
                        //}
                        //else
                        //{
                        //    throw new ArgumentException("Record Not Found");
                        //}
                        //reader.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Error accessing database: " + ex.Message);
            }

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
            else
            {
                Result = false;
            }
            return Result;
        }

        private async Task SupplierNameAsync()
        {
            string query = "SELECT SupplierID, SupplierName FROM Supplier";

            using (var Connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
            {
                DataTable dataTable = new DataTable();

                try
                {

                    await Connection.OpenAsync();

                    using (SqlCommand command = new SqlCommand(query, Connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            dataTable.Load(reader);
                        }
                    }
                    cbxSupplierName.DataSource = dataTable;
                    cbxSupplierName.DisplayMember = "SupplierName";
                    cbxSupplierName.ValueMember = "SupplierID";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading departments: " + ex.Message);
                }
            }
        }

        public async Task<int> GetSupplierIDAsync(string SupplierName)
        {
            int supplierID = 0;
            string queryString = "SELECT SupplierID FROM Supplier WHERE SupplierName = @SupplierName";

            using (var Connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
            {
                await Connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(queryString, Connection))
                {
                    command.Parameters.AddWithValue("@SupplierName", SupplierName);

                    try
                    {

                        var result = await command.ExecuteScalarAsync();

                        if (result != null)
                        {
                            supplierID = Convert.ToInt32(result.ToString());
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error retrieving supplier name: " + ex.Message);
                        throw;
                    }
                }
            }

            return supplierID;
        }

        private void ProductManage_Load(object sender, EventArgs e)
        {
            SupplierNameAsync();
            LoadProductDataAsync();
            dgvProduct.CellContentClick += new DataGridViewCellEventHandler(dgvProduct_CellContentClick);
        }
    }
}
