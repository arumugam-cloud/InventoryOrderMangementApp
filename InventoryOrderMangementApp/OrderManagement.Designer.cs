namespace PresentationLay
{
    partial class OrderManagement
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
            panel1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            TxtOrderStatus = new TextBox();
            dTPOrderDate = new DateTimePicker();
            TxtTotalAmount = new TextBox();
            cbxCustomerID = new ComboBox();
            dgvOrder = new DataGridView();
            btnSave = new Button();
            btnBack = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkCyan;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1271, 96);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(420, 28);
            label1.Name = "label1";
            label1.Size = new Size(275, 38);
            label1.TabIndex = 1;
            label1.Text = "Order Management";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkCyan;
            label2.Location = new Point(369, 155);
            label2.Name = "label2";
            label2.Size = new Size(117, 28);
            label2.TabIndex = 1;
            label2.Text = "Order Date";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkCyan;
            label3.Location = new Point(357, 227);
            label3.Name = "label3";
            label3.Size = new Size(131, 28);
            label3.TabIndex = 2;
            label3.Text = "Order Status";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkCyan;
            label4.Location = new Point(357, 303);
            label4.Name = "label4";
            label4.Size = new Size(141, 28);
            label4.TabIndex = 3;
            label4.Text = "Total Amount";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkCyan;
            label5.Location = new Point(357, 380);
            label5.Name = "label5";
            label5.Size = new Size(164, 28);
            label5.TabIndex = 4;
            label5.Text = "Customer Name";
            // 
            // TxtOrderStatus
            // 
            TxtOrderStatus.Location = new Point(549, 227);
            TxtOrderStatus.Multiline = true;
            TxtOrderStatus.Name = "TxtOrderStatus";
            TxtOrderStatus.Size = new Size(250, 34);
            TxtOrderStatus.TabIndex = 6;
            // 
            // dTPOrderDate
            // 
            dTPOrderDate.Location = new Point(549, 155);
            dTPOrderDate.Name = "dTPOrderDate";
            dTPOrderDate.Size = new Size(250, 27);
            dTPOrderDate.TabIndex = 7;
            // 
            // TxtTotalAmount
            // 
            TxtTotalAmount.Location = new Point(549, 307);
            TxtTotalAmount.Multiline = true;
            TxtTotalAmount.Name = "TxtTotalAmount";
            TxtTotalAmount.Size = new Size(250, 34);
            TxtTotalAmount.TabIndex = 8;
            // 
            // cbxCustomerID
            // 
            cbxCustomerID.FormattingEnabled = true;
            cbxCustomerID.Location = new Point(549, 380);
            cbxCustomerID.Name = "cbxCustomerID";
            cbxCustomerID.Size = new Size(252, 28);
            cbxCustomerID.TabIndex = 9;
            cbxCustomerID.SelectedIndexChanged += cbxCustomerID_SelectedIndexChanged;
            // 
            // dgvOrder
            // 
            dgvOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrder.Location = new Point(0, 480);
            dgvOrder.Name = "dgvOrder";
            dgvOrder.RowHeadersWidth = 51;
            dgvOrder.Size = new Size(1271, 274);
            dgvOrder.TabIndex = 13;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.DarkCyan;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSave.ForeColor = Color.MintCream;
            btnSave.Location = new Point(929, 185);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(142, 54);
            btnSave.TabIndex = 14;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += button1_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkCyan;
            btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnBack.ForeColor = Color.MintCream;
            btnBack.Location = new Point(929, 277);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(142, 54);
            btnBack.TabIndex = 15;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += button2_Click;
            // 
            // OrderManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1269, 756);
            Controls.Add(btnBack);
            Controls.Add(btnSave);
            Controls.Add(dgvOrder);
            Controls.Add(cbxCustomerID);
            Controls.Add(TxtTotalAmount);
            Controls.Add(dTPOrderDate);
            Controls.Add(TxtOrderStatus);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            ForeColor = Color.DarkCyan;
            MaximizeBox = false;
            Name = "OrderManagement";
            Text = "OrderManagement";
            Load += OrderManagement_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox TxtOrderStatus;
        private DateTimePicker dTPOrderDate;
        private TextBox TxtTotalAmount;
        private ComboBox cbxCustomerID;
        private DataGridView dgvOrder;
        private Button btnSave;
        private Button btnBack;
    }
}