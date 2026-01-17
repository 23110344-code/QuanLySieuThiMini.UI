using QuanLySieuThiMini.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLySieuThiMini.DAL
{
    public class NhanVienDAL
    {
        public List<NhanVien> GetAll()
        {
            List<NhanVien> list = new List<NhanVien>();
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM NhanVien", conn);
                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    list.Add(new NhanVien
                    {
                        MaNhanVien = (int)rd["MaNhanVien"],
                        TenNhanVien = rd["TenNhanVien"].ToString(),
                        DienThoai = rd["DienThoai"].ToString(),
                      });
                }
            }
            return list;
        }

        public void Insert(NhanVien nv)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = @"INSERT INTO NhanVien(TenNhanVien,DienThoai,VaiTro)
                               VALUES(@Ten,@DT,@VT)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ten", nv.TenNhanVien);
                cmd.Parameters.AddWithValue("@DT", nv.DienThoai);
                cmd.Parameters.AddWithValue("@VT", nv.VaiTro);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(NhanVien nv)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = @"UPDATE NhanVien 
                               SET TenNhanVien=@Ten,DienThoai=@DT,VaiTro=@VT
                               WHERE MaNhanVien=@Ma";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Ten", nv.TenNhanVien);
                cmd.Parameters.AddWithValue("@DT", nv.DienThoai);
                cmd.Parameters.AddWithValue("@VT", nv.VaiTro);
                cmd.Parameters.AddWithValue("@Ma", nv.MaNhanVien);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int ma)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM NhanVien WHERE MaNhanVien=@Ma", conn);
                cmd.Parameters.AddWithValue("@Ma", ma);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public NhanVien DangNhap(string User, string Pass)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = @"SELECT * FROM NhanVien
                       WHERE TaiKhoan=@u AND MatKhau=@p";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@u", User);
                cmd.Parameters.AddWithValue("@p", Pass);

                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    return new NhanVien
                    {
                        MaNhanVien = (int)rd["MaNhanVien"],
                        TenNhanVien = rd["TenNhanVien"].ToString(),
                        VaiTro = rd["VaiTro"].ToString()
                    };
                }
            }
            return null;
        }
    }
}

