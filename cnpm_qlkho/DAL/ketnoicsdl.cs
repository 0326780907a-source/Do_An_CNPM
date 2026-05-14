using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cnpm_qlkho.DAO
{
    class KetNoi
    {
        public static SqlConnection cnn = new SqlConnection();
        public static void moketnoi()
        {
            try
            {
                string sqlcon = @"Data Source=MSI\SQLEXPRESS;Initial Catalog=doannganhCNPM_FINAL;Integrated Security=True";

                // BẠN ĐÃ THIẾU DÒNG NÀY:
                cnn.ConnectionString = sqlcon;

                if (cnn.State == ConnectionState.Closed)
                    cnn.Open();
            }
            catch (Exception)
            {
                MessageBox.Show("Ket noi khong thanh cong");
            }
        }  
        public static void DongKetNoi()
        {
            if (cnn.State == ConnectionState.Open)
                cnn.Close();
            
        }
        public static DataTable docdulieu(string sql)
        {
            moketnoi();
            SqlCommand cd = new SqlCommand(sql, cnn);
            SqlDataReader dr = cd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dr);
            DongKetNoi();
            return dt;
        }
        public static void ThucThiTruyVan(string sql)
        {
            moketnoi();
            SqlCommand cmd = new SqlCommand(sql, cnn);
            cmd.ExecuteNonQuery();
            DongKetNoi();
        }
    }
}
