using System.Data;
using cnpm_qlkho.DAO;

namespace cnpm_qlkho.BLL
{
    class BLL_TaiKhoan
    {
        public static DataTable loadNV() => DAL_TaiKhoan.getNhanVien();
        public static DataTable loadKH() => DAL_TaiKhoan.getKhachHang();
        public static DataTable loadAD() => DAL_TaiKhoan.getAdmin();

        public static void suaNV(string ma, string ten, string user, string pass)
            => DAL_TaiKhoan.updateNV(ma, ten, user, pass);

        public static void suaKH(string ma, string ten, string user, string pass)
            => DAL_TaiKhoan.updateKH(ma, ten, user, pass);

        public static void suaAD(string ma, string ten, string user, string pass)
            => DAL_TaiKhoan.updateAD(ma, ten, user, pass);

        public static void khoaNV(string ma) => DAL_TaiKhoan.khoaNV(ma);
        public static void khoaKH(string ma) => DAL_TaiKhoan.khoaKH(ma);
        public static void khoaAD(string ma) => DAL_TaiKhoan.khoaAD(ma);

        // ✅ ĐÚNG: nằm trong class
        public static void xoaNV(string ma)
        {
            DAL_TaiKhoan.deleteNV(ma);
        }

        public static void xoaKH(string ma)
        {
            DAL_TaiKhoan.deleteKH(ma);
        }

        public static void xoaAD(string ma)
        {
            DAL_TaiKhoan.deleteAD(ma);
        }
    }
}