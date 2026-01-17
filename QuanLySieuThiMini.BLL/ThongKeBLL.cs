using System.Data;
using QuanLySieuThiMini.DAL;

namespace QuanLySieuThiMini.BLL
{
    public class ThongKeBLL
    {
        ThongKeDAL dal = new ThongKeDAL();

        public DataTable LayDoanhThuTheoNgay()
        {
            return dal.GetDoanhThuTheoNgay();
        }

        public decimal LayTongDoanhThu()
        {
            return dal.GetTongDoanhThu();
        }
    }
}
