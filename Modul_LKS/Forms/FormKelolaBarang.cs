using Microsoft.Data.SqlClient;
using System.Data;
using Modul_LKS.Helpers;

namespace Modul_LKS
{
    public partial class FormKelolaBarang : Form
    {
        private int? _SelectedIdBarang;
        public FormKelolaBarang()
        {
            InitializeComponent();
            dgvStockBarang.CellClick += dgvStockBarang_CellContentClick;
        }

        private void FormKelolaBarang_Load(object sender, EventArgs e)
        {
            if(!string.Equals(Session.TipeUser, "Gudang", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Halaman ini hanya untuk Gudang.", "Perngatan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            MuatDataBarang();
        }

        private void ClearForm()
        {
            _SelectedIdBarang = null;
            txtKodeBarang.Clear();
            txtJumlahBarang.Clear();
            txtNamaBarang.Clear();
            txtSatuan.Clear();
            dtpExpiredDate.Value = DateTime.Today;
            txtHargaSatuan.Clear();
            dgvStockBarang.ClearSelection();
            txtKodeBarang.Focus();
        }

        private bool ValidasiInputBarang(out long jumlah, out long harga)
        {
            jumlah = 0;
            harga = 0;
            if (string.IsNullOrWhiteSpace(txtKodeBarang.Text) || string.IsNullOrWhiteSpace(txtNamaBarang.Text) || string.IsNullOrWhiteSpace(txtSatuan.Text))
            {
                MessageBox.Show("Kode, Nama, Satuan wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (KodeBarangSudahDipakai(txtKodeBarang.Text, _SelectedIdBarang))
            {
                MessageBox.Show("Kode barang sudah digunakan.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!long.TryParse(txtJumlahBarang.Text, out jumlah) || jumlah <= 0)
            {
                MessageBox.Show("Jumlah barang harus berupa angka lebih dari 0", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!long.TryParse(txtHargaSatuan.Text, out harga) || harga <= 0)
            {
                MessageBox.Show("Harga satuan harus berupa angka lebih dari 0", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        private void MuatDataBarang()
        {
            try
            {
                using (SqlConnection connection = Koneksi.GetConnection())
                {
                    const string query = @"SELECT id_barang, kode_barang, nama_barang, expired_date, jumlah_barang, satuan, harga_satuan FROM dbo.tbl_barang ORDER BY id_barang";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable data = new DataTable();
                        adapter.Fill(data);
                        dgvStockBarang.DataSource = data;
                    }
                }
                dgvStockBarang.Columns["id_barang"].HeaderText = "ID Barang";
                dgvStockBarang.Columns["kode_barang"].HeaderText = "Kode Barang";
                dgvStockBarang.Columns["nama_barang"].HeaderText = "Nama Barang";
                dgvStockBarang.Columns["expired_date"].HeaderText = "Expired Date";
                dgvStockBarang.Columns["jumlah_barang"].HeaderText = "Qty";
                dgvStockBarang.Columns["satuan"].HeaderText = "Satuan";
                dgvStockBarang.Columns["harga_satuan"].HeaderText = "Harga Satuan";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat data barang {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvStockBarang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            DataGridViewRow baris = dgvStockBarang.Rows[e.RowIndex];

            _SelectedIdBarang = Convert.ToInt32(baris.Cells["id_barang"].Value);
            txtKodeBarang.Text = Convert.ToString(baris.Cells["kode_barang"].Value);
            txtJumlahBarang.Text = Convert.ToString(baris.Cells["jumlah_barang"].Value);
            txtNamaBarang.Text = Convert.ToString(baris.Cells["nama_barang"].Value);
            dtpExpiredDate.Value = Convert.ToDateTime(baris.Cells["expired_date"].Value);
            txtSatuan.Text = Convert.ToString(baris.Cells["satuan"].Value);
            txtHargaSatuan.Text = Convert.ToString(baris.Cells["harga_satuan"].Value);
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            _SelectedIdBarang = null;
            dgvStockBarang.ClearSelection();
            try
            {
                if (!ValidasiInputBarang(out long jumlah, out long harga))
                {
                    return;
                }
                DialogResult konfirmasi = MessageBox.Show("Simpan barang baru?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (konfirmasi != DialogResult.Yes)
                {
                    return;
                }
                const string query = @"INSERT INTO dbo.tbl_barang(kode_barang, jumlah_barang, nama_barang, satuan, expired_date, harga_satuan) VALUES (@kode_barang, @jumlah_barang, @nama_barang, @satuan, @expired_date, @harga_satuan);";
                using (SqlConnection connection = Koneksi.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@kode_barang", SqlDbType.NVarChar, 50).Value = txtKodeBarang.Text.Trim();
                        command.Parameters.Add("@jumlah_barang", SqlDbType.BigInt).Value = jumlah;
                        command.Parameters.Add("@nama_barang", SqlDbType.NVarChar, 50).Value = txtNamaBarang.Text.Trim();
                        command.Parameters.Add("@satuan", SqlDbType.NVarChar, 50).Value = txtSatuan.Text.Trim();
                        command.Parameters.Add("@expired_date", SqlDbType.DateTime).Value = dtpExpiredDate.Value.Date;
                        command.Parameters.Add("@harga_satuan", SqlDbType.BigInt).Value = harga;
                        int jumlabaris = command.ExecuteNonQuery();
                        if (jumlabaris > 0)
                        {
                            MessageBox.Show("Barang berhasil ditambah", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                            MuatDataBarang();
                        }
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Kode barang sudah dipakai.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal menambahkan barang: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool KodeBarangSudahDipakai(string kodeBarang, int? idBarangYangSedangDiEdit = null)
        {
            string query = @"SELECT COUNT(*) FROM dbo.tbl_barang WHERE kode_barang = @kode_barang";
            if (idBarangYangSedangDiEdit.HasValue)
            {
                query += " AND id_barang <> @id_barang";
            }
            using (SqlConnection connection = Koneksi.GetConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@kode_barang", SqlDbType.NVarChar, 50).Value = kodeBarang;
                    if (idBarangYangSedangDiEdit.HasValue)
                    {
                        command.Parameters.Add("@id_barang", SqlDbType.Int).Value = idBarangYangSedangDiEdit.Value;
                    }
                    connection.Open();
                    int jumlahbaria = Convert.ToInt32(command.ExecuteScalar());
                    return jumlahbaria > 0;
                }
            }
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
                Form formlogin = Application.OpenForms["FormLogin"];
                if (formlogin != null)
                {
                    formlogin.Show();
                    formlogin.Activate();
                }
                Close();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_SelectedIdBarang == null)
            {
                MessageBox.Show("Pilih barang yang akan diedit dari tabel", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                if (!ValidasiInputBarang(out long jumlah, out long harga))
                {
                    return;
                }
                DialogResult konfirmasi = MessageBox.Show("Simpan perubahan barang ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (konfirmasi != DialogResult.Yes)
                {
                    return;
                }
                const string query = @"UPDATE dbo.tbl_barang SET kode_barang = @kode_barang, nama_barang = @nama_barang, expired_date = @expired_date, jumlah_barang = @jumlah_barang, satuan = @satuan, harga_satuan = @harga_satuan WHERE id_barang = @id_barang ";
                using (SqlConnection connection = Koneksi.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@kode_barang", SqlDbType.NVarChar, 50).Value = txtKodeBarang.Text.Trim();
                        command.Parameters.Add("@nama_barang", SqlDbType.NVarChar, 50).Value = txtNamaBarang.Text.Trim();
                        command.Parameters.Add("@expired_date", SqlDbType.Date).Value = dtpExpiredDate.Value.Date;
                        command.Parameters.Add("@jumlah_barang", SqlDbType.BigInt).Value = jumlah;
                        command.Parameters.Add("@satuan", SqlDbType.NVarChar, 50).Value = txtSatuan.Text.Trim();
                        command.Parameters.Add("@harga_satuan", SqlDbType.BigInt).Value = harga;
                        command.Parameters.Add("@id_barang", SqlDbType.Int).Value = _SelectedIdBarang.Value;
                        int jumlahbaris = command.ExecuteNonQuery();
                        if (jumlahbaris > 0)
                        {
                            MessageBox.Show("Data berhasil diperbarui", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            MuatDataBarang();
                            ClearForm();
                        }
                        else
                        {
                            MessageBox.Show("Barang tidak ditemukan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Kode barang sudah digunakan barang lain", "Kode duplikat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal mengedit barang: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if(_SelectedIdBarang == null)
            {
                MessageBox.Show("Pilih barang yang akan dihapus dari tabel", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult konfirmasi = MessageBox.Show("Yakin ingin menghapus barang ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(konfirmasi != DialogResult.Yes)
            {
                return;
            }
            const string query = @"DELETE FROM dbo.tbl_barang WHERE id_barang = @id_barang";
            try
            {
                using (SqlConnection connection = Koneksi.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@id_barang", SqlDbType.Int).Value = _SelectedIdBarang.Value;
                        int jumlahbaris = command.ExecuteNonQuery();
                        if(jumlahbaris > 0)
                        {
                            MessageBox.Show("Barang berhasil dihapus.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                            MuatDataBarang();
                        }
                        else
                        {
                            MessageBox.Show("Data barang tidak ditemukan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            } catch( SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Barang tidak bisa dihapus karena masih digunakan dalam transaksi.", "Data masib digunakan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            } catch(Exception ex)
            {
                MessageBox.Show($"Gagal menghapus barang: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
