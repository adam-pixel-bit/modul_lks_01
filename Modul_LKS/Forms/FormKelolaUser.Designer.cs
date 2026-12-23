namespace Modul_LKS.Forms
{
    partial class FormKelolaUser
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            btnLogActivity = new Button();
            btnKelolaLaporan = new Button();
            btnLogout = new Button();
            btnKelolaUser = new Button();
            label1 = new Label();
            pnlContent = new Panel();
            groupBox1 = new GroupBox();
            label10 = new Label();
            dgvUser = new DataGridView();
            txtSearch = new TextBox();
            lblHari = new Label();
            lblJam = new Label();
            btnHapus = new Button();
            btnEdit = new Button();
            btnTambah = new Button();
            label9 = new Label();
            txtxAlamat = new TextBox();
            label8 = new Label();
            txtPassword = new TextBox();
            label7 = new Label();
            txtTelepon = new TextBox();
            label6 = new Label();
            txtNama = new TextBox();
            label5 = new Label();
            txtUsername = new TextBox();
            label4 = new Label();
            cmbTipeUser = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            waktu = new System.Windows.Forms.Timer(components);
            pnlSidebar.SuspendLayout();
            pnlContent.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUser).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.SteelBlue;
            pnlSidebar.BorderStyle = BorderStyle.FixedSingle;
            pnlSidebar.Controls.Add(btnLogActivity);
            pnlSidebar.Controls.Add(btnKelolaLaporan);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnKelolaUser);
            pnlSidebar.Controls.Add(label1);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(468, 998);
            pnlSidebar.TabIndex = 2;
            // 
            // btnLogActivity
            // 
            btnLogActivity.BackColor = Color.SlateGray;
            btnLogActivity.FlatStyle = FlatStyle.Flat;
            btnLogActivity.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogActivity.ForeColor = Color.White;
            btnLogActivity.Location = new Point(82, 689);
            btnLogActivity.Name = "btnLogActivity";
            btnLogActivity.Size = new Size(324, 72);
            btnLogActivity.TabIndex = 6;
            btnLogActivity.Text = "Log Activity";
            btnLogActivity.UseVisualStyleBackColor = false;
            btnLogActivity.Click += btnLogActivity_Click;
            // 
            // btnKelolaLaporan
            // 
            btnKelolaLaporan.BackColor = Color.SlateGray;
            btnKelolaLaporan.FlatStyle = FlatStyle.Flat;
            btnKelolaLaporan.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKelolaLaporan.ForeColor = Color.White;
            btnKelolaLaporan.Location = new Point(82, 588);
            btnKelolaLaporan.Name = "btnKelolaLaporan";
            btnKelolaLaporan.Size = new Size(324, 72);
            btnKelolaLaporan.TabIndex = 5;
            btnKelolaLaporan.Text = "Kelola Laporan";
            btnKelolaLaporan.UseVisualStyleBackColor = false;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.IndianRed;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(146, 864);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(189, 70);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnKelolaUser
            // 
            btnKelolaUser.BackColor = SystemColors.ActiveCaption;
            btnKelolaUser.FlatStyle = FlatStyle.Flat;
            btnKelolaUser.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKelolaUser.ForeColor = Color.White;
            btnKelolaUser.Location = new Point(82, 488);
            btnKelolaUser.Name = "btnKelolaUser";
            btnKelolaUser.Size = new Size(324, 72);
            btnKelolaUser.TabIndex = 1;
            btnKelolaUser.Text = "Kelola User";
            btnKelolaUser.UseVisualStyleBackColor = false;
            btnKelolaUser.Click += btnKelolaUser_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.8571434F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(146, 273);
            label1.Name = "label1";
            label1.Size = new Size(189, 68);
            label1.TabIndex = 0;
            label1.Text = "Admin";
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.White;
            pnlContent.Controls.Add(groupBox1);
            pnlContent.Controls.Add(lblHari);
            pnlContent.Controls.Add(lblJam);
            pnlContent.Controls.Add(btnHapus);
            pnlContent.Controls.Add(btnEdit);
            pnlContent.Controls.Add(btnTambah);
            pnlContent.Controls.Add(label9);
            pnlContent.Controls.Add(txtxAlamat);
            pnlContent.Controls.Add(label8);
            pnlContent.Controls.Add(txtPassword);
            pnlContent.Controls.Add(label7);
            pnlContent.Controls.Add(txtTelepon);
            pnlContent.Controls.Add(label6);
            pnlContent.Controls.Add(txtNama);
            pnlContent.Controls.Add(label5);
            pnlContent.Controls.Add(txtUsername);
            pnlContent.Controls.Add(label4);
            pnlContent.Controls.Add(cmbTipeUser);
            pnlContent.Controls.Add(label3);
            pnlContent.Controls.Add(label2);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(468, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1184, 998);
            pnlContent.TabIndex = 3;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(dgvUser);
            groupBox1.Controls.Add(txtSearch);
            groupBox1.Location = new Point(14, 516);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1153, 445);
            groupBox1.TabIndex = 26;
            groupBox1.TabStop = false;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(21, 31);
            label10.Name = "label10";
            label10.Size = new Size(169, 37);
            label10.TabIndex = 26;
            label10.Text = "TABEL USER";
            // 
            // dgvUser
            // 
            dgvUser.AllowUserToAddRows = false;
            dgvUser.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvUser.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvUser.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUser.Location = new Point(16, 93);
            dgvUser.MultiSelect = false;
            dgvUser.Name = "dgvUser";
            dgvUser.ReadOnly = true;
            dgvUser.RowHeadersWidth = 72;
            dgvUser.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUser.Size = new Size(1119, 336);
            dgvUser.TabIndex = 21;
            dgvUser.CellClick += dgvUser_CellClick;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(840, 34);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(295, 35);
            txtSearch.TabIndex = 25;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblHari
            // 
            lblHari.AutoSize = true;
            lblHari.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHari.Location = new Point(847, 17);
            lblHari.Name = "lblHari";
            lblHari.Size = new Size(285, 30);
            lblHari.TabIndex = 11;
            lblHari.Text = "Monday, 20 december 2026";
            lblHari.TextAlign = ContentAlignment.TopRight;
            // 
            // lblJam
            // 
            lblJam.AutoSize = true;
            lblJam.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJam.Location = new Point(1035, 47);
            lblJam.Name = "lblJam";
            lblJam.Size = new Size(97, 30);
            lblJam.TabIndex = 10;
            lblJam.Text = "00:00:00";
            // 
            // btnHapus
            // 
            btnHapus.BackColor = Color.Brown;
            btnHapus.FlatStyle = FlatStyle.Flat;
            btnHapus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHapus.ForeColor = Color.Transparent;
            btnHapus.Location = new Point(891, 340);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(147, 50);
            btnHapus.TabIndex = 24;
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
            btnEdit.Location = new Point(738, 340);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(147, 50);
            btnEdit.TabIndex = 23;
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
            btnTambah.Location = new Point(585, 340);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(147, 50);
            btnTambah.TabIndex = 22;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += btnTambah_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(81, 413);
            label9.Name = "label9";
            label9.Size = new Size(101, 37);
            label9.TabIndex = 20;
            label9.Text = "Alamat";
            // 
            // txtxAlamat
            // 
            txtxAlamat.Location = new Point(81, 453);
            txtxAlamat.Name = "txtxAlamat";
            txtxAlamat.Size = new Size(461, 35);
            txtxAlamat.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(585, 217);
            label8.Name = "label8";
            label8.Size = new Size(128, 37);
            label8.TabIndex = 18;
            label8.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(585, 261);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(454, 35);
            txtPassword.TabIndex = 17;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(81, 315);
            label7.Name = "label7";
            label7.Size = new Size(110, 37);
            label7.TabIndex = 16;
            label7.Text = "Telepon";
            // 
            // txtTelepon
            // 
            txtTelepon.Location = new Point(81, 355);
            txtTelepon.Name = "txtTelepon";
            txtTelepon.Size = new Size(461, 35);
            txtTelepon.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(81, 217);
            label6.Name = "label6";
            label6.Size = new Size(88, 37);
            label6.TabIndex = 14;
            label6.Text = "Nama";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(81, 261);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(461, 35);
            txtNama.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(585, 116);
            label5.Name = "label5";
            label5.Size = new Size(136, 37);
            label5.TabIndex = 12;
            label5.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(585, 165);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(454, 35);
            txtUsername.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(81, 116);
            label4.Name = "label4";
            label4.Size = new Size(128, 37);
            label4.TabIndex = 10;
            label4.Text = "Tipe User";
            // 
            // cmbTipeUser
            // 
            cmbTipeUser.FormattingEnabled = true;
            cmbTipeUser.Location = new Point(81, 165);
            cmbTipeUser.Name = "cmbTipeUser";
            cmbTipeUser.Size = new Size(454, 38);
            cmbTipeUser.TabIndex = 9;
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
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 21.8571434F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(14, 38);
            label2.Name = "label2";
            label2.Size = new Size(356, 68);
            label2.TabIndex = 7;
            label2.Text = "KELOLA USER";
            // 
            // waktu
            // 
            waktu.Enabled = true;
            waktu.Tick += waktu_Tick;
            // 
            // FormKelolaUser
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1652, 998);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Name = "FormKelolaUser";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormKelolaUser";
            Load += FormKelolaUser_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUser).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Button btnLogActivity;
        private Button btnKelolaLaporan;
        private Button btnLogout;
        private Button btnKelolaUser;
        private Label label1;
        private Panel pnlContent;
        private Label label3;
        private Label label2;
        private Label label4;
        private ComboBox cmbTipeUser;
        private Label label9;
        private TextBox txtxAlamat;
        private Label label8;
        private TextBox txtPassword;
        private Label label7;
        private TextBox txtTelepon;
        private Label label6;
        private TextBox txtNama;
        private Label label5;
        private TextBox txtUsername;
        private Button btnTambah;
        private DataGridView dgvUser;
        private Button btnHapus;
        private Button btnEdit;
        private Label lblHari;
        private Label lblJam;
        private System.Windows.Forms.Timer waktu;
        private GroupBox groupBox1;
        private TextBox txtSearch;
        private Label label10;
    }
}