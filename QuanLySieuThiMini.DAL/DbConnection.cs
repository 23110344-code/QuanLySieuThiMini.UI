using System.Data.SqlClient;

namespace QuanLySieuThiMini.DAL
{
    public class DbConnection
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(
                @"Server=H\SQLEXPRESS;Database=QuanLySieuThiMini;Trusted_Connection=True");
        }
    }
}
