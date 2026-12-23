using Microsoft.Data.SqlClient;
using Modul_LKS.Helpers;
using System.Data;

namespace Modul_LKS
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            if(string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Username dan passowrd harus diisi", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int IdUser;
            string TipeUser;
            string Nama;
            string UsernameDb;
            try
            {
                using(SqlConnection connection = Koneksi.GetConnection())
                {
                    connection.Open();
                    const string query = "Select id_user, tipe_user, nama, username from dbo.tbl_user WHERE username = @username AND password = @password;";
                    using(SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = username ;
                        command.Parameters.Add("@password", SqlDbType.NVarChar, 50).Value = password;
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Username atau password salah.", "Login gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            IdUser = Convert.ToInt32(reader["id_user"]);
                            TipeUser = reader["tipe_user"].ToString();
                            Nama = reader["nama"].ToString();
                            UsernameDb = reader["username"].ToString();
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Gagal terhubung ke database", ex.Message + "error");
                return;
            } 
            catch(Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan", ex.Message + "error");
                return;
            }
            Session.Mulai(IdUser, Nama, UsernameDb, TipeUser);
            Form formTujuan;
            switch (TipeUser.Trim().ToLowerInvariant())
            {
                case "admin":
                    formTujuan = new FormAdminLog();
                    break;
                case "gudang":
                    formTujuan = new FormKelolaBarang();
                    break;
                case "kasir":
                    formTujuan = new FormTransaksi();
                    break;
                default:
                    MessageBox.Show("Role user tidak dikenal.");
                    return;
            }
            formTujuan.Text = $"{TipeUser} - {Nama}";
            formTujuan.FormClosed += (sender, args) =>
            {
                if (Session.IdUser == 0)
                {
                    this.Show();
                    txtUsername.Clear();
                    txtPassword.Clear();
                    txtUsername.Focus();
                }
                else
                {
                    this.Close();
                }
            };  
            formTujuan.Show();
            this.Hide();
        }
    }
}
