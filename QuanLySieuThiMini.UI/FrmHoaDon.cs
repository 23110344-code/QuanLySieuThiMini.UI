using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLySieuThiMini.DAL;

namespace QuanLySieuThiMini.UI
{
    public partial class FrmHoaDon : Form
    {
        public FrmHoaDon()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int maSP = (int)cboSanPham.SelectedValue;
            int soLuong = int.Parse(txtSoLuong.Text);

            SqlConnection conn = DbConnection.GetConnection();
            conn.Open();
            SqlTransaction tran = conn.BeginTransaction();

            try
            {
                // 1. Tạo hóa đơn
                SqlCommand cmdHD = new SqlCommand(
                    "INSERT INTO HoaDon (MaNhanVien, MaKhachHang, TongTien) VALUES (1,1,0)",
                    conn, tran);
                cmdHD.ExecuteNonQuery();

                int maHD = Convert.ToInt32(
                    new SqlCommand("SELECT SCOPE_IDENTITY()", conn, tran).ExecuteScalar());

                // 2. Lấy đơn giá
                SqlCommand cmdGia = new SqlCommand(
                    "SELECT DonGia FROM SanPham WHERE MaSanPham=@ma",
                    conn, tran);
                cmdGia.Parameters.AddWithValue("@ma", maSP);
                decimal donGia = (decimal)cmdGia.ExecuteScalar();

                // 3. Chi tiết hóa đơn
                SqlCommand cmdCT = new SqlCommand(
                    "INSERT INTO ChiTietHoaDon VALUES (@hd,@sp,@sl,@gia)",
                    conn, tran);
                cmdCT.Parameters.AddWithValue("@hd", maHD);
                cmdCT.Parameters.AddWithValue("@sp", maSP);
                cmdCT.Parameters.AddWithValue("@sl", soLuong);
                cmdCT.Parameters.AddWithValue("@gia", donGia);
                cmdCT.ExecuteNonQuery();

                // 4. Trừ tồn kho
                SqlCommand cmdUpdate = new SqlCommand(
                    "UPDATE SanPham SET SoLuongTon = SoLuongTon - @sl WHERE MaSanPham=@sp",
                    conn, tran);
                cmdUpdate.Parameters.AddWithValue("@sl", soLuong);
                cmdUpdate.Parameters.AddWithValue("@sp", maSP);
                cmdUpdate.ExecuteNonQuery();

                // 5. Cập nhật tổng tiền
                SqlCommand cmdTong = new SqlCommand(
                    "UPDATE HoaDon SET TongTien = @tong WHERE MaHoaDon=@hd",
                    conn, tran);
                cmdTong.Parameters.AddWithValue("@tong", soLuong * donGia);
                cmdTong.Parameters.AddWithValue("@hd", maHD);
                cmdTong.ExecuteNonQuery();

                tran.Commit();
                MessageBox.Show("Bán hàng thành công");
            }
            catch
            {
                tran.Rollback();
                MessageBox.Show("Lỗi - Đã rollback giao dịch");
            }
            conn.Close();
        }

        private void FrmHoaDon_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT MaSanPham, TenSanPham, DonGia FROM SanPham", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboSanPham.DataSource = dt;
                cboSanPham.DisplayMember = "TenSanPham";
                cboSanPham.ValueMember = "MaSanPham";
            }
        }
    }
}
