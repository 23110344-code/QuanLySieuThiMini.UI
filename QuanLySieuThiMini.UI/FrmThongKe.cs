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

namespace QuanLySieuThiMini.UI
{
    public partial class FrmThongKe : Form
    {
        ThongKeBLL bll = new ThongKeBLL();

        public FrmThongKe()
        {
            InitializeComponent();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            dgvThongKe.DataSource = bll.LayDoanhThuTheoNgay();

            decimal tong = bll.LayTongDoanhThu();
            lblTongTien.Text = "Tổng doanh thu: " + tong.ToString("N0") + " VNĐ";
        }
    }
}
