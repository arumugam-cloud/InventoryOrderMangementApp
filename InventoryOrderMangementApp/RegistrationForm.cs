using PresentationLay;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BLL_Layer
{
    public partial class RegistrationForm : Form
    {
        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            //ProductManage productManage = new ProductManage();
            //productManage.Show();
            //SupplierManage supplierManage = new SupplierManage();
            // supplierManage.Show();
            PresentationLay.MenuItem menuItem = new PresentationLay.MenuItem();
            menuItem.Show();
        }

        private void RegistrationForm_Load(object sender, EventArgs e)
        {

        }
    }
}
