namespace PresentationLay
{
    partial class MenuItem
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuItem));
            panel1 = new Panel();
            lblOrder = new Label();
            pictureBox4 = new PictureBox();
            lblCustomer = new Label();
            pictureBox3 = new PictureBox();
            lblSupplier = new Label();
            lblProduct = new Label();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(lblOrder);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(lblCustomer);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(lblSupplier);
            panel1.Controls.Add(lblProduct);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(1, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 167);
            panel1.TabIndex = 1;
            // 
            // lblOrder
            // 
            lblOrder.AutoSize = true;
            lblOrder.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrder.ForeColor = Color.DarkCyan;
            lblOrder.Location = new Point(422, 128);
            lblOrder.Name = "lblOrder";
            lblOrder.Size = new Size(75, 31);
            lblOrder.TabIndex = 7;
            lblOrder.Text = "Order";
            lblOrder.Click += lblOrder_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(403, 3);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(125, 122);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 6;
            pictureBox4.TabStop = false;
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCustomer.ForeColor = Color.DarkCyan;
            lblCustomer.Location = new Point(280, 128);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(117, 31);
            lblCustomer.TabIndex = 5;
            lblCustomer.Text = "Customer";
            lblCustomer.Click += lblCustomer_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(272, 3);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(125, 122);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            // 
            // lblSupplier
            // 
            lblSupplier.AutoSize = true;
            lblSupplier.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSupplier.ForeColor = Color.DarkCyan;
            lblSupplier.Location = new Point(141, 128);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(104, 31);
            lblSupplier.TabIndex = 3;
            lblSupplier.Text = "Supplier";
            lblSupplier.Click += lblSupplier_Click;
            // 
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProduct.ForeColor = Color.DarkCyan;
            lblProduct.Location = new Point(12, 128);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(99, 31);
            lblProduct.TabIndex = 2;
            lblProduct.Text = "Product";
            lblProduct.Click += lblProduct_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(141, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(125, 122);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(135, 125);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // MenuItem
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            MaximizeBox = false;
            Name = "MenuItem";
            Text = "MenuItem";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Label lblProduct;
        private Label lblSupplier;
        private Label lblCustomer;
        private PictureBox pictureBox3;
        private Label lblOrder;
        private PictureBox pictureBox4;
    }
}