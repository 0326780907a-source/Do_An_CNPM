using System;
using System.Data;
using cnpm_qlkho.DAL;

namespace cnpm_qlkho.BLL
{
    class BLL_BaoCao
    {
        public static DataTable LayTonKho(int thang, int nam) => DAL_BaoCao.GetTonKho(thang, nam);
        public static DataTable LayNhapKho(int thang, int nam) => DAL_BaoCao.GetNhapKho(thang, nam);
        public static DataTable LayXuatKho(int thang, int nam) => DAL_BaoCao.GetXuatKho(thang, nam);

        // Logic kiểm kê
        public static DataTable LayDSHangHoaKiemKe() => DAL_BaoCao.GetHangHoaKiemKe();
        public static string TaoMaKiemKe() => "PKK-" + DateTime.Now.ToString("ddMMyy-HHmm");
        public static bool ThucHienKiemKe(string maNV, string ghiChu, DataTable dt) =>
            DAL_BaoCao.LuuKiemKe(TaoMaKiemKe(), maNV, ghiChu, dt);
    }
}