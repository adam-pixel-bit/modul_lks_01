using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows.Forms.VisualStyles;

namespace Modul_LKS.Helpers
{
    public static class Session
    {
        public static int IdUser { get; private set; }  
        public static string Nama {  get; private set; } = string.Empty;
        public static string Username { get; private set; } = string.Empty;
        public static string TipeUser { get; private set; } = string.Empty;

        public static void Mulai(int idUser, string nama, string username, string tipeUser)
        {
            IdUser = idUser;
            Nama = nama;
            Username = username;
            TipeUser = tipeUser;

            try
            {
                CatatAktivitasLogin("Login");
            } catch
            {
                Bersihkan();
                throw;
            }
        }

        public static void Akhiri()
        {
            if(IdUser <= 0)
            {
                return;
            }
            try
            {
                CatatAktivitasLogin("Logout");
            }
            finally
            {
                Bersihkan();            
            }
        }

        private static void CatatAktivitasLogin(string aktivitas)
        {
            using(SqlConnection connection = Koneksi.GetConnection())
            {
                connection.Open();
                const string query = "INSERT INTO dbo.tbl_log (aktivitas, id_user) VALUES (@aktivitas ,@id_user)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@aktivitas", SqlDbType.NVarChar, 50).Value = aktivitas;
                    command.Parameters.Add("@id_user", SqlDbType.Int).Value = IdUser;
                    command.ExecuteNonQuery();
                } 
            }
        }
        private static void Bersihkan()
        {
            IdUser = 0;
            Nama = string.Empty;
            Username = string.Empty;
            TipeUser = string.Empty;
        }
    }
}
