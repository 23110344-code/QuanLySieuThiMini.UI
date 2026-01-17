using System.Collections.Generic;
using System.Data.SqlClient;
using QuanLySieuThiMini.Entity;

namespace QuanLySieuThiMini.DAL
{
    public class SanPhamDAL
    {
        public List<SanPham> GetAll()
        {
            List<SanPham> list = new List<SanPham>();
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM SanPham", conn);
                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    list.Add(new SanPham
                    {
                        MaSanPham = (int)rd["MaSanPham"],
                        TenSanPham = rd["TenSanPham"].ToString(),
                        DonGia = (decimal)rd["DonGia"],
                        SoLuongTon = (int)rd["SoLuongTon"],
                        MaDanhMuc = (int)rd["MaDanhMuc"]
                    });
                }
            }
            return list;
        }

        public void Insert(SanPham sp)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO SanPham VALUES (@ten,@gia,@sl,@madm)", conn);
                cmd.Parameters.AddWithValue("@ten", sp.TenSanPham);
                cmd.Parameters.AddWithValue("@gia", sp.DonGia);
                cmd.Parameters.AddWithValue("@sl", sp.SoLuongTon);
                cmd.Parameters.AddWithValue("@madm", sp.MaDanhMuc);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(SanPham sp)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE SanPham SET TenSanPham=@ten,DonGia=@gia,SoLuongTon=@sl WHERE MaSanPham=@ma",
                    conn);
                cmd.Parameters.AddWithValue("@ten", sp.TenSanPham);
                cmd.Parameters.AddWithValue("@gia", sp.DonGia);
                cmd.Parameters.AddWithValue("@sl", sp.SoLuongTon);
                cmd.Parameters.AddWithValue("@ma", sp.MaSanPham);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int ma)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM SanPham WHERE MaSanPham=@ma", conn);
                cmd.Parameters.AddWithValue("@ma", ma);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
