using cnpm_qlkho.BLL;
using cnpm_qlkho.GUI.GUIKHACHHANG;
using cnpm_qlkho.GUIAdminQLKho;
using cnpm_qlkho.GUIAdminQLTK;
using cnpm_qlkho.GUINhanVien;
using System;
using System.Windows.Forms;

namespace cnpm_qlkho.GUI
{
    public partial class dangnhap : Form
    {
        BLL_Dangnhap bll = new BLL_Dangnhap();

        public dangnhap()
        {
            InitializeComponent();
        }

        private void btndangnhap_Click(object sender, EventArgs e)
        {
            string user = txttk.Text.Trim();
            string pass = txtmk.Text.Trim();

            string kq = bll.DangNhap(user, pass);

            switch (kq)
            {
                case "empty":
                    MessageBox.Show("Vui lòng nhập đầy đủ!");
                    break;

                case "Admin":
                    MessageBox.Show("Đăng nhập Admin thành công");
                    new QLTK().Show();
                    this.Hide();
                    break;
                case "Adminkho":
                    MessageBox.Show("Đăng nhập Admin kho thành công");
                    new frmquanlykho().Show(); // 👈 form kho của bạn
                    this.Hide();
                    break;

                case "NhanVien":
                    MessageBox.Show("Đăng nhập Nhân viên thành công");
                    new frm_nhanvien().Show();
                    this.Hide();
                    break;

                case "KhachHang":
                    MessageBox.Show("Đăng nhập Khách hàng thành công");

                    // 🔥 LẤY THÔNG TIN KH
                    var info = bll.LayThongTinKH(user, pass);

                    if (string.IsNullOrEmpty(info.maKH))
                    {
                        MessageBox.Show("Lỗi lấy thông tin khách hàng!");
                        return;
                    }

                    frm_khachhang f = new frm_khachhang(info.maKH, info.tenKH);
                    f.Show();

                    this.Hide();
                    break;

                default:
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                    break;
            }
        }

        // ✅ HÀM LOAD FORM DÙNG LẠI
        private void LoadForm(Form frm)
        {
            // Xóa form cũ (chỉ xóa Form, giữ background)
            foreach (Control ctrl in gunadangnhap.Controls)
            {
                if (ctrl is Form)
                {
                    gunadangnhap.Controls.Remove(ctrl);
                    ctrl.Dispose();
                    break;
                }
            }

            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            gunadangnhap.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        // 👉 Click qua đăng ký
        private void label5_Click(object sender, EventArgs e)
        {
            dangki frm = new dangki();

            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            gunadangnhap.Controls.Add(frm);

            guna2Panel2.Hide();   // 👈 Ẩn login
            frm.Show();

            btnback.Visible = true; // 👈 hiện nút back
        }

        private void lbquenmk_Click(object sender, EventArgs e)
        {
            quenmk frm = new quenmk();

            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            // ❌ XÓA form cũ trước khi add mới (quan trọng)
            foreach (Control ctrl in gunadangnhap.Controls)
            {
                if (ctrl is Form)
                {
                    gunadangnhap.Controls.Remove(ctrl);
                    ctrl.Dispose();
                    break;
                }
            }

            gunadangnhap.Controls.Add(frm);

            guna2Panel2.Hide();   // ẩn login panel
            frm.Show();

            btnback.Visible = true;
        }

        private void dangnhap_Load(object sender, EventArgs e)
        {
            txtmk.UseSystemPasswordChar = true;
            pic_an.Visible = false;   
            pic_hien.Visible = true;
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            // 1. Xóa tất cả form đang load trong panel
            for (int i = gunadangnhap.Controls.Count - 1; i >= 0; i--)
            {
                Control ctrl = gunadangnhap.Controls[i];

                if (ctrl is Form)
                {
                    gunadangnhap.Controls.Remove(ctrl);
                    ctrl.Dispose();
                }
            }

            // 2. Reset UI về login gốc
            guna2Panel2.Visible = true;
            guna2Panel2.BringToFront();

            // 3. Ẩn nút back
            btnback.Visible = false;
        }

        private void pic_an_Click(object sender, EventArgs e)
        {
            txtmk.UseSystemPasswordChar = true; // ẩn lại

            pic_an.Visible = false;
            pic_hien.Visible = true;
        }

        private void pic_hien_Click(object sender, EventArgs e)
        {
            txtmk.UseSystemPasswordChar = false; // hiện mật khẩu

            pic_hien.Visible = false;
            pic_an.Visible = true;
        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}