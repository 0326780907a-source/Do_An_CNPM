using System;
using System.Data;
using cnpm_qlkho.DAL;

namespace cnpm_qlkho.BLL
{
    class BLL_KhachHang
    {
        DAL_KhachHang dal = new DAL_KhachHang();

        public DataTable LayPhieuTheoKH(string maKH)
        {
            return dal.GetPhieu(maKH);
        }

        public DataTable LayPhieuDaTra(string maKH)
        {
            return dal.GetPhieuDaTra(maKH);
        }

        public DataTable LayChiTietPhieu(string maPhieu)
        {
            return dal.GetChiTiet(maPhieu);
        }

        public DataTable TimPhieu(string maKH, string keyword)
        {
            return dal.TimPhieu(maKH, keyword);
        }

        public bool TraHang(string maPhieu, string maKH)
        {
            try
            {
                string maPhieuTra = "PT" + DateTime.Now.Ticks.ToString().Substring(10);

                dal.InsertTra(maPhieuTra, maKH, maPhieu);
                dal.UpdateKho(maPhieu);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public int DemPhieuTra(string maKH)
        {
            return dal.CountTra(maKH);
        }
    }
}