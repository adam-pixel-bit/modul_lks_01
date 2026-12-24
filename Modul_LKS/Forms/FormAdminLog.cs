using Microsoft.Data.SqlClient;
using Modul_LKS.Forms;
using Modul_LKS.Helpers;
using System.Data;

namespace Modul_LKS
{
    public partial class FormAdminLog : Form
    {
        public FormAdminLog()
        {
            InitializeComponent();
            Load += FormAdminLog_Load;
            waktu.Start();
        }

        private void FormAdminLog_Load(object sender, EventArgs e)
        {
            if(!string.Equals(Session.TipeUser, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Halaman ini hanya untuk Admin", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
            }
            MuatLog(DateTime.Today.AddMonths(-1), DateTime.Today.AddDays(1));
        }

        private void MuatLog(DateTime dari, DateTime Sampai)
        {
            try
            {
                using (SqlConnection connection = Koneksi.GetConnection())
                {
                    const string query = @"SELECT l.id_log AS [ID Log], l.waktu AS [Waktu], l.aktivitas AS [Aktivitas], u.username as [Username], u.nama AS [Nama] FROM dbo.tbl_log as l INNER JOIN dbo.tbl_user AS u ON l.id_user = u.id_user WHERE l.waktu >= @dari AND l.waktu < @sampai ORDER BY l.waktu DESC";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.SelectCommand.Parameters.Add("@dari", SqlDbType.Date).Value = dari;
                        adapter.SelectCommand.Parameters.Add("@sampai", SqlDbType.Date).Value = Sampai;
                        DataTable data = new DataTable();
                        adapter.Fill(data);
                        dgvLog.DataSource = data;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat log : {ex.Message}", "Error");
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            DateTime dari = dtpDari.Value.Date;
            DateTime sampai = dtpSampai.Value.Date;
            if (dari > sampai)
            {
                MessageBox.Show("Tanggal awal tidak boleh melewati tanggal akhir.");
                return;
            }
            MuatLog(dari, sampai.AddDays(1));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult konfirmasi = MessageBox.Show("Yakin ingin logout?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (konfirmasi != DialogResult.Yes)
            {
                return;
            }
            try
            {
                Session.Akhiri();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Logout dilakukan, tetapi aktivitas gagal dicatat: {ex.Message}", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Close();
            }
        }

        private void dgvLog_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvLog.Columns[e.ColumnIndex].Name != "Aktivitas" || e.Value == null)
            {
                return;
            }
            string aktivitas = e.Value.ToString();
            if (aktivitas == "Login")
            {
                e.CellStyle.ForeColor = Color.Green;
            }
            else
            {
                e.CellStyle.ForeColor = Color.Red;
            }
        }

        private void dgvLog_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnKelolaUser_Click(object sender, EventArgs e)
        {
            FormKelolaUser formkelolauser = new FormKelolaUser();
            formkelolauser.FormClosed += (s, args) =>
            {
                Form formlogin = Application.OpenForms["FormLogin"];
                if (formlogin != null)
                {
                    Application.Exit();
                }
            };
            formkelolauser.Show();
            this.Hide();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblHari.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
            lblJam.Text = DateTime.Now.ToLongTimeString();
        }
    }
}
