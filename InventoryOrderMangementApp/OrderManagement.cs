using BLL_Layer;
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
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PresentationLay
{
    public partial class OrderManagement : Form
    {
        public OrderManagement()
        {
            InitializeComponent();
        }
        
        int OrderID = 0;
        string OrderDate = "";
        string CustomerName = "";
        int TotalAmount = 0;
        int CustomerID = 0;
        string OrderStatus = "";
        bool Result;
        private void OrderManagement_Load(object sender, EventArgs e)
        {
            CustomerNameAsync();
            LoadOrderDataAsync();
            dgvOrder.CellContentClick += new DataGridViewCellEventHandler(dgvOrder_CellContentClick);
        }
        private async void dgvOrder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            //if (e.RowIndex < 0) return;

            string colName = dgvOrder.Columns[e.ColumnIndex].Name;
            var row = dgvOrder.Rows[e.RowIndex];
            int recordId = Convert.ToInt32(row.Cells["OrderID"].Value);

            try
            {
                if (colName == "Edit")
                {
                    int OrderID = Convert.ToInt32(row.Cells["OrderID"].Value.ToString());
                    string OrderDate = row.Cells["OrderDate"].Value.ToString();
                    string OrderStatus = row.Cells["OrderStatus"].Value.ToString();
                    int TotalAmount = Convert.ToInt32(row.Cells["TotalAmount"].Value.ToString());
                    int CustomerID = Convert.ToInt32(row.Cells["CustomerID"].Value.ToString());
                    OrderRepo.UpdateDatabaseAsync(OrderID, OrderDate, OrderStatus, TotalAmount, CustomerID);
                    MessageBox.Show("Record updated in database.");
                }
                else if (colName == "Delete")
                {
                    var confirm = MessageBox.Show("Delete from database?", "Confirm", MessageBoxButtons.YesNo);
                    if (confirm == DialogResult.Yes)
                    {
                        OrderRepo.DeleteFromDatabaseAsync(recordId);
                        dgvOrder.Rows.RemoveAt(e.RowIndex);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }
        private async void button1_Click(object sender, EventArgs e)
        {
            string BtnSaveClick = "Save";
            bool ResultAvailability;
            OrderDate = dTPOrderDate.Text;
            OrderStatus = TxtOrderStatus.Text;
            TotalAmount = Convert.ToInt32(TxtTotalAmount.Text);
            string CustomerName = cbxCustomerID.Text;
            int CustomerID = await GetCustomerIDAsync(CustomerName);

            try
            {
                var newOrder = new Order(OrderID, OrderDate, TotalAmount, CustomerID, OrderStatus);
                Result = OrderValidation.OrdValidation(newOrder, BtnSaveClick);
                if (Result == true)
                {
                    MessageBox.Show("Order Added Successfully!");
                    LoadOrderDataAsync();
                    ClearControls();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Adding Order: " + ex.Message);
            }
        }
        public void ClearControls()
        {
            
            TxtOrderStatus.Text = "";
            TxtTotalAmount.Text = "";
            
        }
        private async Task LoadOrderDataAsync()
        {
            using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
            {
                string query = "SELECT OrderID, OrderDate, OrderStatus,TotalAmount,CustomerID  FROM OrderManage";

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
                    dgvOrder.Columns["OrderID"].ReadOnly = true;
                    dgvOrder.Columns["CustomerID"].ReadOnly = true;
                    dgvOrder.Columns[0].Width = 200;
                    dgvOrder.Columns[1].Width = 250;
                    dgvOrder.Columns[2].Width = 250;
                    dgvOrder.Columns[3].Width = 250;
                    dgvOrder.Columns[4].Width = 150;
                    dgvOrder.Columns[5].Width = 150;
                    dgvOrder.Columns[6].Width = 150;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }
        private void DisplayInDataGridView(DataTable dataTable)
        {
            dgvOrder.AutoGenerateColumns = false;
            dgvOrder.Columns.Clear();

            DataGridViewTextBoxColumn OrderID = new DataGridViewTextBoxColumn();
            OrderID.Name = "OrderID";
            OrderID.HeaderText = "OrderID";
            OrderID.DataPropertyName = "OrderID";
            dgvOrder.Columns.Add(OrderID);

            DataGridViewTextBoxColumn OrderDate = new DataGridViewTextBoxColumn();
            OrderDate.Name = "OrderDate";
            OrderDate.HeaderText = "OrderDate";
            OrderDate.DataPropertyName = "OrderDate";
            dgvOrder.Columns.Add(OrderDate);

            DataGridViewTextBoxColumn CustomerName = new DataGridViewTextBoxColumn();
            CustomerName.Name = "CustomerName";
            CustomerName.HeaderText = "CustomerName";
            CustomerName.DataPropertyName = "CustomerName";
            dgvOrder.Columns.Add(CustomerName);

            DataGridViewTextBoxColumn TotalAmount = new DataGridViewTextBoxColumn();
            TotalAmount.Name = "TotalAmount";
            TotalAmount.HeaderText = "TotalAmount";
            TotalAmount.DataPropertyName = "TotalAmount";
            TotalAmount.Visible = true;
            dgvOrder.Columns.Add(TotalAmount);

            DataGridViewTextBoxColumn CustomerID = new DataGridViewTextBoxColumn();
            CustomerID.Name = "CustomerID";
            CustomerID.HeaderText = "CustomerID";
            CustomerID.DataPropertyName = "CustomerID";
            CustomerID.Visible = true;
            dgvOrder.Columns.Add(CustomerID);

            DataGridViewTextBoxColumn OrderStatus = new DataGridViewTextBoxColumn();
            OrderStatus.Name = "OrderStatus";
            OrderStatus.HeaderText = "OrderStatus";
            OrderStatus.DataPropertyName = "OrderStatus";
            OrderStatus.Visible = true;
            dgvOrder.Columns.Add(OrderStatus);


            DataGridViewButtonColumn editButtonColumn = new DataGridViewButtonColumn();
            editButtonColumn.Name = "Edit";
            editButtonColumn.HeaderText = "Edit";
            editButtonColumn.Text = "Edit";
            editButtonColumn.UseColumnTextForButtonValue = true;
            editButtonColumn.FlatStyle = FlatStyle.Standard;
            dgvOrder.Columns.Add(editButtonColumn);

            DataGridViewButtonColumn deleteButtonColumn = new DataGridViewButtonColumn();
            deleteButtonColumn.Name = "Delete";
            deleteButtonColumn.HeaderText = "Delete";
            deleteButtonColumn.Text = "Delete";
            deleteButtonColumn.UseColumnTextForButtonValue = true;
            deleteButtonColumn.FlatStyle = FlatStyle.Standard;
            dgvOrder.Columns.Add(deleteButtonColumn);

            dgvOrder.DataSource = dataTable;
        }
        private async Task CustomerNameAsync()
        {
            string query = "SELECT CustomerID, CustomerName FROM Customer";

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
                    cbxCustomerID.DataSource = dataTable;
                    cbxCustomerID.DisplayMember = "CustomerName";
                    cbxCustomerID.ValueMember = "CustomerID";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading Customer: " + ex.Message);
                }
            }
        }

        public async Task<int> GetCustomerIDAsync(string CustomerName)
        {
            int CustomerID = 0;
            string queryString = "SELECT CustomerID FROM Customer WHERE CustomerName = @CustomerName";

            using (var Connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
            {
                await Connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(queryString, Connection))
                {
                    command.Parameters.AddWithValue("@CustomerName", CustomerName);

                    try
                    {

                        var result = await command.ExecuteScalarAsync();

                        if (result != null)
                        {
                            CustomerID = Convert.ToInt32(result.ToString());
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error retrieving customer name: " + ex.Message);
                        throw;
                    }
                }
            }

            return CustomerID;
        }


        private void cbxCustomerID_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
