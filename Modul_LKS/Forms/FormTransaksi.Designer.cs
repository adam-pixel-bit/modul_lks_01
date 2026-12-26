namespace Modul_LKS
{
    partial class FormTransaksi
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
            label4 = new Label();
            label1 = new Label();
            pnlSidebar = new Panel();
            label5 = new Label();
            btnLogout = new Button();
            panel1 = new Panel();
            txtCash = new TextBox();
            lblkembalian = new Label();
            label6 = new Label();
            btnHapusItem = new Button();
            label18 = new Label();
            btnBayar = new Button();
            btnSimpan = new Button();
            btnPrint = new Button();
            groupBox1 = new GroupBox();
            lblStatusQty = new Label();
            lblDisc = new Label();
            lblTotalHarga = new Label();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            dgvKeranjang = new DataGridView();
            button1 = new Button();
            btnReset = new Button();
            label12 = new Label();
            btnTambah = new Button();
            txtHargaSatuan = new TextBox();
            label10 = new Label();
            txtTotalHarga = new TextBox();
            label11 = new Label();
            txtQuantitas = new TextBox();
            label9 = new Label();
            txtNamaPelanggan = new TextBox();
            label7 = new Label();
            cmbPilihMenu = new ComboBox();
            label8 = new Label();
            txtTelepon = new TextBox();
            lblKasir = new Label();
            label3 = new Label();
            label2 = new Label();
            pnlSidebar.SuspendLayout();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKeranjang).BeginInit();
            SuspendLayout();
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
            label1.Location = new Point(149, 37);
            label1.Name = "label1";
            label1.Size = new Size(176, 68);
            label1.TabIndex = 0;
            label1.Text = "KASIR";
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
            pnlSidebar.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 21.8571434F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(74, 630);
            label5.Name = "label5";
            label5.Size = new Size(311, 68);
            label5.TabIndex = 6;
            label5.Text = "TRANSAKSI";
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
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(txtCash);
            panel1.Controls.Add(lblkembalian);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(btnHapusItem);
            panel1.Controls.Add(label18);
            panel1.Controls.Add(btnBayar);
            panel1.Controls.Add(btnSimpan);
            panel1.Controls.Add(btnPrint);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(btnReset);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(btnTambah);
            panel1.Controls.Add(txtHargaSatuan);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(txtTotalHarga);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(txtQuantitas);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(txtNamaPelanggan);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(cmbPilihMenu);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(txtTelepon);
            panel1.Controls.Add(lblKasir);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(468, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1104, 998);
            panel1.TabIndex = 6;
            // 
            // txtCash
            // 
            txtCash.BackColor = Color.SlateGray;
            txtCash.BorderStyle = BorderStyle.FixedSingle;
            txtCash.ForeColor = Color.White;
            txtCash.Location = new Point(58, 826);
            txtCash.Name = "txtCash";
            txtCash.Size = new Size(168, 35);
            txtCash.TabIndex = 38;
            // 
            // lblkembalian
            // 
            lblkembalian.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblkembalian.Location = new Point(258, 948);
            lblkembalian.Name = "lblkembalian";
            lblkembalian.Size = new Size(185, 41);
            lblkembalian.TabIndex = 37;
            lblkembalian.Text = "Rp. 0";
            // 
            // label6
            // 
            label6.BackColor = Color.WhiteSmoke;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(222, 826);
            label6.Name = "label6";
            label6.Size = new Size(176, 35);
            label6.TabIndex = 37;
            label6.Text = "Cash";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnHapusItem
            // 
            btnHapusItem.BackColor = Color.Brown;
            btnHapusItem.FlatStyle = FlatStyle.Flat;
            btnHapusItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHapusItem.ForeColor = Color.Transparent;
            btnHapusItem.Location = new Point(917, 290);
            btnHapusItem.Name = "btnHapusItem";
            btnHapusItem.Size = new Size(147, 61);
            btnHapusItem.TabIndex = 36;
            btnHapusItem.Text = "Hapus Item";
            btnHapusItem.UseVisualStyleBackColor = false;
            btnHapusItem.Click += btnHapusItem_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.Location = new Point(58, 953);
            label18.Name = "label18";
            label18.Size = new Size(186, 30);
            label18.TabIndex = 34;
            label18.Text = "Jumlah Kembalian";
            // 
            // btnBayar
            // 
            btnBayar.BackColor = Color.OliveDrab;
            btnBayar.FlatStyle = FlatStyle.Flat;
            btnBayar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBayar.ForeColor = Color.Transparent;
            btnBayar.Location = new Point(58, 884);
            btnBayar.Name = "btnBayar";
            btnBayar.Size = new Size(413, 61);
            btnBayar.TabIndex = 29;
            btnBayar.Text = "Bayar";
            btnBayar.UseVisualStyleBackColor = false;
            btnBayar.Click += btnBayar_Click;
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = Color.SlateGray;
            btnSimpan.FlatStyle = FlatStyle.Flat;
            btnSimpan.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSimpan.ForeColor = Color.Transparent;
            btnSimpan.Location = new Point(909, 884);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(155, 61);
            btnSimpan.TabIndex = 28;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = false;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.SlateGray;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrint.ForeColor = Color.Transparent;
            btnPrint.Location = new Point(742, 884);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(155, 61);
            btnPrint.TabIndex = 27;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblStatusQty);
            groupBox1.Controls.Add(lblDisc);
            groupBox1.Controls.Add(lblTotalHarga);
            groupBox1.Controls.Add(label15);
            groupBox1.Controls.Add(label14);
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(dgvKeranjang);
            groupBox1.Controls.Add(button1);
            groupBox1.Location = new Point(58, 383);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1006, 421);
            groupBox1.TabIndex = 25;
            groupBox1.TabStop = false;
            // 
            // lblStatusQty
            // 
            lblStatusQty.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatusQty.Location = new Point(549, 29);
            lblStatusQty.Name = "lblStatusQty";
            lblStatusQty.Size = new Size(451, 32);
            lblStatusQty.TabIndex = 36;
            lblStatusQty.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDisc
            // 
            lblDisc.Location = new Point(815, 380);
            lblDisc.Name = "lblDisc";
            lblDisc.Size = new Size(185, 30);
            lblDisc.TabIndex = 33;
            // 
            // lblTotalHarga
            // 
            lblTotalHarga.Location = new Point(815, 350);
            lblTotalHarga.Name = "lblTotalHarga";
            lblTotalHarga.Size = new Size(185, 30);
            lblTotalHarga.TabIndex = 32;
            lblTotalHarga.Text = "Rp. 0";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(604, 380);
            label15.Name = "label15";
            label15.Size = new Size(52, 30);
            label15.TabIndex = 31;
            label15.Text = "Disc";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(604, 350);
            label14.Name = "label14";
            label14.Size = new Size(119, 30);
            label14.TabIndex = 30;
            label14.Text = "Total Harga";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(6, 29);
            label13.Name = "label13";
            label13.Size = new Size(148, 37);
            label13.TabIndex = 29;
            label13.Text = "Keranjang";
            // 
            // dgvKeranjang
            // 
            dgvKeranjang.AllowUserToAddRows = false;
            dgvKeranjang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKeranjang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKeranjang.Location = new Point(6, 79);
            dgvKeranjang.MultiSelect = false;
            dgvKeranjang.Name = "dgvKeranjang";
            dgvKeranjang.ReadOnly = true;
            dgvKeranjang.RowHeadersWidth = 72;
            dgvKeranjang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKeranjang.Size = new Size(994, 262);
            dgvKeranjang.TabIndex = 28;
            // 
            // button1
            // 
            button1.Location = new Point(469, 45);
            button1.Name = "button1";
            button1.Size = new Size(8, 8);
            button1.TabIndex = 27;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.Brown;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReset.ForeColor = Color.Transparent;
            btnReset.Location = new Point(917, 218);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(147, 61);
            btnReset.TabIndex = 26;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(504, 105);
            label12.Name = "label12";
            label12.Size = new Size(177, 37);
            label12.TabIndex = 24;
            label12.Text = "Harga Satuan";
            // 
            // btnTambah
            // 
            btnTambah.BackColor = Color.OliveDrab;
            btnTambah.FlatStyle = FlatStyle.Flat;
            btnTambah.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTambah.ForeColor = Color.Transparent;
            btnTambah.Location = new Point(917, 142);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(147, 61);
            btnTambah.TabIndex = 25;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += btnTambah_Click;
            // 
            // txtHargaSatuan
            // 
            txtHargaSatuan.Location = new Point(504, 154);
            txtHargaSatuan.Name = "txtHargaSatuan";
            txtHargaSatuan.Size = new Size(376, 35);
            txtHargaSatuan.TabIndex = 23;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(504, 293);
            label10.Name = "label10";
            label10.Size = new Size(153, 37);
            label10.TabIndex = 22;
            label10.Text = "Total Harga";
            // 
            // txtTotalHarga
            // 
            txtTotalHarga.Location = new Point(504, 342);
            txtTotalHarga.Name = "txtTotalHarga";
            txtTotalHarga.Size = new Size(376, 35);
            txtTotalHarga.TabIndex = 21;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(504, 195);
            label11.Name = "label11";
            label11.Size = new Size(131, 37);
            label11.TabIndex = 20;
            label11.Text = "Quantitas";
            // 
            // txtQuantitas
            // 
            txtQuantitas.Location = new Point(504, 244);
            txtQuantitas.Name = "txtQuantitas";
            txtQuantitas.Size = new Size(376, 35);
            txtQuantitas.TabIndex = 19;
            txtQuantitas.TextChanged += txtQuantitas_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(58, 293);
            label9.Name = "label9";
            label9.Size = new Size(220, 37);
            label9.TabIndex = 18;
            label9.Text = "Nama Pelanggan";
            // 
            // txtNamaPelanggan
            // 
            txtNamaPelanggan.Location = new Point(58, 342);
            txtNamaPelanggan.Name = "txtNamaPelanggan";
            txtNamaPelanggan.Size = new Size(376, 35);
            txtNamaPelanggan.TabIndex = 17;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(58, 105);
            label7.Name = "label7";
            label7.Size = new Size(143, 37);
            label7.TabIndex = 16;
            label7.Text = "Pilih Menu";
            // 
            // cmbPilihMenu
            // 
            cmbPilihMenu.FormattingEnabled = true;
            cmbPilihMenu.Location = new Point(58, 154);
            cmbPilihMenu.Name = "cmbPilihMenu";
            cmbPilihMenu.Size = new Size(376, 38);
            cmbPilihMenu.TabIndex = 15;
            cmbPilihMenu.SelectionChangeCommitted += cmbPilihMenu_SelectionChangeCommitted;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(58, 195);
            label8.Name = "label8";
            label8.Size = new Size(110, 37);
            label8.TabIndex = 14;
            label8.Text = "Telepon";
            // 
            // txtTelepon
            // 
            txtTelepon.Location = new Point(58, 244);
            txtTelepon.Name = "txtTelepon";
            txtTelepon.Size = new Size(376, 35);
            txtTelepon.TabIndex = 13;
            // 
            // lblKasir
            // 
            lblKasir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblKasir.BackColor = Color.LightCoral;
            lblKasir.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblKasir.Location = new Point(863, 38);
            lblKasir.Name = "lblKasir";
            lblKasir.Size = new Size(201, 38);
            lblKasir.TabIndex = 11;
            lblKasir.Text = "Kasir 1";
            lblKasir.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.857143F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(21, 15);
            label3.Name = "label3";
            label3.Size = new Size(213, 32);
            label3.TabIndex = 10;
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
            label2.Size = new Size(473, 68);
            label2.TabIndex = 9;
            label2.Text = "FORM TRANSAKSI";
            // 
            // FormTransaksi
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1572, 998);
            Controls.Add(panel1);
            Controls.Add(pnlSidebar);
            Name = "FormTransaksi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormTransaksi";
            Load += FormTransaksi_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKeranjang).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label4;
        private Label label1;
        private Panel pnlSidebar;
        private Label label5;
        private Button btnLogout;
        private Panel panel1;
        private Label label3;
        private Label label2;
        private Label lblKasir;
        private Label label8;
        private TextBox txtTelepon;
        private GroupBox groupBox1;
        private Label label12;
        private TextBox txtHargaSatuan;
        private Label label10;
        private TextBox txtTotalHarga;
        private Label label11;
        private TextBox txtQuantitas;
        private Label label9;
        private TextBox txtNamaPelanggan;
        private Label label7;
        private ComboBox cmbPilihMenu;
        private Button button1;
        private Button btnReset;
        private Button btnTambah;
        private DataGridView dgvKeranjang;
        private Label label13;
        private Button btnPrint;
        private Label lblDisc;
        private Label lblTotalHarga;
        private Label label15;
        private Label label14;
        private Button btnSimpan;
        private Button btnBayar;
        private Label label18;
        private Label lblStatusQty;
        private Button btnHapusItem;
        private Label label6;
        private Label lblkembalian;
        private TextBox txtCash;
    }
}