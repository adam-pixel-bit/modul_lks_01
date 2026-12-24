using System.Data;
using Microsoft.Data.SqlClient;
using Modul_LKS.Helpers;

namespace Modul_LKS.Forms
{
    public partial class FormKelolaUser : Form
    {
        public FormKelolaUser()
        {
            InitializeComponent();
            cmbTipeUser.Items.Clear();
            cmbTipeUser.Items.AddRange(new object[]
            {
                "Kasir", "Gudang"
            });
            cmbTipeUser.SelectedIndex = -1;
            waktu.Start();
            Load += FormKelolaUser_Load;
        }

        private int? _SelectedIdUser;

        private void FormKelolaUser_Load(object sender, EventArgs e)
        {
            if(!string.Equals(Session.TipeUser, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Halaman ini hanya untuk Admin.", "peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
            }
            MuatDataUser();
        }

        private void MuatDataUser(string katakunci = "")
        {
            try
            {
                using (SqlConnection connection = Koneksi.GetConnection())
                {
                    const string query = @"SELECT id_user, tipe_user, nama, alamat, username, telepon FROM dbo.tbl_user WHERE tipe_user IN (N'Gudang', N'Kasir') AND nama LIKE @katakunci ORDER BY id_user";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.SelectCommand.Parameters.Add("@katakunci", SqlDbType.NVarChar, 150).Value = "%" + katakunci + "%";
                        DataTable data = new DataTable();
                        adapter.Fill(data);
                        dgvUser.DataSource = data;
                    }
                }
                dgvUser.Columns["id_user"].HeaderText = "Id User";
                dgvUser.Columns["tipe_user"].HeaderText = "Tipe User";
                dgvUser.Columns["nama"].HeaderText = "Nama";
                dgvUser.Columns["alamat"].HeaderText = "Alamat";
                dgvUser.Columns["username"].HeaderText = "Username";
                dgvUser.Columns["telepon"].HeaderText = "Telepon";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat data user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            DataGridViewRow baris = dgvUser.Rows[e.RowIndex];
            _SelectedIdUser = Convert.ToInt32(baris.Cells["id_user"].Value);
            cmbTipeUser.Text = Convert.ToString(baris.Cells["tipe_user"].Value);
            txtNama.Text = Convert.ToString(baris.Cells["nama"].Value);
            txtxAlamat.Text = Convert.ToString(baris.Cells["alamat"].Value);
            txtUsername.Text = Convert.ToString(baris.Cells["username"].Value);
            txtTelepon.Text = Convert.ToString(baris.Cells["telepon"].Value);
            txtPassword.Clear();
        }

        private bool InputSudahValid(bool passwordWajib)
        {
            if (cmbTipeUser.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtNama.Text) || (passwordWajib && string.IsNullOrWhiteSpace(txtPassword.Text)) || string.IsNullOrWhiteSpace(txtTelepon.Text) || string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtxAlamat.Text))
            {
                MessageBox.Show("Semua data wajib diisi.", "peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            cmbTipeUser.SelectedIndex = -1;
            _SelectedIdUser = null;
            txtNama.Clear();
            txtPassword.Clear();
            txtTelepon.Clear();
            txtUsername.Clear();
            txtxAlamat.Clear();
            txtNama.Focus();
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (!InputSudahValid(true))
            {
                return;
            }
            DialogResult konfirmasi = MessageBox.Show("Apakah data user baru akan disimpan?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (konfirmasi != DialogResult.Yes)
            {
                return;
            }
            string query = @"INSERT INTO dbo.tbl_user (tipe_user, nama, alamat, username, telepon, password) VALUES (@tipe_user, @nama, @alamat, @username, @telepon, @password)";
            try
            {
                using (SqlConnection connection = Koneksi.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@tipe_user", cmbTipeUser.Text.Trim());
                        command.Parameters.AddWithValue("@nama", txtNama.Text.Trim());
                        command.Parameters.AddWithValue("@alamat", txtxAlamat.Text.Trim());
                        command.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                        command.Parameters.AddWithValue("@telepon", txtTelepon.Text.Trim());
                        command.Parameters.AddWithValue("@password", txtPassword.Text.Trim());
                        int jumlahbaris = command.ExecuteNonQuery();
                        if (jumlahbaris > 0)
                        {
                            MessageBox.Show("Data user berhasil ditambahkan", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Question);
                            ClearForm();
                            MuatDataUser();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal menambahkan user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLogActivity_Click(object sender, EventArgs e)
        {
            FormAdminLog formAdmin = new FormAdminLog();
            formAdmin.FormClosed += (s, args) => Application.Exit();
            formAdmin.Show();
            this.Hide();
        }

        private void waktu_Tick(object sender, EventArgs e)
        {
            lblHari.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
            lblJam.Text = DateTime.Now.ToLongTimeString();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_SelectedIdUser == null)
            {
                MessageBox.Show("Pilih user yang akan diedit dari table", "validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!InputSudahValid(false))
            {
                return;
            }
            DialogResult konfirmasi = MessageBox.Show("Simpan perubahan data user ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (konfirmasi != DialogResult.Yes)
            {
                return;
            }
            const string query = @"UPDATE dbo.tbl_user SET tipe_user = @tipe_user, nama = @nama, alamat = @alamat, username = @username, telepon = @telepon, password = CASE WHEN @password = '' THEN password ELSE @password END WHERE id_user = @id_user";
            try
            {
                using (SqlConnection connection = Koneksi.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@tipe_user", cmbTipeUser.Text.Trim());
                        command.Parameters.AddWithValue("@nama", txtNama.Text.Trim());
                        command.Parameters.AddWithValue("@alamat", txtxAlamat.Text.Trim());
                        command.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                        command.Parameters.AddWithValue("@telepon", txtTelepon.Text.Trim());
                        command.Parameters.AddWithValue("@password", txtPassword.Text.Trim());
                        command.Parameters.AddWithValue("@id_user", _SelectedIdUser.Value);
                        int jumlabaris = command.ExecuteNonQuery();
                        if (jumlabaris > 0)
                        {
                            MessageBox.Show("Data berhasil diperbarui", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                            MuatDataUser();
                        }
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Username tersebut sudah digunakan", "Username duplikat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal mengedit user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (_SelectedIdUser == null)
            {
                MessageBox.Show("Pilih user yang akan dihapus dari tabel", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult konfirmasi = MessageBox.Show("Yakin ingin menghapus data user ini? ", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (konfirmasi != DialogResult.Yes)
            {
                return;
            }
            const string query = @"DELETE FROM dbo.tbl_user WHERE id_user = @id_user";
            try
            {
                using (SqlConnection connection = Koneksi.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id_user", _SelectedIdUser.Value);
                        int jumlahbaris = command.ExecuteNonQuery();
                        if (jumlahbaris > 0)
                        {
                            MessageBox.Show("Data user berhasil dihapus", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                            MuatDataUser();
                        }
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("User tidak dapat dihapus karena masih terhhubung ke data log atau transaksi", "Data masih digunakan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal menghapus data user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _SelectedIdUser = null;
            MuatDataUser(txtSearch.Text.Trim());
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
                MessageBox.Show($"Logout dilakukan, tetapi aktivitas gagal dicatat: {ex.Message}", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            finally
            {
                Close();
            }
        }

        private void btnKelolaUser_Click(object sender, EventArgs e)
        {

        }
    }
}
