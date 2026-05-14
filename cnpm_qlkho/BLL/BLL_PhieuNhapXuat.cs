using System.Data;
using System.Windows.Forms;
using cnpm_qlkho.DAL;

namespace cnpm_qlkho.BLL
{
    public class BLL_PhieuNhapXuat
    {
        private DAL_PhieuNhapXuat dal = new DAL_PhieuNhapXuat();

        public DataTable GetDanhSachPhieu(bool loaiPhieu) => dal.GetDanhSachPhieu(loaiPhieu);
        public DataTable GetChiTietPhieu(string maPhieu) => dal.GetChiTietPhieu(maPhieu);
        public DataTable GetDanhSachKH() => dal.GetDanhSachKH();
        public DataTable GetDanhSachMH() => dal.GetDanhSachMH();


        // Phiếu nhập - không cần maKH
        public string TaoPhieuNhap(string maNV)
        {
            if (string.IsNullOrWhiteSpace(maNV))
            {
                MessageBox.Show("Thiếu thông tin nhân viên!", "Cảnh báo");
                return null;
            }
            return dal.TaoPhieuNhap(maNV);
        }

        // Phiếu xuất - cần maKH
        public string TaoPhieuXuat(string maNV, string maKH)
        {
            if (string.IsNullOrWhiteSpace(maNV) || string.IsNullOrWhiteSpace(maKH))
            {
                MessageBox.Show("Vui lòng chọn khách hàng!", "Cảnh báo");
                return null;
            }
            return dal.TaoPhieuXuat(maNV, maKH);
        }
        public string TaoPhieu(string maNV, string maKH, bool loaiPhieu)
        {
            if (string.IsNullOrWhiteSpace(maNV) || string.IsNullOrWhiteSpace(maKH))
            {
                MessageBox.Show("Vui lòng chọn khách hàng!", "Cảnh báo");
                return null;
            }
            return dal.TaoPhieu(maNV, maKH, loaiPhieu);
        }

        public bool ThemChiTiet(string maPhieu, string maMH, int soLuong, long donGia, bool loaiPhieu)
        {
            if (string.IsNullOrWhiteSpace(maPhieu))
            {
                MessageBox.Show("Vui lòng tạo phiếu trước!", "Cảnh báo");
                return false;
            }
            if (soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0!", "Cảnh báo");
                return false;
            }
            // Kiểm tra tồn kho nếu là phiếu xuất
            if (!loaiPhieu && !dal.KiemTraTonKho(maMH, soLuong))
            {
                MessageBox.Show("Số lượng xuất vượt quá tồn kho!", "Cảnh báo");
                return false;
            }
            return dal.ThemChiTiet(maPhieu, maMH, soLuong, donGia);
        }

        public bool LuuPhieu(string maPhieu, bool loaiPhieu)
        {
            if (string.IsNullOrWhiteSpace(maPhieu))
            {
                MessageBox.Show("Chưa có phiếu để lưu!", "Cảnh báo");
                return false;
            }
            return dal.LuuPhieu(maPhieu, loaiPhieu);
        }

        public bool XoaPhieu(string maPhieu) => dal.XoaPhieu(maPhieu);
    }
}