using cnpm_qlkho.BLL;
using cnpm_qlkho.GUI;
using qlkhothongke;
using System;
using System.Windows.Forms;
using cnpm_qlkho.GUIAdminQLTK;
namespace cnpm_qlkho.GUIAdminQLTK
{
    public partial class QLTK : Form
    {
        public QLTK()
        {
            InitializeComponent();
            this.AutoScroll = true;
        }

        void loadData()
        {
            dtg_tknv.DataSource = BLL_TaiKhoan.loadNV();
            dtg_tkkh.DataSource = BLL_TaiKhoan.loadKH();
            dtg_tkqlkho.DataSource = BLL_TaiKhoan.loadAD();
        }

        private void QLTK_Load(object sender, EventArgs e)
        {
            loadData();
        }

        // ===== KHÓA =====
        private void btnthem_Click(object sender, EventArgs e)
        {
            if (dtg_tknv.CurrentRow != null)
            {
                string ma = dtg_tknv.CurrentRow.Cells[0].Value.ToString();
                BLL_TaiKhoan.khoaNV(ma);
            }
            else if (dtg_tkkh.CurrentRow != null)
            {
                string ma = dtg_tkkh.CurrentRow.Cells[0].Value.ToString();
                BLL_TaiKhoan.khoaKH(ma);
            }
            else if (dtg_tkqlkho.CurrentRow != null)
            {
                string ma = dtg_tkqlkho.CurrentRow.Cells[0].Value.ToString();
                BLL_TaiKhoan.khoaAD(ma);
            }

            MessageBox.Show("Đã khóa tài khoản");
            loadData();
        }

        // ===== SỬA =====
        private void btnsua_Click(object sender, EventArgs e)
        {
            if (dtg_tknv.CurrentRow != null)
            {
                string ma = dtg_tknv.CurrentRow.Cells[0].Value.ToString();
                BLL_TaiKhoan.suaNV(ma, "Sửa NV", "user", "123");
            }
            else if (dtg_tkkh.CurrentRow != null)
            {
                string ma = dtg_tkkh.CurrentRow.Cells[0].Value.ToString();
                BLL_TaiKhoan.suaKH(ma, "Sửa KH", "user", "123");
            }
            else if (dtg_tkqlkho.CurrentRow != null)
            {
                string ma = dtg_tkqlkho.CurrentRow.Cells[0].Value.ToString();
                BLL_TaiKhoan.suaAD(ma, "Admin", "admin", "123");
            }

            loadData();
        }

        // ===== XÓA (nếu vẫn muốn dùng) =====
        private void btnxoa_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Khuyên dùng KHÓA thay vì XÓA!");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dtg_tknv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtg_tknv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dtg_tknv.Rows[e.RowIndex];

                    txtma.Text = row.Cells["maNV"].Value.ToString();
                    txtten.Text = row.Cells["tenNV"].Value.ToString();
                    txttendn.Text = row.Cells["tenDN"].Value.ToString();
                    txtmk.Text = row.Cells["matKhau"].Value.ToString();

                object value = row.Cells["trangThai"].Value;
                bool trangThai = value != DBNull.Value && Convert.ToBoolean(value);

                txttrangthai.Text = trangThai ? "Hoạt động" : "Bị khóa";
            }
            
        }

        private void dtg_tkkh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtg_tkkh.Rows[e.RowIndex];

                txtma.Text = row.Cells["maKH"].Value.ToString();
                txtten.Text = row.Cells["tenKH"].Value.ToString();
                txttendn.Text = row.Cells["tenDN"].Value.ToString();
                txtmk.Text = row.Cells["matKhau"].Value.ToString();

                object value = row.Cells["trangThai"].Value;
                bool trangThai = value != DBNull.Value && Convert.ToBoolean(value);

                txttrangthai.Text = trangThai ? "Hoạt động" : "Bị khóa";
            }
        }

        private void dtg_tkqlkho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtg_tkqlkho.Rows[e.RowIndex];

                txtma.Text = row.Cells["maAD"].Value.ToString();
                txtten.Text = row.Cells["tenAD"].Value.ToString();
                txttendn.Text = row.Cells["tenDN"].Value.ToString();
                txtmk.Text = row.Cells["matKhau"].Value.ToString();

                object value = row.Cells["trangThai"].Value;
                bool trangThai = value != DBNull.Value && Convert.ToBoolean(value);

                txttrangthai.Text = trangThai ? "Hoạt động" : "Bị khóa";
            }
        }

        private void btnsua_Click_1(object sender, EventArgs e)
        {// Dùng Trim() để cắt khoảng trắng dư do kiểu CHAR(10) trong SQL gây ra
            string ma = txtma.Text.Trim();
            string ten = txtten.Text.Trim();
            string user = txttendn.Text.Trim();
            string pass = txtmk.Text.Trim();

            if (string.IsNullOrEmpty(ma))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Dựa vào ký tự đầu của Mã để biết đang thao tác trên bảng nào
            if (ma.StartsWith("NV"))
            {
                BLL_TaiKhoan.suaNV(ma, ten, user, pass);
            }
            else if (ma.StartsWith("KH"))
            {
                BLL_TaiKhoan.suaKH(ma, ten, user, pass);
            }
            else if (ma.StartsWith("AD"))
            {
                BLL_TaiKhoan.suaAD(ma, ten, user, pass);
            }

            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            loadData();
        }

        private void btnxoa_Click_1(object sender, EventArgs e)
        {
            if (dtg_tknv.CurrentRow != null)
            {
                string ma = dtg_tknv.CurrentRow.Cells[0].Value.ToString();
                BLL_TaiKhoan.xoaNV(ma);
            }
            else if (dtg_tkkh.CurrentRow != null)
            {
                string ma = dtg_tkkh.CurrentRow.Cells[0].Value.ToString();
                BLL_TaiKhoan.xoaKH(ma);
            }
            else if (dtg_tkqlkho.CurrentRow != null)
            {
                string ma = dtg_tkqlkho.CurrentRow.Cells[0].Value.ToString();
                BLL_TaiKhoan.xoaAD(ma);
            }
            loadData();
        }

        private void bt_DangXuat_Click(object sender, EventArgs e)
        {
            dangnhap dn = new dangnhap();
            dn.Show();

            this.Hide();
        }

        private void lb_Thoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frm_Lichsu f = new frm_Lichsu();
            f.Show();

            this.Hide();
        }
    }
}