using System.Data;
using cnpm_qlkho.DAO;

namespace cnpm_qlkho.DAL
{
    public class DAL_MatHang
    {
        public DataTable GetAllMatHang()
        {
            string sql = @"SELECT mh.maMH, mh.maDM, dm.tenDM, mh.tenMH, mh.donGia, mh.soLuongTon
                           FROM MatHang mh
                           JOIN DanhMuc dm ON mh.maDM = dm.maDM";
            return KetNoi.docdulieu(sql);
        }
        // Lấy mặt hàng theo mã danh mục
        public DataTable GetMatHangTheoDanhMuc(string maDM)
        {
            string sql = $@"SELECT mh.maMH, mh.maDM, dm.tenDM, mh.tenMH, mh.donGia, mh.soLuongTon
                    FROM MatHang mh
                    JOIN DanhMuc dm ON mh.maDM = dm.maDM
                    WHERE mh.maDM = '{maDM}'";
            return KetNoi.docdulieu(sql);
        }
        public DataTable GetAllDanhMuc()
        {
            return KetNoi.docdulieu("SELECT maDM, tenDM FROM DanhMuc");
        }

        public DataTable TimKiem(string keyword)
        {
            string sql = $@"SELECT mh.maMH, mh.maDM, dm.tenDM, mh.tenMH, mh.donGia, mh.soLuongTon
                            FROM MatHang mh
                            JOIN DanhMuc dm ON mh.maDM = dm.maDM
                            WHERE mh.tenMH LIKE N'%{keyword}%' OR mh.maMH LIKE '%{keyword}%'";
            return KetNoi.docdulieu(sql);
        }

        public bool KiemTraMaTonTai(string maMH)
        {
            string sql = $"SELECT maMH FROM MatHang WHERE maMH='{maMH}'";
            return KetNoi.docdulieu(sql).Rows.Count > 0;
        }

        public bool Them(string maMH, string maDM, string tenMH, decimal donGia, decimal soLuongTon)
        {
            string sql = $@"INSERT INTO MatHang(maMH, maDM, tenMH, donGia, soLuongTon)
                            VALUES('{maMH}', '{maDM}', N'{tenMH}', {donGia}, {soLuongTon})";
            try
            {
                KetNoi.ThucThiTruyVan(sql);
                return true;
            }
            catch { return false; }
        }

        public bool Sua(string maMH, string maDM, string tenMH, decimal donGia, decimal soLuongTon)
        {
            string sql = $@"UPDATE MatHang
                            SET maDM='{maDM}', tenMH=N'{tenMH}', donGia={donGia}, soLuongTon={soLuongTon}
                            WHERE maMH='{maMH}'";
            try
            {
                KetNoi.ThucThiTruyVan(sql);
                return true;
            }
            catch { return false; }
        }

        public bool Xoa(string maMH)
        {
            string sql = $"DELETE FROM MatHang WHERE maMH='{maMH}'";
            try
            {
                KetNoi.ThucThiTruyVan(sql);
                return true;
            }
            catch { return false; }
        }
    }
}