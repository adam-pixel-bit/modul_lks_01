using System.Data;
using Microsoft.Data.SqlClient;
using Modul_LKS.Helpers;
using System.Drawing;

namespace Modul_LKS
{
    public partial class FormTransaksi : Form
    {
        private readonly DataTable _keranjang = new DataTable();

        private void SiapkanKeranjang()
        {
            _keranjang.Columns.Add("id_barang", typeof(int));
            _keranjang.Columns.Add("kode_barang", typeof(string));
            _keranjang.Columns.Add("nama_barang", typeof(string));
            _keranjang.Columns.Add("harga_satuan", typeof(long));
            _keranjang.Columns.Add("qty", typeof(long));
            _keranjang.Columns.Add("total_harga", typeof(decimal));
            dgvKeranjang.DataSource = _keranjang;
            dgvKeranjang.Columns["id_barang"].Visible = false;
            dgvKeranjang.Columns["kode_barang"].HeaderText = "Kode Barang";
            dgvKeranjang.Columns["nama_barang"].HeaderText = "Nana Barang";
            dgvKeranjang.Columns["harga_satuan"].HeaderText = "Harga Satuan";
            dgvKeranjang.Columns["qty"].HeaderText = "Qty";
            dgvKeranjang.Columns["total_harga"].HeaderText = "Satuan";
        }

        private void perbaruiTotalkeranjang()
        {
            decimal total = hitungTotalKeranjang();
            lblTotalHarga.Text = $"Rp. {total:N0}";
        }

        private decimal hitungTotalKeranjang()
        {
            decimal total = 0;
            foreach (DataRow baris in _keranjang.Rows)
            {
                total += Convert.ToDecimal(baris["total_harga"]);
            }
            return total;
        }
        public FormTransaksi()
        {
            InitializeComponent();
            SiapkanKeranjang();
            perbaruiTotalkeranjang();
        }

        private void FormTransaksi_Load(object sender, EventArgs e)
        {
            lblKasir.Text = Session.Nama;
            MuatBarang();
        }

        private void MuatBarang()
        {
            try
            {
                using (SqlConnection connection = Koneksi.GetConnection())
                {
                    const string query = @"SELECT id_barang, kode_barang, nama_barang, harga_satuan, jumlah_barang FROM dbo.tbl_barang WHERE jumlah_barang > 0 ORDER BY nama_barang";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable data = new DataTable();
                        adapter.Fill(data);
                        cmbPilihMenu.DisplayMember = "nama_barang";
                        cmbPilihMenu.ValueMember = "id_barang";
                        cmbPilihMenu.DataSource = data;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat barang: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void isiHargaDanStock()
        {
            if (cmbPilihMenu.SelectedItem is not DataRowView baris)
            {
                txtHargaSatuan.Clear();
                return;
            }
            long harga = Convert.ToInt64(baris["harga_satuan"]);
            txtHargaSatuan.Text = harga.ToString("N0");
        }

        private void HitungSubTotal()
        {
            txtTotalHarga.Clear();
            lblStatusQty.Text = "";
            lblStatusQty.ForeColor = Color.Coral;
            if (cmbPilihMenu.SelectedItem is not DataRowView baris)
            {
                return;
            }
            string teksQty = txtQuantitas.Text.Trim();
            if (string.IsNullOrWhiteSpace(teksQty))
            {
                lblStatusQty.Text = "Quantitas wajib diisi.";
                return;
            }
            if (!long.TryParse(teksQty, out long qty) || qty <= 0)
            {
                lblStatusQty.Text = "Quantitas harus berupa angka lebih dari 0";
                return;
            }
            long stock = Convert.ToInt64(baris["jumlah_barang"]);
            if (qty > stock)
            {
                lblStatusQty.Text = $"Stock hanya tersedia {stock}";
                return;
            }
            long harga = Convert.ToInt64(baris["harga_satuan"]);
            decimal subtotal = (decimal)harga * qty;
            txtTotalHarga.Text = subtotal.ToString("N0");
            lblStatusQty.ForeColor = Color.Green;
            lblStatusQty.Text = "Barang tersedia";
        }

        private void cmbPilihMenu_SelectionChangeCommitted(object sender, EventArgs e)
        {
            isiHargaDanStock();
            HitungSubTotal();
        }

        private void txtQuantitas_TextChanged(object sender, EventArgs e)
        {
            HitungSubTotal();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult konfirmasi = MessageBox.Show("Yakin ingin logout?", "konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (cmbPilihMenu.SelectedItem is not DataRowView barang)
            {
                MessageBox.Show("Pilih barang terlebih dahulu.");
                return;
            }
            if (!long.TryParse(txtQuantitas.Text, out long qty) || qty <= 0)
            {
                MessageBox.Show("Qty harus berupa angka lebih dari 0");
                txtQuantitas.Clear();
                return;
            }
            int idBarang = Convert.ToInt32(barang["id_barang"]);
            string kodeBarang = barang["kode_barang"].ToString();
            string namaBarang = barang["nama_barang"].ToString();
            long harga_satuan = Convert.ToInt64(barang["harga_satuan"]);
            long stock = Convert.ToInt64(barang["jumlah_barang"]);

            DataRow barangDiKeranjang = null;
            foreach (DataRow baris in _keranjang.Rows)
            {
                int idDiKeranjang = Convert.ToInt32(baris["id_barang"]);
                if (idDiKeranjang == idBarang)
                {
                    barangDiKeranjang = baris;
                    break;
                }
            }
            long qtySebelumnya = 0;
            if (barangDiKeranjang != null)
            {
                qtySebelumnya = Convert.ToInt64(barangDiKeranjang["qty"]);
            }
            if (qty > stock - qtySebelumnya)
            {
                MessageBox.Show($"Qty melebihi stock. Stock hanya tersedia {stock}" + $"Qty dikeranjang {qtySebelumnya}");
                return;
            }
            long qtyAkhir = qty + qtySebelumnya;
            decimal subTotal = (decimal)qtyAkhir * harga_satuan;
            if (barangDiKeranjang == null)
            {
                _keranjang.Rows.Add(idBarang, kodeBarang, namaBarang, harga_satuan, qtyAkhir, subTotal);
            }
            else
            {
                barangDiKeranjang["qty"] = qtyAkhir;
                barangDiKeranjang["total_harga"] = subTotal;
            }
            txtQuantitas.Clear();
            txtTotalHarga.Clear();
            lblStatusQty.Text = "";
            perbaruiTotalkeranjang();
        }

        private void btnHapusItem_Click(object sender, EventArgs e)
        {
            if (dgvKeranjang.CurrentRow == null)
            {
                MessageBox.Show("Pilih barang barang dikeranjang yang ingin dihapus");
                return;
            }
            if (dgvKeranjang.CurrentRow.DataBoundItem is not DataRowView baris)
            {
                return;
            }
            baris.Row.Delete();
            perbaruiTotalkeranjang();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (_keranjang.Rows.Count == 0) //cek apakag udah ada datanya ap belum
            {
                MessageBox.Show("Keranjang masih kosong.");
                return;
            }
            DialogResult konfirmasi = MessageBox.Show("Hapus semua barang dari keranjang?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (konfirmasi != DialogResult.Yes)
            {
                return;
            }
            _keranjang.Clear(); //ini buat hapus semua datanya (penting)
            txtQuantitas.Clear();
            txtTotalHarga.Clear();
            lblStatusQty.Text = "";
            perbaruiTotalkeranjang();
        }

        private void btnBayar_Click(object sender, EventArgs e)
        {
            if(_keranjang.Rows.Count == 0)
            {
                MessageBox.Show("Kerajang masih kosong.");
                return;
            }
            if(!long.TryParse(txtCash.Text.Trim(), out long uangdibayar) || uangdibayar <= 0)
            {
                MessageBox.Show("Masukkan cash sebagai angka lebih dari 0");
                return;
            }
            decimal total = hitungTotalKeranjang();
            if(uangdibayar < total)
            {
                MessageBox.Show($"Pembayaran kurang. Total belanja {total}.");
                return;
            }
            decimal kembalian = uangdibayar - total;
            lblkembalian.Text = $"Rp. {kembalian:N0}";
        }
    }
}
