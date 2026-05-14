using cnpm_qlkho.DAO;
using System;
using System.Data;

namespace cnpm_qlkho.DAL
{
    public class Dal_QuenMK
    {
        public string CapNhatMatKhau(string user, string newPass)
        {
            try
            {
                string check =
                $@"
        SELECT tenDN FROM KhachHang WHERE tenDN='{user}'
        UNION
        SELECT tenDN FROM NhanVien WHERE tenDN='{user}'
        UNION
        SELECT tenDN FROM Admin WHERE tenDN='{user}'
        ";

                DataTable dt = KetNoi.docdulieu(check);

                if (dt.Rows.Count == 0)
                    return "notfound";

                string sql1 = $"UPDATE KhachHang SET matKhau='{newPass}' WHERE tenDN='{user}'";
                KetNoi.ThucThiTruyVan(sql1);

                string sql2 = $"UPDATE NhanVien SET matKhau='{newPass}' WHERE tenDN='{user}'";
                KetNoi.ThucThiTruyVan(sql2);

                string sql3 = $"UPDATE Admin SET matKhau='{newPass}' WHERE tenDN='{user}'";
                KetNoi.ThucThiTruyVan(sql3);

                return "ok";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}