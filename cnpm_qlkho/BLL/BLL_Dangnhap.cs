using cnpm_qlkho.DAL;

namespace cnpm_qlkho.BLL
{
    public class BLL_Dangnhap
    {
        DAL_Dangnhap dal = new DAL_Dangnhap();

        public string DangNhap(string user, string pass)
        {
            if (string.IsNullOrWhiteSpace(user) ||
                string.IsNullOrWhiteSpace(pass))
                return "empty";

            return dal.KiemTraDangNhap(user, pass);
        }

        // 👉 LẤY THÔNG TIN KH
        public (string maKH, string tenKH) LayThongTinKH(string user, string pass)
        {
            return dal.LayThongTinKH(user, pass);
        }
    }
}