using cnpm_qlkho.GUI;
using qlkhothongke;
using System;
using System.Windows.Forms;
using timkiem;

namespace cnpm_qlkho.GUINhanVien
{
    public partial class frm_nhanvien : Form
    {
        private Form activeForm = null;

        public frm_nhanvien()
        {
            InitializeComponent();
        }

        private void frm_nhanvien_Load(object sender, EventArgs e)
        {
            pnlKhoCon.Visible = false; // ẩn menu con ban đầu
        }

        // Mở form con
        private void openChildForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();     // ✅ đúng
            pnlContent.Controls.Add(childForm);

            childForm.BringToFront();
            childForm.Show();
        }

        // ===== MENU =====

        private void btnKho_Click(object sender, EventArgs e)
        {
            pnlKhoCon.Visible = !pnlKhoCon.Visible;
        }

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            openChildForm(new frmNhapXuatHang(true, ""));
        }

        private void btnXuatHang_Click(object sender, EventArgs e)
        {
            openChildForm(new frmNhapXuatHang(false, ""));
        }

        private void btnTonKho_Click(object sender, EventArgs e)
        {
            openChildForm(new frmQuanLyTonKho());
        }

        private void btnMatHang_Click(object sender, EventArgs e)
        {
            openChildForm(new nv());
        }

        private void btnNhapHang_Click_1(object sender, EventArgs e)
        {
            // Mở form nhập hàng vào trong panel
            openChildForm(new GUI.frmNhapXuatHang(true, "NV01"));
        }

        private void btnXuatHang_Click_1(object sender, EventArgs e)
        {
            // Mở form xuất hàng vào trong panel
            openChildForm(new GUI.frmNhapXuatHang(false, "NV01"));
        }

        private void btnDanhMuc_Click(object sender, EventArgs e)
        {
            openChildForm(new frmQuanlyDanhmuc());
        }

        private void btnthongke_Click(object sender, EventArgs e)
        {
            openChildForm(new frmthongke());
        }

        private void btntimkiem_Click(object sender, EventArgs e)
        {
            openChildForm(new Form1());
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show(
               "Bạn muốn đăng xuất?",
               "Xác nhận",
               MessageBoxButtons.YesNo);

            if (rs == DialogResult.Yes)
            {
                this.Close();
                new dangnhap().Show();
            }
        }

        private void btnLichSu_Click(object sender, EventArgs e)
        {
            openChildForm(new frm_Xemlichsu());
        }
    }
}