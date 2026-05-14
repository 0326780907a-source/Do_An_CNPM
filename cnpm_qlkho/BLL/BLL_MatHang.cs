using System.Data;
using System.Windows.Forms;
using cnpm_qlkho.DAL;

namespace cnpm_qlkho.BLL
{
    public class BLL_MatHang
    {
        private DAL_MatHang dal = new DAL_MatHang();

        public DataTable GetAllMatHang() => dal.GetAllMatHang();
        public DataTable GetAllDanhMuc() => dal.GetAllDanhMuc();
        public DataTable TimKiem(string keyword) => dal.TimKiem(keyword);
        public DataTable GetMatHangTheoDanhMuc(string maDM) => dal.GetMatHangTheoDanhMuc(maDM);
        public bool Them(string maMH, string maDM, string tenMH, decimal donGia, decimal soLuongTon)
        {
            if (string.IsNullOrWhiteSpace(maMH) || string.IsNullOrWhiteSpace(maDM)
                || string.IsNullOrWhiteSpace(tenMH))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo");
                return false;
            }
            if (dal.KiemTraMaTonTai(maMH))
            {
                MessageBox.Show("Mã mặt hàng đã tồn tại!", "Cảnh báo");
                return false;
            }
            if (donGia < 0 || soLuongTon < 0)
            {
                MessageBox.Show("Đơn giá và số lượng không được âm!", "Cảnh báo");
                return false;
            }
            return dal.Them(maMH, maDM, tenMH, donGia, soLuongTon);
        }

        public bool Sua(string maMH, string maDM, string tenMH, decimal donGia, decimal soLuongTon)
        {
            if (string.IsNullOrWhiteSpace(maMH))
            {
                MessageBox.Show("Vui lòng chọn mặt hàng cần sửa!", "Cảnh báo");
                return false;
            }
            return dal.Sua(maMH, maDM, tenMH, donGia, soLuongTon);
        }

        public bool Xoa(string maMH)
        {
            if (string.IsNullOrWhiteSpace(maMH))
            {
                MessageBox.Show("Vui lòng chọn mặt hàng cần xóa!", "Cảnh báo");
                return false;
            }
            return dal.Xoa(maMH);
        }
    }
}