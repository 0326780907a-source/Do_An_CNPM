using System.Data;
using cnpm_qlkho.DAO;

namespace cnpm_qlkho.DAL
{
    class DAL_KhachHang
    {
        // ================= PHIẾU CHƯA TRẢ =================
        public DataTable GetPhieu(string maKH)
        {
            string sql = $@"
            SELECT maPhieuNX, ngayLap, tongSoLuong
            FROM PhieuNhapXuat
            WHERE maKH = '{maKH}'
            AND loaiPhieu = 0  -- 🔥 PHẢI LÀ 0 (xuất)
            AND maPhieuNX NOT IN (
                SELECT maPhieuNX FROM PhieuTraHang
            )";

            return KetNoi.docdulieu(sql);
        }

        // ================= PHIẾU ĐÃ TRẢ =================
        public DataTable GetPhieuDaTra(string maKH)
        {
            string sql = $@"
            SELECT p.maPhieuNX, p.ngayLap, t.ngayTra
            FROM PhieuNhapXuat p
            JOIN PhieuTraHang t 
                ON p.maPhieuNX = t.maPhieuNX
            WHERE p.maKH = '{maKH}'";

            return KetNoi.docdulieu(sql);
        }

        // ================= CHI TIẾT =================
        public DataTable GetChiTiet(string maPhieu)
        {
            string sql = $@"
            SELECT mh.tenMH, ct.soLuong, ct.donGia
            FROM ChiTietPhieuNX ct
            JOIN MatHang mh ON mh.maMH = ct.maMH
            WHERE ct.maPhieuNX = '{maPhieu}'";

            return KetNoi.docdulieu(sql);
        }

        // ================= TÌM KIẾM =================
        public DataTable TimPhieu(string maKH, string keyword)
        {
            string sql = $@"
            SELECT maPhieuNX, ngayLap, tongSoLuong
            FROM PhieuNhapXuat
            WHERE maKH = '{maKH}'
            AND loaiPhieu = 0
            AND maPhieuNX NOT IN (
                SELECT maPhieuNX FROM PhieuTraHang
            )
            AND maPhieuNX LIKE N'%{keyword}%'";

            return KetNoi.docdulieu(sql);
        }

        // ================= THÊM TRẢ =================
        public void InsertTra(string maPhieuTra, string maKH, string maPhieuNX)
        {
            string sql = $@"
            INSERT INTO PhieuTraHang(maPhieuTra, maKH, maPhieuNX, ngayTra)
            VALUES('{maPhieuTra}', '{maKH}', '{maPhieuNX}', GETDATE())";

            KetNoi.ThucThiTruyVan(sql);
        }

        // ================= CẬP NHẬT KHO =================
        public void UpdateKho(string maPhieu)
        {
            string sql = $@"
            UPDATE MatHang
            SET soLuongTon = soLuongTon + ct.soLuong
            FROM ChiTietPhieuNX ct
            WHERE MatHang.maMH = ct.maMH
            AND ct.maPhieuNX = '{maPhieu}'";

            KetNoi.ThucThiTruyVan(sql);
        }

        // ================= ĐẾM =================
        public int CountTra(string maKH)
        {
            string sql = $@"
            SELECT COUNT(*) as tong 
            FROM PhieuTraHang 
            WHERE maKH = '{maKH}'";

            DataTable dt = KetNoi.docdulieu(sql);
            return int.Parse(dt.Rows[0]["tong"].ToString());
        }
    }
}