using BLL_Layer;
using DAL_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PresentationLay
{
    public partial class CustomerManage : Form
    {
        public CustomerManage()
        {
            InitializeComponent();
        }
        int CustomerID = 0;
        string CustomerName = "";
        string Email = "";
        string Phone = "";
        string isActive = "";
        bool Result;
        private void CustomerManage_Load(object sender, EventArgs e)
        {
            LoadcustomerDataAsync();
            dgvCustomer.CellContentClick += new DataGridViewCellEventHandler(dgvCustomer_CellContentClick);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string BtnSaveClick = "Save";
            bool ResultAvailability;

            CustomerName = TxtCustomerName.Text;
            Email = TxtEmail.Text;
            Phone = TxtPhone.Text;
            if (rdobtnYes.Checked)
            {
                isActive = "Yes";
            }
            else
            {
                isActive = "No";
            }
            try
            {
                var newCustomer = new Customer(CustomerID, CustomerName, Email, Phone, isActive);
                Result = CustomerValidation.CustValidation(newCustomer, BtnSaveClick);
                if (Result == true)
                {
                    MessageBox.Show("Customer Added Successfully!");
                    LoadcustomerDataAsync();
                    ClearControls();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Adding Customer: " + ex.Message);
            }
        }
        public void ClearControls()
        {
            TxtCustomerName.Text = "";
            TxtEmail.Text = "";
            TxtPhone.Text = "";
            rdobtnYes.Checked = false;
            rdobtnNo.Checked = false;
        }

        private async Task LoadcustomerDataAsync()
        {
            using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
            {
                string query = "SELECT CustomerID, CustomerName, Email, Phone, IsActive FROM Customer";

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
                    dgvCustomer.Columns["CustomerID"].ReadOnly = true;
                    dgvCustomer.Columns[0].Width = 200;
                    dgvCustomer.Columns[1].Width = 250;
                    dgvCustomer.Columns[2].Width = 250;
                    dgvCustomer.Columns[3].Width = 250;
                    dgvCustomer.Columns[4].Width = 150;
                    dgvCustomer.Columns[5].Width = 150;
                    dgvCustomer.Columns[6].Width = 150;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }
        private void DisplayInDataGridView(DataTable dataTable)
        {
            dgvCustomer.AutoGenerateColumns = false;
            dgvCustomer.Columns.Clear();

            DataGridViewTextBoxColumn CustomerID = new DataGridViewTextBoxColumn();
            CustomerID.Name = "CustomerID";
            CustomerID.HeaderText = "CustomerID";
            CustomerID.DataPropertyName = "CustomerID";
            dgvCustomer.Columns.Add(CustomerID);

            DataGridViewTextBoxColumn CustomerName = new DataGridViewTextBoxColumn();
            CustomerName.Name = "CustomerName";
            CustomerName.HeaderText = "CustomerName";
            CustomerName.DataPropertyName = "CustomerName";
            dgvCustomer.Columns.Add(CustomerName);

            DataGridViewTextBoxColumn Email = new DataGridViewTextBoxColumn();
            Email.Name = "Email";
            Email.HeaderText = "Email";
            Email.DataPropertyName = "Email";
            dgvCustomer.Columns.Add(Email);

            DataGridViewTextBoxColumn Phone = new DataGridViewTextBoxColumn();
            Phone.Name = "Phone";
            Phone.HeaderText = "Phone";
            Phone.DataPropertyName = "Phone";
            Phone.Visible = true;
            dgvCustomer.Columns.Add(Phone);

            DataGridViewTextBoxColumn IsActive = new DataGridViewTextBoxColumn();
            IsActive.Name = "IsActive";
            IsActive.HeaderText = "IsActive";
            IsActive.DataPropertyName = "IsActive";
            IsActive.Visible = true;
            dgvCustomer.Columns.Add(IsActive);

            DataGridViewButtonColumn editButtonColumn = new DataGridViewButtonColumn();
            editButtonColumn.Name = "Edit";
            editButtonColumn.HeaderText = "Edit";
            editButtonColumn.Text = "Edit";
            editButtonColumn.UseColumnTextForButtonValue = true;
            editButtonColumn.FlatStyle = FlatStyle.Standard;
            dgvCustomer.Columns.Add(editButtonColumn);

            DataGridViewButtonColumn deleteButtonColumn = new DataGridViewButtonColumn();
            deleteButtonColumn.Name = "Delete";
            deleteButtonColumn.HeaderText = "Delete";
            deleteButtonColumn.Text = "Delete";
            deleteButtonColumn.UseColumnTextForButtonValue = true;
            deleteButtonColumn.FlatStyle = FlatStyle.Standard;
            dgvCustomer.Columns.Add(deleteButtonColumn);

            dgvCustomer.DataSource = dataTable;
        }
        private async void dgvCustomer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            //if (e.RowIndex < 0) return;

            string colName = dgvCustomer.Columns[e.ColumnIndex].Name;
            var row = dgvCustomer.Rows[e.RowIndex];
            int recordId = Convert.ToInt32(row.Cells["CustomerID"].Value);

            try
            {
                if (colName == "Edit")
                {
                    string CustomerName = row.Cells["CustomerName"].Value.ToString();
                    string Email = row.Cells["Email"].Value.ToString();
                    string Phone = row.Cells["Phone"].Value.ToString();
                    string IsActive = row.Cells["IsAcive"].Value.ToString();
                    CustomerRepo.UpdateDatabaseAsync(recordId, CustomerName, Email, Phone, IsActive);
                    MessageBox.Show("Record updated in database.");
                }
                else if (colName == "Delete")
                {
                    var confirm = MessageBox.Show("Delete from database?", "Confirm", MessageBoxButtons.YesNo);
                    if (confirm == DialogResult.Yes)
                    {
                        CustomerRepo.DeleteFromDatabaseAsync(recordId);
                        dgvCustomer.Rows.RemoveAt(e.RowIndex);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}");
            }
        }

    }
}
