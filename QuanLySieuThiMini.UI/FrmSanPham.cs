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
    public partial class FrmSanPham : Form
    {
        SanPhamBLL bll = new SanPhamBLL();

        public FrmSanPham()
        {
            InitializeComponent();
        }

        private void FrmSanPham_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        void LoadData()
        {
            dgvSanPham.DataSource = bll.GetAll();
        }

        private void dgvSanPham_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMa.Text = dgvSanPham.Rows[e.RowIndex].Cells["MaSanPham"].Value.ToString();
                txtTen.Text = dgvSanPham.Rows[e.RowIndex].Cells["TenSanPham"].Value.ToString();
                txtGia.Text = dgvSanPham.Rows[e.RowIndex].Cells["DonGia"].Value.ToString();
                txtSoLuong.Text = dgvSanPham.Rows[e.RowIndex].Cells["SoLuongTon"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            SanPham sp = new SanPham
            {
                TenSanPham = txtTen.Text,
                DonGia = decimal.Parse(txtGia.Text),
                SoLuongTon = int.Parse(txtSoLuong.Text),
                MaDanhMuc = 1
            };

            bll.Insert(sp);
            LoadData();
            MessageBox.Show("Thêm thành công");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            SanPham sp = new SanPham
            {
                MaSanPham = int.Parse(txtMa.Text),
                TenSanPham = txtTen.Text,
                DonGia = decimal.Parse(txtGia.Text),
                SoLuongTon = int.Parse(txtSoLuong.Text)
            };

            bll.Update(sp);
            LoadData();
            MessageBox.Show("Sửa thành công");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int ma = int.Parse(txtMa.Text);
            bll.Delete(ma);
            LoadData();
            MessageBox.Show("Xóa thành công");
        }

        private void btnMoi_Click(object sender, EventArgs e)
        {
            txtMa.Clear();
            txtTen.Clear();
            txtGia.Clear();
            txtSoLuong.Clear();
        }
    }
}
