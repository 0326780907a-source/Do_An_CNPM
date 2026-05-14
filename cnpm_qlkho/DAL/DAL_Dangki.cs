using System;
using System.Data;
using System.Data.SqlClient;
using cnpm_qlkho.DAO;

namespace cnpm_qlkho.DAL
{
    public class DAL_Dangki
    {
        public string DangKy(string user, string pass, string email)
        {
            try
            {
                user = user.Trim();
                pass = pass.Trim();
                email = email.Trim();

                // kiểm tra trùng tài khoản
                string check = $"SELECT * FROM KhachHang WHERE tenDN = N'{user}'";
                DataTable dt = KetNoi.docdulieu(check);

                if (dt.Rows.Count > 0)
                    return "exist";

                // tạo mã KH
                string maKH = "KH" + new Random().Next(10000000, 99999999);

                // insert
                string sql = $@"
        INSERT INTO KhachHang
        (maKH, tenKH, gioiTinh, ngaySinh, sdt, email, diaChi, matKhau, tenDN)
        VALUES
        ('{maKH}', N'KhachHang', N'Nam', GETDATE(), '000', N'{email}', N'VN', N'{pass}', N'{user}')";

                KetNoi.ThucThiTruyVan(sql);

                return "ok";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}