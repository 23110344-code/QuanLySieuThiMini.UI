using QuanLySieuThiMini.BLL;
using QuanLySieuThiMini.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySieuThiMini.UI
{
    public partial class FrmNhanVien : Form
    {
        NhanVienBLL bll = new NhanVienBLL();
        public FrmNhanVien()
        {
            InitializeComponent();
            cboVaiTro.Items.Add("Thu ngân");
            cboVaiTro.Items.Add("Quản lý");
        }
        void LoadData()
        {
            dgvNhanVien.DataSource = bll.GetAll();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FrmNhanVien_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvNhanVien.Rows[e.RowIndex];
                txtMa.Text = row.Cells["MaNhanVien"].Value.ToString();
                txtTen.Text = row.Cells["TenNhanVien"].Value.ToString();
                txtDT.Text = row.Cells["DienThoai"].Value.ToString();
                cboVaiTro.Text = row.Cells["VaiTro"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            NhanVien nv = new NhanVien
            {
                TenNhanVien = txtTen.Text,
                DienThoai = txtDT.Text,
                VaiTro = cboVaiTro.Text
            };

            bll.Them(nv);
            LoadData();

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            NhanVien nv = new NhanVien
            {
                MaNhanVien = int.Parse(txtMa.Text),
                TenNhanVien = txtTen.Text,
                DienThoai = txtDT.Text,
                VaiTro = cboVaiTro.Text
            };

            bll.Sua(nv);
            LoadData();
        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            int ma = int.Parse(txtMa.Text);
            bll.Xoa(ma);
            LoadData();
        }
    }
}
