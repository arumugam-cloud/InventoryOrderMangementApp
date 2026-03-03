namespace PresentationLay
{
    partial class CustomerManage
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
            panel1 = new Panel();
            TxtEmail = new TextBox();
            TxtPhone = new TextBox();
            TxtCustomerName = new TextBox();
            rdobtnYes = new RadioButton();
            rdobtnNo = new RadioButton();
            btnSave = new Button();
            btnBack = new Button();
            dgvCustomer = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomer).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(481, 34);
            label1.Name = "label1";
            label1.Size = new Size(326, 38);
            label1.TabIndex = 0;
            label1.Text = "Customer Management";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label2.ForeColor = Color.DarkCyan;
            label2.Location = new Point(389, 172);
            label2.Name = "label2";
            label2.Size = new Size(186, 31);
            label2.TabIndex = 1;
            label2.Text = "Customer Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label3.ForeColor = Color.DarkCyan;
            label3.Location = new Point(405, 244);
            label3.Name = "label3";
            label3.Size = new Size(73, 31);
            label3.TabIndex = 2;
            label3.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label4.ForeColor = Color.DarkCyan;
            label4.Location = new Point(405, 310);
            label4.Name = "label4";
            label4.Size = new Size(82, 31);
            label4.TabIndex = 3;
            label4.Text = "Phone";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label5.ForeColor = Color.DarkCyan;
            label5.Location = new Point(405, 405);
            label5.Name = "label5";
            label5.Size = new Size(104, 31);
            label5.TabIndex = 4;
            label5.Text = "Is Active";
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkCyan;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1269, 120);
            panel1.TabIndex = 5;
            // 
            // TxtEmail
            // 
            TxtEmail.Location = new Point(665, 244);
            TxtEmail.Multiline = true;
            TxtEmail.Name = "TxtEmail";
            TxtEmail.Size = new Size(260, 45);
            TxtEmail.TabIndex = 6;
            // 
            // TxtPhone
            // 
            TxtPhone.Location = new Point(665, 316);
            TxtPhone.Multiline = true;
            TxtPhone.Name = "TxtPhone";
            TxtPhone.Size = new Size(260, 45);
            TxtPhone.TabIndex = 7;
            // 
            // TxtCustomerName
            // 
            TxtCustomerName.Location = new Point(665, 172);
            TxtCustomerName.Multiline = true;
            TxtCustomerName.Name = "TxtCustomerName";
            TxtCustomerName.Size = new Size(260, 45);
            TxtCustomerName.TabIndex = 8;
            // 
            // rdobtnYes
            // 
            rdobtnYes.AutoSize = true;
            rdobtnYes.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            rdobtnYes.Location = new Point(665, 405);
            rdobtnYes.Name = "rdobtnYes";
            rdobtnYes.Size = new Size(69, 35);
            rdobtnYes.TabIndex = 9;
            rdobtnYes.TabStop = true;
            rdobtnYes.Text = "Yes";
            rdobtnYes.UseVisualStyleBackColor = true;
            // 
            // rdobtnNo
            // 
            rdobtnNo.AutoSize = true;
            rdobtnNo.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            rdobtnNo.Location = new Point(808, 405);
            rdobtnNo.Name = "rdobtnNo";
            rdobtnNo.Size = new Size(67, 35);
            rdobtnNo.TabIndex = 10;
            rdobtnNo.TabStop = true;
            rdobtnNo.Text = "No";
            rdobtnNo.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.DarkCyan;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.MintCream;
            btnSave.Location = new Point(1040, 198);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(118, 66);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkCyan;
            btnBack.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.MintCream;
            btnBack.Location = new Point(1040, 293);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(118, 66);
            btnBack.TabIndex = 12;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // dgvCustomer
            // 
            dgvCustomer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomer.Location = new Point(3, 478);
            dgvCustomer.Name = "dgvCustomer";
            dgvCustomer.RowHeadersWidth = 51;
            dgvCustomer.Size = new Size(1365, 287);
            dgvCustomer.TabIndex = 13;
            // 
            // CustomerManage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1298, 792);
            Controls.Add(dgvCustomer);
            Controls.Add(btnBack);
            Controls.Add(btnSave);
            Controls.Add(rdobtnNo);
            Controls.Add(rdobtnYes);
            Controls.Add(TxtCustomerName);
            Controls.Add(TxtPhone);
            Controls.Add(TxtEmail);
            Controls.Add(panel1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            ForeColor = Color.DarkCyan;
            MaximizeBox = false;
            Name = "CustomerManage";
            Text = "CustomerManage";
            Load += CustomerManage_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomer).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Panel panel1;
        private TextBox TxtEmail;
        private TextBox TxtPhone;
        private TextBox TxtCustomerName;
        private RadioButton rdobtnYes;
        private RadioButton rdobtnNo;
        private Button btnSave;
        private Button btnBack;
        private DataGridView dgvCustomer;
    }
}