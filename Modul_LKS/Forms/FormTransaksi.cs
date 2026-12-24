using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Data;
using Modul_LKS.Helpers;

namespace Modul_LKS
{
    public partial class FormTransaksi : Form
    {
        public FormTransaksi()
        {
            InitializeComponent();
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
                    const string query = @"SELECT id_barang, kode_barang, nama_barang, harga_satuan, jumlah_barang FROM dbo.tbl_barang WHERE jumlah_barang > 0 ORDER BY nama_barang;";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable data = new DataTable();
                        adapter.Fill(data);

                        cmbPilihMenu.DisplayMember = "nama_barang";
                        cmbPilihMenu.ValueMember = "id_barang";
                        cmbPilihMenu.DataSource = data;
                    }
                }
                isiHargaDanStock();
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
                lblStatusQty.Text = "Quantitas harus berupa angka lebih dari 0.";
                return;
            }
            long stock = Convert.ToInt64(baris["jumlah_barang"]);
            if (qty > stock)
            {
                lblStatusQty.Text = $"Stock hanya tersedia {stock}.";
                return;
            }
            long harga = Convert.ToInt64(baris["harga_satuan"]);
            decimal subtotal = (decimal)harga * qty;
            txtTotalHarga.Text = subtotal.ToString("N0");
            lblStatusQty.Text = "Quantitas tersedia.";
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
    }
}
