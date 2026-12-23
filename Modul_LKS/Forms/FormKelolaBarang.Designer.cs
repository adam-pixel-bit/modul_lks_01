namespace Modul_LKS
{
    partial class FormKelolaBarang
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            sqlCommandBuilder1 = new Microsoft.Data.SqlClient.SqlCommandBuilder();
            sqlConnection1 = new Microsoft.Data.SqlClient.SqlConnection();
            sqlDataAdapter1 = new Microsoft.Data.SqlClient.SqlDataAdapter();
            pnlSidebar = new Panel();
            label5 = new Label();
            btnLogout = new Button();
            label4 = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            groupBox1 = new GroupBox();
            label12 = new Label();
            txtxSearch = new TextBox();
            dgvStockBarang = new DataGridView();
            pnlContent = new Panel();
            btnHapus = new Button();
            btnEdit = new Button();
            btnTambah = new Button();
            dtpExpiredDate = new DateTimePicker();
            label11 = new Label();
            txtHargaSatuan = new TextBox();
            label10 = new Label();
            label9 = new Label();
            txtSatuan = new TextBox();
            label8 = new Label();
            txtNamaBarang = new TextBox();
            label7 = new Label();
            txtJumlahBarang = new TextBox();
            label6 = new Label();
            txtKodeBarang = new TextBox();
            pnlSidebar.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStockBarang).BeginInit();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // sqlConnection1
            // 
            sqlConnection1.AccessTokenCallback = null;
            sqlConnection1.FireInfoMessageEventOnUserErrors = false;
            sqlConnection1.RegisteredApplication = Microsoft.Data.SqlClient.RegisteredApplication.Unknown;
            sqlConnection1.SspiContextProvider = null;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.SteelBlue;
            pnlSidebar.BorderStyle = BorderStyle.FixedSingle;
            pnlSidebar.Controls.Add(label5);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(label4);
            pnlSidebar.Controls.Add(label1);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(468, 998);
            pnlSidebar.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 21.8571434F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(113, 630);
            label5.Name = "label5";
            label5.Size = new Size(243, 68);
            label5.TabIndex = 6;
            label5.Text = "BARANG";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.IndianRed;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(136, 861);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(189, 70);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 21.8571434F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(129, 562);
            label4.Name = "label4";
            label4.Size = new Size(216, 68);
            label4.TabIndex = 5;
            label4.Text = "KELOLA";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.8571434F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(113, 37);
            label1.Name = "label1";
            label1.Size = new Size(251, 68);
            label1.TabIndex = 0;
            label1.Text = "GUDANG";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 21.8571434F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(14, 38);
            label2.Name = "label2";
            label2.Size = new Size(444, 68);
            label2.TabIndex = 7;
            label2.Text = "KELOLA BARANG";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.857143F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(21, 15);
            label3.Name = "label3";
            label3.Size = new Size(213, 32);
            label3.TabIndex = 8;
            label3.Text = "Pages / Dashboard";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(txtxSearch);
            groupBox1.Controls.Add(dgvStockBarang);
            groupBox1.Location = new Point(14, 466);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1148, 520);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(23, 38);
            label12.Name = "label12";
            label12.Size = new Size(261, 37);
            label12.TabIndex = 27;
            label12.Text = "Table Stock Barang";
            // 
            // txtxSearch
            // 
            txtxSearch.Location = new Point(825, 40);
            txtxSearch.Name = "txtxSearch";
            txtxSearch.Size = new Size(271, 35);
            txtxSearch.TabIndex = 1;
            // 
            // dgvStockBarang
            // 
            dgvStockBarang.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvStockBarang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvStockBarang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStockBarang.Location = new Point(16, 100);
            dgvStockBarang.MultiSelect = false;
            dgvStockBarang.Name = "dgvStockBarang";
            dgvStockBarang.ReadOnly = true;
            dgvStockBarang.RowHeadersWidth = 72;
            dgvStockBarang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStockBarang.Size = new Size(1117, 398);
            dgvStockBarang.TabIndex = 0;
            dgvStockBarang.CellContentClick += dgvStockBarang_CellContentClick;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.White;
            pnlContent.Controls.Add(btnHapus);
            pnlContent.Controls.Add(btnEdit);
            pnlContent.Controls.Add(btnTambah);
            pnlContent.Controls.Add(dtpExpiredDate);
            pnlContent.Controls.Add(label11);
            pnlContent.Controls.Add(txtHargaSatuan);
            pnlContent.Controls.Add(label10);
            pnlContent.Controls.Add(label9);
            pnlContent.Controls.Add(txtSatuan);
            pnlContent.Controls.Add(label8);
            pnlContent.Controls.Add(txtNamaBarang);
            pnlContent.Controls.Add(label7);
            pnlContent.Controls.Add(txtJumlahBarang);
            pnlContent.Controls.Add(label6);
            pnlContent.Controls.Add(groupBox1);
            pnlContent.Controls.Add(txtKodeBarang);
            pnlContent.Controls.Add(label3);
            pnlContent.Controls.Add(label2);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(468, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1184, 998);
            pnlContent.TabIndex = 5;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = Color.Brown;
            btnHapus.FlatStyle = FlatStyle.Flat;
            btnHapus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHapus.ForeColor = Color.Transparent;
            btnHapus.Location = new Point(908, 338);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(147, 61);
            btnHapus.TabIndex = 28;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += btnHapus_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Goldenrod;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(908, 257);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(147, 61);
            btnEdit.TabIndex = 27;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = Color.OliveDrab;
            btnTambah.FlatStyle = FlatStyle.Flat;
            btnTambah.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTambah.ForeColor = Color.Transparent;
            btnTambah.Location = new Point(908, 169);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(147, 61);
            btnTambah.TabIndex = 26;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += btnTambah_Click;
            // 
            // dtpExpiredDate
            // 
            dtpExpiredDate.Location = new Point(297, 369);
            dtpExpiredDate.Name = "dtpExpiredDate";
            dtpExpiredDate.Size = new Size(530, 35);
            dtpExpiredDate.TabIndex = 25;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(29, 423);
            label11.Name = "label11";
            label11.Size = new Size(177, 37);
            label11.TabIndex = 24;
            label11.Text = "Harga Satuan";
            // 
            // txtHargaSatuan
            // 
            txtHargaSatuan.Location = new Point(297, 425);
            txtHargaSatuan.Name = "txtHargaSatuan";
            txtHargaSatuan.Size = new Size(530, 35);
            txtHargaSatuan.TabIndex = 23;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(29, 367);
            label10.Name = "label10";
            label10.Size = new Size(168, 37);
            label10.TabIndex = 22;
            label10.Text = "Expired Date";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(29, 309);
            label9.Name = "label9";
            label9.Size = new Size(98, 37);
            label9.TabIndex = 20;
            label9.Text = "Satuan";
            // 
            // txtSatuan
            // 
            txtSatuan.Location = new Point(297, 311);
            txtSatuan.Name = "txtSatuan";
            txtSatuan.Size = new Size(530, 35);
            txtSatuan.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(29, 255);
            label8.Name = "label8";
            label8.Size = new Size(178, 37);
            label8.TabIndex = 18;
            label8.Text = "Nama Barang";
            // 
            // txtNamaBarang
            // 
            txtNamaBarang.Location = new Point(297, 257);
            txtNamaBarang.Name = "txtNamaBarang";
            txtNamaBarang.Size = new Size(530, 35);
            txtNamaBarang.TabIndex = 17;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(29, 196);
            label7.Name = "label7";
            label7.Size = new Size(191, 37);
            label7.TabIndex = 16;
            label7.Text = "Jumlah Barang";
            // 
            // txtJumlahBarang
            // 
            txtJumlahBarang.Location = new Point(297, 198);
            txtJumlahBarang.Name = "txtJumlahBarang";
            txtJumlahBarang.Size = new Size(530, 35);
            txtJumlahBarang.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(29, 140);
            label6.Name = "label6";
            label6.Size = new Size(168, 37);
            label6.TabIndex = 14;
            label6.Text = "Kode Barang";
            // 
            // txtKodeBarang
            // 
            txtKodeBarang.Location = new Point(297, 142);
            txtKodeBarang.Name = "txtKodeBarang";
            txtKodeBarang.Size = new Size(530, 35);
            txtKodeBarang.TabIndex = 13;
            // 
            // FormKelolaBarang
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1652, 998);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Name = "FormKelolaBarang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormKelolaBarang";
            Load += FormKelolaBarang_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStockBarang).EndInit();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Microsoft.Data.SqlClient.SqlCommandBuilder sqlCommandBuilder1;
        private Microsoft.Data.SqlClient.SqlConnection sqlConnection1;
        private Microsoft.Data.SqlClient.SqlDataAdapter sqlDataAdapter1;
        private Panel pnlSidebar;
        private Button btnLogout;
        private Label label5;
        private Label label4;
        private Label label1;
        private Label label2;
        private Label label3;
        private GroupBox groupBox1;
        private DataGridView dgvStockBarang;
        private Panel pnlContent;
        private DateTimePicker dtpExpiredDate;
        private Label label11;
        private TextBox txtHargaSatuan;
        private Label label10;
        private Label label9;
        private TextBox txtSatuan;
        private Label label8;
        private TextBox txtNamaBarang;
        private Label label7;
        private TextBox txtJumlahBarang;
        private Label label6;
        private TextBox txtKodeBarang;
        private Button btnHapus;
        private Button btnEdit;
        private Button btnTambah;
        private TextBox txtxSearch;
        private Label label12;
    }
}