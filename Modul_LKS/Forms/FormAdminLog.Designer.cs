namespace Modul_LKS
{
    partial class FormAdminLog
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
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            dgvLog = new DataGridView();
            pnlSidebar = new Panel();
            btnLogActivity = new Button();
            btnKelolaLaporan = new Button();
            btnLogout = new Button();
            btnKelolaUser = new Button();
            label1 = new Label();
            pnlContent = new Panel();
            lblHari = new Label();
            lblJam = new Label();
            label5 = new Label();
            label4 = new Label();
            btnFilter = new Button();
            dtpSampai = new DateTimePicker();
            dtpDari = new DateTimePicker();
            label3 = new Label();
            label2 = new Label();
            waktu = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)dgvLog).BeginInit();
            pnlSidebar.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // dgvLog
            // 
            dgvLog.AllowUserToAddRows = false;
            dgvLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = SystemColors.Control;
            dataGridViewCellStyle13.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle13.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle13.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = DataGridViewTriState.True;
            dgvLog.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            dgvLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle14.BackColor = SystemColors.Window;
            dataGridViewCellStyle14.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle14.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle14.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = DataGridViewTriState.False;
            dgvLog.DefaultCellStyle = dataGridViewCellStyle14;
            dgvLog.Location = new Point(15, 269);
            dgvLog.Name = "dgvLog";
            dgvLog.ReadOnly = true;
            dgvLog.RowHeadersWidth = 72;
            dgvLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLog.Size = new Size(1151, 659);
            dgvLog.TabIndex = 0;
            dgvLog.CellContentClick += dgvLog_CellContentClick;
            dgvLog.CellFormatting += dgvLog_CellFormatting;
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
            pnlSidebar.TabIndex = 1;
            // 
            // btnLogActivity
            // 
            btnLogActivity.BackColor = SystemColors.ActiveCaption;
            btnLogActivity.FlatStyle = FlatStyle.Flat;
            btnLogActivity.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogActivity.ForeColor = Color.White;
            btnLogActivity.Location = new Point(82, 689);
            btnLogActivity.Name = "btnLogActivity";
            btnLogActivity.Size = new Size(324, 72);
            btnLogActivity.TabIndex = 6;
            btnLogActivity.Text = "Log Activity";
            btnLogActivity.UseVisualStyleBackColor = false;
            // 
            // btnKelolaLaporan
            // 
            btnKelolaLaporan.BackColor = Color.SlateGray;
            btnKelolaLaporan.FlatStyle = FlatStyle.Flat;
            btnKelolaLaporan.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKelolaLaporan.ForeColor = Color.White;
            btnKelolaLaporan.Location = new Point(82, 589);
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
            btnKelolaUser.BackColor = Color.SlateGray;
            btnKelolaUser.FlatStyle = FlatStyle.Flat;
            btnKelolaUser.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKelolaUser.ForeColor = Color.White;
            btnKelolaUser.Location = new Point(82, 489);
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
            pnlContent.BorderStyle = BorderStyle.FixedSingle;
            pnlContent.Controls.Add(lblHari);
            pnlContent.Controls.Add(lblJam);
            pnlContent.Controls.Add(label5);
            pnlContent.Controls.Add(label4);
            pnlContent.Controls.Add(btnFilter);
            pnlContent.Controls.Add(dtpSampai);
            pnlContent.Controls.Add(dtpDari);
            pnlContent.Controls.Add(label3);
            pnlContent.Controls.Add(label2);
            pnlContent.Controls.Add(dgvLog);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(468, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1184, 998);
            pnlContent.TabIndex = 2;
            // 
            // lblHari
            // 
            lblHari.AutoSize = true;
            lblHari.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHari.Location = new Point(847, 17);
            lblHari.Name = "lblHari";
            lblHari.Size = new Size(285, 30);
            lblHari.TabIndex = 9;
            lblHari.Text = "Monday, 20 december 2026";
            // 
            // lblJam
            // 
            lblJam.AutoSize = true;
            lblJam.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJam.Location = new Point(1035, 47);
            lblJam.Name = "lblJam";
            lblJam.Size = new Size(97, 30);
            lblJam.TabIndex = 8;
            lblJam.Text = "00:00:00";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(344, 166);
            label5.Name = "label5";
            label5.Size = new Size(159, 30);
            label5.TabIndex = 7;
            label5.Text = "Sampai Tanggal";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(15, 166);
            label4.Name = "label4";
            label4.Size = new Size(129, 30);
            label4.TabIndex = 6;
            label4.Text = "Dari Tanggal";
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(675, 209);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(149, 35);
            btnFilter.TabIndex = 5;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // dtpSampai
            // 
            dtpSampai.Location = new Point(344, 209);
            dtpSampai.Name = "dtpSampai";
            dtpSampai.Size = new Size(305, 35);
            dtpSampai.TabIndex = 4;
            // 
            // dtpDari
            // 
            dtpDari.Location = new Point(15, 209);
            dtpDari.Name = "dtpDari";
            dtpDari.Size = new Size(305, 35);
            dtpDari.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.857143F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(21, 15);
            label3.Name = "label3";
            label3.Size = new Size(213, 32);
            label3.TabIndex = 2;
            label3.Text = "Pages / Dashboard";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 21.8571434F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(14, 38);
            label2.Name = "label2";
            label2.Size = new Size(368, 68);
            label2.TabIndex = 1;
            label2.Text = "LOG ACTIVITY";
            // 
            // waktu
            // 
            waktu.Tick += timer1_Tick;
            // 
            // FormAdminLog
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1652, 998);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Name = "FormAdminLog";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormAdminLog";
            Load += FormAdminLog_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLog).EndInit();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvLog;
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Button btnKelolaUser;
        private Label label1;
        private Button btnLogout;
        private Button btnLogActivity;
        private Button btnKelolaLaporan;
        private Label label3;
        private Label label2;
        private Button btnFilter;
        private DateTimePicker dtpSampai;
        private DateTimePicker dtpDari;
        private Label label5;
        private Label label4;
        private Label lblJam;
        private System.Windows.Forms.Timer waktu;
        private Label lblHari;
    }
}