using System;
using System.Windows.Forms;
using cnpm_qlkho.BLL;

namespace cnpm_qlkho.GUI
{
    public partial class dangki : Form
    {
        BLL_Dangki bll = new BLL_Dangki();

        public event Action OnBack;

        public dangki()
        {
            InitializeComponent();
        }

        private void dangki_Load(object sender, EventArgs e)
        {
            pic_an.Visible = false;
            pic_hien.Visible = true;

            txtmk.UseSystemPasswordChar = true;
            tknhaplaimk.UseSystemPasswordChar = true;
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string user = txttk.Text.Trim();
            string pass = txtmk.Text.Trim();
            string repass = tknhaplaimk.Text.Trim();
            string email = tkemail.Text.Trim();

            if (string.IsNullOrWhiteSpace(user) ||
                string.IsNullOrWhiteSpace(pass) ||
                string.IsNullOrWhiteSpace(repass) ||
                string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ!");
                return;
            }

            if (pass != repass)
            {
                MessageBox.Show("Mật khẩu không khớp!");
                return;
            }

            string kq = bll.DangKy(user, pass, email);

            if (kq == "ok")
            {
                MessageBox.Show("Đăng ký thành công!");

                txttk.Clear();
                txtmk.Clear();
                tknhaplaimk.Clear();
                tkemail.Clear();

                txttk.Focus();
            }
            else if (kq == "exist")
            {
                MessageBox.Show("Tài khoản đã tồn tại!");
            }
            else
            {
                MessageBox.Show("Lỗi: " + kq); // 🔥 hiện lỗi thật
            }
        }

        // 👉 quay lại login
        private void lbthoat_Click(object sender, EventArgs e)
        {
            OnBack?.Invoke();
        }

        // 👁 HIỆN PASS
        private void pic_hien_Click(object sender, EventArgs e)
        {
            txtmk.UseSystemPasswordChar = false;
            tknhaplaimk.UseSystemPasswordChar = false;

            pic_hien.Visible = false;
            pic_an.Visible = true;
        }

        // 🙈 ẨN PASS
        private void pic_an_Click(object sender, EventArgs e)
        {
            txtmk.UseSystemPasswordChar = true;
            tknhaplaimk.UseSystemPasswordChar = true;

            pic_an.Visible = false;
            pic_hien.Visible = true;
        }
    }
}