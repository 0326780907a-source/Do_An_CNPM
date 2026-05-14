using System.Data;

namespace cnpm_qlkho.DAO
{
    class DAL_TaiKhoan
    {
        // ===== LOAD =====
        public static DataTable getNhanVien()
        {
            string sql = "SELECT maNV, tenNV, tenDN, matKhau, trangThai FROM NhanVien";
            return KetNoi.docdulieu(sql);
        }

        public static DataTable getKhachHang()
        {
            string sql = "SELECT maKH, tenKH, tenDN, matKhau, trangThai FROM KhachHang";
            return KetNoi.docdulieu(sql);
        }

        public static DataTable getAdmin()
        {
            string sql = "SELECT maAD, tenAD, tenDN, matKhau, trangThai FROM Admin";
            return KetNoi.docdulieu(sql);
        }

        // ===== UPDATE =====
        public static void updateNV(string ma, string ten, string user, string pass)
        {
            string sql = $"UPDATE NhanVien SET tenNV=N'{ten}', tenDN='{user}', matKhau='{pass}' WHERE maNV='{ma}'";
            KetNoi.ThucThiTruyVan(sql);
        }

        public static void updateKH(string ma, string ten, string user, string pass)
        {
            string sql = $"UPDATE KhachHang SET tenKH=N'{ten}', tenDN='{user}', matKhau='{pass}' WHERE maKH='{ma}'";
            KetNoi.ThucThiTruyVan(sql);
        }

        public static void updateAD(string ma, string ten, string user, string pass)
        {
            string sql = $"UPDATE Admin SET tenAD=N'{ten}', tenDN='{user}', matKhau='{pass}' WHERE maAD='{ma}'";
            KetNoi.ThucThiTruyVan(sql);
        }

        // ===== KHÓA =====
        public static void khoaNV(string ma)
        {
            string sql = $"UPDATE NhanVien SET trangThai = 0 WHERE maNV='{ma}'";
            KetNoi.ThucThiTruyVan(sql);
        }

        public static void khoaKH(string ma)
        {
            string sql = $"UPDATE KhachHang SET trangThai = 0 WHERE maKH='{ma}'";
            KetNoi.ThucThiTruyVan(sql);
        }

        public static void khoaAD(string ma)
        {
            string sql = $"UPDATE Admin SET trangThai = 0 WHERE maAD='{ma}'";
            KetNoi.ThucThiTruyVan(sql);
        }

        // ===== XÓA =====
        public static void deleteNV(string ma)
        {
            string sql = $"DELETE FROM NhanVien WHERE maNV='{ma}'";
            KetNoi.ThucThiTruyVan(sql);
        }

        public static void deleteKH(string ma)
        {
            string sql = $"DELETE FROM KhachHang WHERE maKH='{ma}'";
            KetNoi.ThucThiTruyVan(sql);
        }

        public static void deleteAD(string ma)
        {
            string sql = $"DELETE FROM Admin WHERE maAD='{ma}'";
            KetNoi.ThucThiTruyVan(sql);
        }
    }
}