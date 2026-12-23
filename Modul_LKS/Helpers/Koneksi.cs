using Microsoft.Data.SqlClient;

namespace Modul_LKS.Helpers
{
    public static class Koneksi
    {
        private static readonly string ConnectionString = @"Data Source=localhost; Initial Catalog=db_lks; Integrated security= true; trustservercertiFicate=true;";
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
