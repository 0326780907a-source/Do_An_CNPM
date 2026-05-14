using cnpm_qlkho.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cnpm_qlkho.GUI
{
    public partial class quenmk : Form
    {
        BLL_QuenMatKhau bll = new BLL_QuenMatKhau();
        public quenmk()
        {
            InitializeComponent();
        }

        private void quenmk_Load(object sender, EventArgs e)
        {
            txtmk.UseSystemPasswordChar = true;
            pic_an.Visible = false;
            pic_hien.Visible = true;
        }

        private void lbthoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnxacnhan_Click(object sender, EventArgs e)
        {
            string user = txttk.Text.Trim();
            string newPass = txtmk.Text.Trim();
            string confirm = txtnewmk.Text.Trim();

            string kq = bll.DoiMatKhau(user, newPass, confirm);

            if (kq == "empty")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ!");
            }
            else if (kq == "notmatch")
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!");
            }
            else if (kq == "notfound")
            {
                MessageBox.Show("Không tìm thấy tài khoản!");
            }
            else if (kq == "ok")
            {
                MessageBox.Show("Đổi mật khẩu thành công!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Lỗi: " + kq);
            }
        }

        private void pic_hien_Click(object sender, EventArgs e)
        {
            txtmk.UseSystemPasswordChar = false;
            txtnewmk.UseSystemPasswordChar = false;

            pic_hien.Visible = false;
            pic_an.Visible = true;
        }

        private void pic_an_Click(object sender, EventArgs e)
        {
            txtmk.UseSystemPasswordChar = true;
            txtnewmk.UseSystemPasswordChar = true;

            pic_an.Visible = false;
            pic_hien.Visible = true;
        }
    }
}
