using System;
using System.Data;
using cnpm_qlkho.DAO;

namespace cnpm_qlkho.DAL
{
    class DAL_BaoCao
    {
        // --- PHẦN BÁO CÁO CŨ ---
        public static DataTable GetTonKho(int thang, int nam)
        {
            string sql = @"SELECT maMH, tenMH, DonViHang, soLuongTon FROM MatHang";
            return KetNoi.docdulieu(sql);
        }

        public static DataTable GetNhapKho(int thang, int nam)
        {
            string sql = $@"SELECT p.maPhieuNX, mh.tenMH, ct.soLuong, ct.donGia, p.ngayLap, nv.tenNV
                            FROM PhieuNhapXuat p
                            JOIN ChiTietPhieuNX ct ON p.maPhieuNX = ct.maPhieuNX
                            JOIN MatHang mh ON ct.maMH = mh.maMH
                            JOIN NhanVien nv ON p.maNV = nv.maNV
                            WHERE p.loaiPhieu = 1 AND MONTH(p.ngayLap) = {thang} AND YEAR(p.ngayLap) = {nam}";
            return KetNoi.docdulieu(sql);
        }

        public static DataTable GetXuatKho(int thang, int nam)
        {
            string sql = $@"SELECT p.maPhieuNX, mh.tenMH, ct.soLuong, ct.donGia, p.ngayLap, nv.tenNV, kh.tenKH
                            FROM PhieuNhapXuat p
                            JOIN ChiTietPhieuNX ct ON p.maPhieuNX = ct.maPhieuNX
                            JOIN MatHang mh ON ct.maMH = mh.maMH
                            JOIN NhanVien nv ON p.maNV = nv.maNV
                            JOIN KhachHang kh ON p.maKH = kh.maKH
                            WHERE p.loaiPhieu = 0 AND MONTH(p.ngayLap) = {thang} AND YEAR(p.ngayLap) = {nam}";
            return KetNoi.docdulieu(sql);
        }

        // --- PHẦN KIỂM KÊ MỚI ---
        public static DataTable GetHangHoaKiemKe()
        {
            string sql = "SELECT maMH, tenMH, DonViHang, soLuongTon FROM MatHang";
            return KetNoi.docdulieu(sql);
        }

        public static bool LuuKiemKe(string maPKK, string maNV, string ghiChu, DataTable dtChiTiet)
        {
            try
            {
                // Sửa từ thucthi thành ThucThiTruyVan cho đúng với file DAO của Duy
                string sqlP = $"INSERT INTO PhieuKiemKe VALUES('{maPKK}', '{maNV}', GETDATE(), N'{ghiChu}')";
                KetNoi.ThucThiTruyVan(sqlP);

                foreach (DataRow row in dtChiTiet.Rows)
                {
                    if (row["soLuongThucTe"] != DBNull.Value)
                    {
                        string maMH = row["maMH"].ToString();
                        double slHT = Convert.ToDouble(row["soLuongTon"]);
                        double slTT = Convert.ToDouble(row["soLuongThucTe"]);

                        // Tiếp tục sửa ở đây
                        string trangThai = (slTT == slHT) ? "Khop" : "Lech";

                        string sqlCT = $@"
INSERT INTO ChiTietKiemKe(maPhieuKK, maMH, soLuongHeThong, soLuongThucTe, trangThai)
VALUES('{maPKK}', '{maMH}', {slHT}, {slTT}, N'{trangThai}')
";
                        KetNoi.ThucThiTruyVan(sqlCT);

                        string sqlUpdate = $"UPDATE MatHang SET soLuongTon = {slTT} WHERE maMH = '{maMH}'";
                        KetNoi.ThucThiTruyVan(sqlUpdate);

                        // 👉 THÊM ĐOẠN NÀY NGAY DƯỚI
                        double chenh = slTT - slHT;

                        string sqlLog = $@"
INSERT INTO LichSuTonKho(maMH, soLuong, loai)
VALUES('{maMH}', {chenh}, N'Kiem ke')
";

                        KetNoi.ThucThiTruyVan(sqlLog);
                        KetNoi.ThucThiTruyVan(sqlUpdate);
                    }
                }
                return true;
            }
            catch { return false; }
        }
    }
}