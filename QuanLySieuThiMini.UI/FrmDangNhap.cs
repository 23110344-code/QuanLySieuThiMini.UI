using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLySieuThiMini.BLL;
using QuanLySieuThiMini.Entity;

namespace QuanLySieuThiMini.UI
{
    public partial class FrmDangNhap : Form
    {
        NhanVienBLL bll = new NhanVienBLL();
        public FrmDangNhap()
        {
            InitializeComponent();
        }

        private void FrmDangNhap_Load(object sender, EventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            NhanVien nv = bll.DangNhap(txtUser.Text, txtPass.Text);

            if (nv == null)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu");
                return;
            }

            // ✅ LƯU NHÂN VIÊN ĐĂNG NHẬP
            DungChung.NhanVienDangNhap = nv;

            FrmMain f = new FrmMain();
            f.Show();
            this.Hide();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
