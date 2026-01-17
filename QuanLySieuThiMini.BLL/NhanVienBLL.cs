using System.Collections.Generic;
using QuanLySieuThiMini.DAL;
using QuanLySieuThiMini.Entity;

namespace QuanLySieuThiMini.BLL
{
    public class NhanVienBLL
    {
        NhanVienDAL dal = new NhanVienDAL();

        public List<NhanVien> GetAll()
        {
            return dal.GetAll();
        }

        public void Them(NhanVien nv)
        {
            dal.Insert(nv);
        }

        public void Sua(NhanVien nv)
        {
            dal.Update(nv);
        }

        public void Xoa(int ma)
        {
            dal.Delete(ma);
        }
        public NhanVien DangNhap(string user, string pass)
        {
            return dal.DangNhap(user, pass);
        }
    }
}
