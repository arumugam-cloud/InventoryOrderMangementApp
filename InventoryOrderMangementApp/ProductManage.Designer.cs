namespace PresentationLay
{
    partial class ProductManage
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            TxtProductName = new TextBox();
            TxtSKU = new TextBox();
            TxtUnitPrice = new TextBox();
            TxtQOH = new TextBox();
            TxtROL = new TextBox();
            BtnSave = new Button();
            button3 = new Button();
            dgvProduct = new DataGridView();
            label7 = new Label();
            panel1 = new Panel();
            cbxSupplierName = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvProduct).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(432, 30);
            label1.Name = "label1";
            label1.Size = new Size(247, 31);
            label1.TabIndex = 0;
            label1.Text = "Product Management";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.DarkCyan;
            label2.Location = new Point(232, 121);
            label2.Name = "label2";
            label2.Size = new Size(142, 28);
            label2.TabIndex = 1;
            label2.Text = "ProductName";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.DarkCyan;
            label3.Location = new Point(232, 197);
            label3.Name = "label3";
            label3.Size = new Size(50, 28);
            label3.TabIndex = 2;
            label3.Text = "SKU";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.DarkCyan;
            label4.Location = new Point(232, 265);
            label4.Name = "label4";
            label4.Size = new Size(59, 28);
            label4.TabIndex = 3;
            label4.Text = "Price";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.DarkCyan;
            label5.Location = new Point(232, 341);
            label5.Name = "label5";
            label5.Size = new Size(95, 28);
            label5.TabIndex = 4;
            label5.Text = "Quantity";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.DarkCyan;
            label6.Location = new Point(232, 414);
            label6.Name = "label6";
            label6.Size = new Size(142, 28);
            label6.TabIndex = 5;
            label6.Text = "Reorder Level";
            // 
            // TxtProductName
            // 
            TxtProductName.Location = new Point(457, 121);
            TxtProductName.Multiline = true;
            TxtProductName.Name = "TxtProductName";
            TxtProductName.Size = new Size(223, 47);
            TxtProductName.TabIndex = 6;
            // 
            // TxtSKU
            // 
            TxtSKU.Location = new Point(457, 197);
            TxtSKU.Multiline = true;
            TxtSKU.Name = "TxtSKU";
            TxtSKU.Size = new Size(223, 47);
            TxtSKU.TabIndex = 7;
            TxtSKU.TextChanged += textBox2_TextChanged;
            // 
            // TxtUnitPrice
            // 
            TxtUnitPrice.Location = new Point(457, 265);
            TxtUnitPrice.Multiline = true;
            TxtUnitPrice.Name = "TxtUnitPrice";
            TxtUnitPrice.Size = new Size(223, 47);
            TxtUnitPrice.TabIndex = 8;
            // 
            // TxtQOH
            // 
            TxtQOH.Location = new Point(457, 341);
            TxtQOH.Multiline = true;
            TxtQOH.Name = "TxtQOH";
            TxtQOH.Size = new Size(223, 47);
            TxtQOH.TabIndex = 9;
            // 
            // TxtROL
            // 
            TxtROL.Location = new Point(457, 414);
            TxtROL.Multiline = true;
            TxtROL.Name = "TxtROL";
            TxtROL.Size = new Size(223, 47);
            TxtROL.TabIndex = 10;
            // 
            // BtnSave
            // 
            BtnSave.BackColor = Color.DarkCyan;
            BtnSave.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnSave.ForeColor = SystemColors.ButtonHighlight;
            BtnSave.Location = new Point(799, 217);
            BtnSave.Name = "BtnSave";
            BtnSave.Size = new Size(133, 67);
            BtnSave.TabIndex = 11;
            BtnSave.Text = "Save";
            BtnSave.UseVisualStyleBackColor = false;
            BtnSave.Click += BtnSave_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.DarkCyan;
            button3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            button3.ForeColor = SystemColors.ButtonHighlight;
            button3.Location = new Point(799, 361);
            button3.Name = "button3";
            button3.Size = new Size(133, 67);
            button3.TabIndex = 14;
            button3.Text = "Back";
            button3.UseVisualStyleBackColor = false;
            // 
            // dgvProduct
            // 
            dgvProduct.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProduct.Location = new Point(1, 579);
            dgvProduct.Name = "dgvProduct";
            dgvProduct.RowHeadersWidth = 51;
            dgvProduct.Size = new Size(1245, 314);
            dgvProduct.TabIndex = 15;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DarkCyan;
            label7.Location = new Point(228, 485);
            label7.Name = "label7";
            label7.Size = new Size(146, 28);
            label7.TabIndex = 16;
            label7.Text = "SupplierName";
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkCyan;
            panel1.Controls.Add(label1);
            panel1.ForeColor = Color.DarkCyan;
            panel1.Location = new Point(1, -3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1245, 92);
            panel1.TabIndex = 17;
            // 
            // cbxSupplierName
            // 
            cbxSupplierName.FormattingEnabled = true;
            cbxSupplierName.ItemHeight = 20;
            cbxSupplierName.Location = new Point(457, 499);
            cbxSupplierName.Name = "cbxSupplierName";
            cbxSupplierName.Size = new Size(223, 28);
            cbxSupplierName.TabIndex = 18;
            // 
            // ProductManage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1248, 878);
            Controls.Add(cbxSupplierName);
            Controls.Add(panel1);
            Controls.Add(label7);
            Controls.Add(dgvProduct);
            Controls.Add(button3);
            Controls.Add(BtnSave);
            Controls.Add(TxtROL);
            Controls.Add(TxtQOH);
            Controls.Add(TxtUnitPrice);
            Controls.Add(TxtSKU);
            Controls.Add(TxtProductName);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            MaximizeBox = false;
            Name = "ProductManage";
            Text = "ProductManage";
            Load += ProductManage_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProduct).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox TxtProductName;
        private TextBox TxtSKU;
        private TextBox TxtUnitPrice;
        private TextBox TxtQOH;
        private TextBox TxtROL;
        private Button BtnSave;
        private Button button3;
        private DataGridView dgvProduct;
        private Label label7;
        private Panel panel1;
        private ComboBox cbxSupplierName;
    }
}