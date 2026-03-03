using BLL_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PresentationLay
{
    public partial class MenuItem : Form
    {
        public MenuItem()
        {
            InitializeComponent();
        }

        private void lblProduct_Click(object sender, EventArgs e)
        {
            ProductManage productManage = new ProductManage();
            productManage.Show();
        }

        private void lblSupplier_Click(object sender, EventArgs e)
        {
            SupplierManage suppliermanage = new SupplierManage();
            suppliermanage.Show();
        }

        private void lblCustomer_Click(object sender, EventArgs e)
        {
            CustomerManage customerManage = new CustomerManage();
            customerManage.Show();
        }

        private void lblOrder_Click(object sender, EventArgs e)
        {
            OrderManagement orderManage = new OrderManagement();
            orderManage.Show();
        }
    }
}
