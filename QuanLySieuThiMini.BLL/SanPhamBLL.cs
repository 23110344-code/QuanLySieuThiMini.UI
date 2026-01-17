using System.Collections.Generic;
using QuanLySieuThiMini.DAL;
using QuanLySieuThiMini.Entity;

namespace QuanLySieuThiMini.BLL
{
    public class SanPhamBLL
    {
        SanPhamDAL dal = new SanPhamDAL();

        public List<SanPham> GetAll()
        {
            return dal.GetAll();
        }

        public void Insert(SanPham sp)
        {
            if (sp.SoLuongTon < 0) return;
            dal.Insert(sp);
        }

        public void Update(SanPham sp)
        {
            dal.Update(sp);
        }

        public void Delete(int ma)
        {
            dal.Delete(ma);
        }
    }
}
