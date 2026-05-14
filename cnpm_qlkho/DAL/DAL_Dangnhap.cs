using System.Data;
using cnpm_qlkho.DAO;

namespace cnpm_qlkho.DAL
{
    public class DAL_Dangnhap
    {
        public string KiemTraDangNhap(string user, string pass)
        {
            user = user.Trim();
            pass = pass.Trim();

            string sql = $@"
        SELECT role 
        FROM Admin 
        WHERE tenDN='{user}' AND matKhau='{pass}'";

            DataTable dt = KetNoi.docdulieu(sql);

            if (dt.Rows.Count > 0)
            {
                string role = dt.Rows[0]["role"].ToString();

                if (role == "admin")
                    return "Admin";

                if (role == "kho")
                    return "Adminkho"; // 🔥 QUAN TRỌNG
            }

            // Nhân viên
            sql = $"SELECT * FROM NhanVien WHERE tenDN='{user}' AND matKhau='{pass}'";
            dt = KetNoi.docdulieu(sql);
            if (dt.Rows.Count > 0)
                return "NhanVien";

            // Khách hàng
            sql = $"SELECT * FROM KhachHang WHERE tenDN='{user}' AND matKhau='{pass}'";
            dt = KetNoi.docdulieu(sql);
            if (dt.Rows.Count > 0)
                return "KhachHang";

            return "fail";
        }

        // 👉 LẤY THÔNG TIN KHÁCH HÀNG
        public (string, string) LayThongTinKH(string user, string pass)
        {
            string sql = $"SELECT maKH, tenKH FROM KhachHang WHERE tenDN='{user}' AND matKhau='{pass}'";
            DataTable dt = KetNoi.docdulieu(sql);

            if (dt.Rows.Count > 0)
            {
                string ma = dt.Rows[0]["maKH"].ToString();
                string ten = dt.Rows[0]["tenKH"].ToString();
                return (ma, ten);
            }

            return ("", "");
        }
    }
}