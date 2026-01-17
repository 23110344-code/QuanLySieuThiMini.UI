using System.Data;
using System.Data.SqlClient;

namespace QuanLySieuThiMini.DAL
{
    public class ThongKeDAL
    {
        public DataTable GetDoanhThuTheoNgay()
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = @"
                    SELECT 
                        CONVERT(date, NgayLap) AS Ngay,
                        SUM(TongTien) AS DoanhThu
                    FROM HoaDon
                    GROUP BY CONVERT(date, NgayLap)";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public decimal GetTongDoanhThu()
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                SqlCommand cmd =
                    new SqlCommand("SELECT ISNULL(SUM(TongTien),0) FROM HoaDon", conn);
                conn.Open();
                return (decimal)cmd.ExecuteScalar();
            }
        }
    }
}
