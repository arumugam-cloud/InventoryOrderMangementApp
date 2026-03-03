using DAL_Layer;
using BLL_Layer;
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
    public partial class SupplierManage : Form
    {
        public SupplierManage()
        {
            InitializeComponent();
        }
        int ContactNumber = 0;
        int SupplierID = 0;
        string SupplierName = "";
        string ContactEmail = "";
        bool Result;
        private void btnSave_Click(object sender, EventArgs e)
        {
            string BtnSaveClick = "Save";
            bool ResultAvailability;

            SupplierName = TxtSupplierName.Text;
            ContactNumber = Convert.ToInt32(TxtContactNumber.Text);
            ContactEmail = TxtContactEmail.Text;

            try
            {
                var newSupplier = new Supplier(SupplierID, SupplierName, ContactNumber, ContactEmail);
                Result = SupplierValidation.SuppValidation(newSupplier, BtnSaveClick);
                if (Result == true)
                {
                    MessageBox.Show("Supplier Added Successfully!");
                    LoadSupplierDataAsync();
                    ClearControls();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Adding Supplier: " + ex.Message);
            }
        }

        public void ClearControls()
        {
            TxtSupplierName.Text = "";
            TxtContactEmail.Text = "";
            TxtContactNumber.Text = "";
        }

        private async Task LoadSupplierDataAsync()
        {
            using (var connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString))
            {
                string query = "SELECT SupplierID, SupplierName, ContactNumber, Email FROM Supplier";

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
                    dgvSupplier.Columns["SupplierID"].ReadOnly = true;
                    dgvSupplier.Columns[0].Width = 200;
                    dgvSupplier.Columns[1].Width = 250;
                    dgvSupplier.Columns[2].Width = 250;
                    dgvSupplier.Columns[3].Width = 250;
                    dgvSupplier.Columns[4].Width = 150;
                    dgvSupplier.Columns[5].Width = 150;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }
        private void DisplayInDataGridView(DataTable dataTable)
        {
            dgvSupplier.AutoGenerateColumns = false;
            dgvSupplier.Columns.Clear();

            DataGridViewTextBoxColumn SupplierID = new DataGridViewTextBoxColumn();
            SupplierID.Name = "SupplierID";
            SupplierID.HeaderText = "SupplierID";
            SupplierID.DataPropertyName = "SupplierID";
            dgvSupplier.Columns.Add(SupplierID);

            DataGridViewTextBoxColumn SupplierName = new DataGridViewTextBoxColumn();
            SupplierName.Name = "SupplierName";
            SupplierName.HeaderText = "SupplierName";
            SupplierName.DataPropertyName = "SupplierName";
            dgvSupplier.Columns.Add(SupplierName);

            DataGridViewTextBoxColumn ContactNumber = new DataGridViewTextBoxColumn();
            ContactNumber.Name = "ContactNumber";
            ContactNumber.HeaderText = "ContactNumber";
            ContactNumber.DataPropertyName = "ContactNumber";
            dgvSupplier.Columns.Add(ContactNumber);

            DataGridViewTextBoxColumn Email = new DataGridViewTextBoxColumn();
            Email.Name = "Email";
            Email.HeaderText = "Email";
            Email.DataPropertyName = "Email";
            Email.Visible = true;
            dgvSupplier.Columns.Add(Email);

            DataGridViewButtonColumn editButtonColumn = new DataGridViewButtonColumn();
            editButtonColumn.Name = "Edit";
            editButtonColumn.HeaderText = "Edit";
            editButtonColumn.Text = "Edit";
            editButtonColumn.UseColumnTextForButtonValue = true;
            editButtonColumn.FlatStyle = FlatStyle.Standard;
            dgvSupplier.Columns.Add(editButtonColumn);

            DataGridViewButtonColumn deleteButtonColumn = new DataGridViewButtonColumn();
            deleteButtonColumn.Name = "Delete";
            deleteButtonColumn.HeaderText = "Delete";
            deleteButtonColumn.Text = "Delete";
            deleteButtonColumn.UseColumnTextForButtonValue = true;
            deleteButtonColumn.FlatStyle = FlatStyle.Standard;
            dgvSupplier.Columns.Add(deleteButtonColumn);

            dgvSupplier.DataSource = dataTable;
        }
        private async void dgvSupplier_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            //if (e.RowIndex < 0) return;

            string colName = dgvSupplier.Columns[e.ColumnIndex].Name;
            var row = dgvSupplier.Rows[e.RowIndex];
            int recordId = Convert.ToInt32(row.Cells["SupplierID"].Value);

            try
            {
                if (colName == "Edit")
                {
                    string SupplierName = row.Cells["SupplierName"].Value.ToString();
                    int ContactNumber = Convert.ToInt32(row.Cells["ContactNumber"].Value.ToString());
                    string Email = row.Cells["Email"].Value.ToString();
                    SupplierRepo.UpdateDatabaseAsync(recordId, SupplierName, ContactNumber, Email);
                    MessageBox.Show("Record updated in database.");
                }
                else if (colName == "Delete")
                {
                    var confirm = MessageBox.Show("Delete from database?", "Confirm", MessageBoxButtons.YesNo);
                    if (confirm == DialogResult.Yes)
                    {
                        SupplierRepo.DeleteFromDatabaseAsync(recordId);
                        dgvSupplier.Rows.RemoveAt(e.RowIndex);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}");
            }
        }

        private void SupplierManage_Load(object sender, EventArgs e)
        {
            LoadSupplierDataAsync();
            dgvSupplier.CellContentClick += new DataGridViewCellEventHandler(dgvSupplier_CellContentClick);
        }

        private void dgvSupplier_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
