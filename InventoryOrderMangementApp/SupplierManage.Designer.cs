namespace PresentationLay
{
    partial class SupplierManage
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
            TxtSupplierName = new TextBox();
            TxtContactNumber = new TextBox();
            TxtContactEmail = new TextBox();
            btnSave = new Button();
            btnBack = new Button();
            dgvSupplier = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSupplier).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkCyan;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1492, 150);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(364, 53);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(252, 31);
            label1.TabIndex = 0;
            label1.Text = "Supplier Management";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.DarkCyan;
            label2.Location = new Point(121, 228);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(146, 28);
            label2.TabIndex = 1;
            label2.Text = "SupplierName";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.DarkCyan;
            label3.Location = new Point(121, 300);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(113, 28);
            label3.TabIndex = 2;
            label3.Text = "ContactNo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.DarkCyan;
            label4.Location = new Point(131, 377);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(64, 28);
            label4.TabIndex = 3;
            label4.Text = "Email";
            // 
            // TxtSupplierName
            // 
            TxtSupplierName.Location = new Point(406, 225);
            TxtSupplierName.Multiline = true;
            TxtSupplierName.Name = "TxtSupplierName";
            TxtSupplierName.Size = new Size(288, 49);
            TxtSupplierName.TabIndex = 4;
            // 
            // TxtContactNumber
            // 
            TxtContactNumber.Location = new Point(406, 300);
            TxtContactNumber.Multiline = true;
            TxtContactNumber.Name = "TxtContactNumber";
            TxtContactNumber.Size = new Size(288, 49);
            TxtContactNumber.TabIndex = 5;
            // 
            // TxtContactEmail
            // 
            TxtContactEmail.Location = new Point(406, 377);
            TxtContactEmail.Multiline = true;
            TxtContactEmail.Name = "TxtContactEmail";
            TxtContactEmail.Size = new Size(288, 49);
            TxtContactEmail.TabIndex = 6;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.DarkCyan;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(824, 228);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(167, 65);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.DarkCyan;
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(824, 331);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(167, 65);
            btnBack.TabIndex = 10;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // dgvSupplier
            // 
            dgvSupplier.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSupplier.Location = new Point(-33, 478);
            dgvSupplier.Name = "dgvSupplier";
            dgvSupplier.RowHeadersWidth = 51;
            dgvSupplier.Size = new Size(1128, 267);
            dgvSupplier.TabIndex = 11;
            dgvSupplier.CellContentClick += dgvSupplier_CellContentClick_1;
            // 
            // SupplierManage
            // 
            AutoScaleDimensions = new SizeF(12F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1098, 860);
            Controls.Add(dgvSupplier);
            Controls.Add(btnBack);
            Controls.Add(btnSave);
            Controls.Add(TxtContactEmail);
            Controls.Add(TxtContactNumber);
            Controls.Add(TxtSupplierName);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            ForeColor = Color.DarkCyan;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "SupplierManage";
            Text = "SupplierManage";
            Load += SupplierManage_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSupplier).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox TxtSupplierName;
        private TextBox TxtContactNumber;
        private TextBox TxtContactEmail;
        private Button btnSave;
        private Button btnBack;
        private DataGridView dgvSupplier;
    }
}