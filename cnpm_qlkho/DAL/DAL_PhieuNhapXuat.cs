using System;
using System.Data;
using cnpm_qlkho.DAO;

namespace cnpm_qlkho.DAL
{
    public class DAL_PhieuNhapXuat
    {

        // ── Tạo mã phiếu tự động từ DB ────────────────────────────
        private string SinhMaPhieu(bool loaiPhieu)
        {
            string prefix = loaiPhieu ? "PN" : "PX";
            string sql = $"SELECT COUNT(*) FROM PhieuNhapXuat WHERE maPhieuNX LIKE '{prefix}%'";
            DataTable dt = KetNoi.docdulieu(sql);
            int soThuTu = int.Parse(dt.Rows[0][0].ToString()) + 1;
            return prefix + soThuTu.ToString("D6"); // VD: PN000001, PX000003
        }

        // ── Tạo phiếu NHẬP (không cần khách hàng) ─────────────────
        public string TaoPhieuNhap(string maNV)
        {
            string maPhieu = SinhMaPhieu(true);
            string ngay = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string sql = $@"INSERT INTO PhieuNhapXuat(maPhieuNX, maNV, maKH, ngayLap, tongSoLuong, loaiPhieu)
                    VALUES('{maPhieu}', '{maNV}', 'KH00000000', '{ngay}', 0, 1)";
            try { KetNoi.ThucThiTruyVan(sql); return maPhieu; }
            catch { return null; }
        }

        // ── Tạo phiếu XUẤT (cần khách hàng) ──────────────────────
        public string TaoPhieuXuat(string maNV, string maKH)
        {
            string maPhieu = SinhMaPhieu(false);
            string ngay = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string sql = $@"INSERT INTO PhieuNhapXuat(maPhieuNX, maNV, maKH, ngayLap, tongSoLuong, loaiPhieu)
                    VALUES('{maPhieu}', '{maNV}', '{maKH}', '{ngay}', 0, 0)";
            try { KetNoi.ThucThiTruyVan(sql); return maPhieu; }
            catch { return null; }
        }
        // ── Lấy danh sách phiếu (loaiPhieu: 1=Nhập, 0=Xuất) ──────
        public DataTable GetDanhSachPhieu(bool loaiPhieu)
        {
            int loai = loaiPhieu ? 1 : 0;
            string sql = $@"
                SELECT p.maPhieuNX, p.ngayLap, p.tongSoLuong,
                       nv.tenNV, kh.tenKH,
                       CASE p.loaiPhieu WHEN 1 THEN N'Nhập' ELSE N'Xuất' END as loai
                FROM PhieuNhapXuat p
                JOIN NhanVien nv ON p.maNV = nv.maNV
                JOIN KhachHang kh ON p.maKH = kh.maKH
                WHERE p.loaiPhieu = {loai}
                ORDER BY p.ngayLap DESC";
            return KetNoi.docdulieu(sql);
        }

        // ── Lấy chi tiết 1 phiếu ──────────────────────────────────
        public DataTable GetChiTietPhieu(string maPhieuNX)
        {
            string sql = $@"
                SELECT ct.maCTPhieu, mh.tenMH, ct.soLuong, ct.donGia,
                       (ct.soLuong * ct.donGia) as thanhTien
                FROM ChiTietPhieuNX ct
                JOIN MatHang mh ON ct.maMH = mh.maMH
                WHERE ct.maPhieuNX = '{maPhieuNX}'";
            return KetNoi.docdulieu(sql);
        }

        // ── Lấy danh sách khách hàng cho ComboBox ─────────────────
        public DataTable GetDanhSachKH()
        {
            return KetNoi.docdulieu("SELECT maKH, tenKH FROM KhachHang");
        }

        // ── Lấy danh sách mặt hàng cho ComboBox ───────────────────
        public DataTable GetDanhSachMH()
        {
            return KetNoi.docdulieu(
                "SELECT maMH, tenMH + N' (Tồn: ' + CAST(soLuongTon as varchar) + N')' as HienThi, soLuongTon, donGia FROM MatHang");
        }

        // ── Tạo phiếu mới ─────────────────────────────────────────
        public string TaoPhieu(string maNV, string maKH, bool loaiPhieu)
        {
            string maPhieu = (loaiPhieu ? "PN" : "PX") + DateTime.Now.ToString("ddHHmmss");
            int loai = loaiPhieu ? 1 : 0;
            string ngay = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string sql = $@"INSERT INTO PhieuNhapXuat(maPhieuNX, maNV, maKH, ngayLap, tongSoLuong, loaiPhieu)
                            VALUES('{maPhieu}', '{maNV}', '{maKH}', '{ngay}', 0, {loai})";
            KetNoi.ThucThiTruyVan(sql);
            return maPhieu;
        }

        // ── Thêm chi tiết vào phiếu ───────────────────────────────
        public bool ThemChiTiet(string maPhieuNX, string maMH, int soLuong, long donGia)
        {
            // Kiểm tra xuất có đủ hàng không
            DataTable dt = KetNoi.docdulieu(
                $"SELECT soLuongTon FROM MatHang WHERE maMH = '{maMH}'");
            if (dt.Rows.Count == 0) return false;

            string maCT = "CT" + DateTime.Now.ToString("mmssff");
            string sql = $@"INSERT INTO ChiTietPhieuNX(maCTPhieu, maMH, maPhieuNX, soLuong, donGia)
                            VALUES('{maCT}', '{maMH}', '{maPhieuNX}', {soLuong}, {donGia})";
            try { KetNoi.ThucThiTruyVan(sql); return true; }
            catch { return false; }
        }

        // ── Cập nhật tồn kho + tongSoLuong khi lưu phiếu ─────────
        public bool LuuPhieu(string maPhieuNX, bool loaiPhieu)
        {
            try
            {
                // Lấy tất cả chi tiết phiếu
                DataTable dt = KetNoi.docdulieu(
                    $"SELECT maMH, soLuong FROM ChiTietPhieuNX WHERE maPhieuNX = '{maPhieuNX}'");

                if (dt.Rows.Count == 0) return false;

                int tongSL = 0;
                foreach (DataRow row in dt.Rows)
                {
                    string maMH = row["maMH"].ToString().Trim();
                    int sl = int.Parse(row["soLuong"].ToString());
                    tongSL += sl;

                    // Cập nhật tồn kho
                    string updateSQL = loaiPhieu
                        ? $"UPDATE MatHang SET soLuongTon = soLuongTon + {sl} WHERE maMH = '{maMH}'"
                        : $"UPDATE MatHang SET soLuongTon = soLuongTon - {sl} WHERE maMH = '{maMH}'";
                    KetNoi.ThucThiTruyVan(updateSQL);

                    // Ghi lịch sử
                    string ngay = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string loaiLS = loaiPhieu ? "Nhập kho" : "Xuất kho";
                    int soLuongLS = loaiPhieu ? sl : -sl;
                    KetNoi.ThucThiTruyVan(
                        $"INSERT INTO LichSuTonKho(maMH, ngayThayDoi, soLuong, loai) VALUES('{maMH}', '{ngay}', {soLuongLS}, N'{loaiLS}')");
                }

                // Cập nhật tổng số lượng phiếu
                KetNoi.ThucThiTruyVan(
                    $"UPDATE PhieuNhapXuat SET tongSoLuong = {tongSL} WHERE maPhieuNX = '{maPhieuNX}'");

                return true;
            }
            catch { return false; }
        }

        // ── Xóa phiếu (chỉ xóa chi tiết, không hoàn tồn kho) ─────
        public bool XoaPhieu(string maPhieuNX)
        {
            try
            {
                KetNoi.ThucThiTruyVan(
                    $"DELETE FROM ChiTietPhieuNX WHERE maPhieuNX = '{maPhieuNX}'");
                KetNoi.ThucThiTruyVan(
                    $"DELETE FROM PhieuNhapXuat WHERE maPhieuNX = '{maPhieuNX}'");
                return true;
            }
            catch { return false; }
        }

        // ── Kiểm tra tồn kho đủ để xuất không ────────────────────
        public bool KiemTraTonKho(string maMH, int soLuongXuat)
        {
            DataTable dt = KetNoi.docdulieu(
                $"SELECT soLuongTon FROM MatHang WHERE maMH = '{maMH}'");
            if (dt.Rows.Count == 0) return false;
            return int.Parse(dt.Rows[0]["soLuongTon"].ToString()) >= soLuongXuat;
        }
    }
}