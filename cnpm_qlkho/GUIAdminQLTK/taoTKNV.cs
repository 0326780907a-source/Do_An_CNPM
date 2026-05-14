using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using cnpm_qlkho.DAO;
namespace cnpm_qlkho.GUIAdminQLTK
{
    public partial class frm_Lichsu : Form
    {
        public frm_Lichsu()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void groupBox1_Click(object sender, EventArgs e)
        {

        }

        private void txtten_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2GroupBox2_Click(object sender, EventArgs e)
        {

        }
        void LoadData()
        {
            string sql = @"SELECT maNV, tenNV, gioiTinh,
                   sdt, email, diaChi,
                   tenDN, trangThai
                   FROM NhanVien";

            DataTable dt = KetNoi.docdulieu(sql);

            dtg.DataSource = dt;
            dtg.Columns[0].HeaderText = "Mã NV";
            dtg.Columns[1].HeaderText = "Tên nhân viên";
            dtg.Columns[2].HeaderText = "Giới tính";
            dtg.Columns[3].HeaderText = "SĐT";
            dtg.Columns[4].HeaderText = "Email";
            dtg.Columns[5].HeaderText = "Địa chỉ";
            dtg.Columns[6].HeaderText = "Tên đăng nhập";
            dtg.Columns[7].HeaderText = "Trạng thái";
        }
        void LamMoi()
        {
            txtManv.Clear();
            txttenNV.Clear();
            txtSDT.Clear();
            txtMail.Clear();
           
            txtTenDN.Clear();
            txtMK.Clear();

            cbbgt.SelectedIndex = 0;
            cbbPQ.SelectedIndex = 0;

            txtManv.Focus();
        }
        private void taoTKNV_Load(object sender, EventArgs e)
        {
            cbbgt.Items.Add("Nam");
            cbbgt.Items.Add("Nữ");

            cbbPQ.Items.Add("Nhân viên kho");
            cbbPQ.Items.Add("Admin");

            cbbgt.SelectedIndex = 0;
            cbbPQ.SelectedIndex = 0;

            txtMK.PasswordChar = '*';

            LoadData();
            dtg.Dock = DockStyle.Fill;

            dtg.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtg.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dtg.RowTemplate.Height = 35;
            dtg.ColumnHeadersHeight = 40;

            dtg.EnableHeadersVisualStyles = false;

            dtg.ColumnHeadersDefaultCellStyle.BackColor = Color.Orange;
            dtg.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dtg.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            dtg.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dtg.DefaultCellStyle.SelectionBackColor = Color.DarkOrange;
            dtg.DefaultCellStyle.SelectionForeColor = Color.White;

            dtg.AlternatingRowsDefaultCellStyle.BackColor = Color.Gainsboro;

            dtg.BorderStyle = BorderStyle.None;
            dtg.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dtg.Columns[0].FillWeight = 15;
            dtg.Columns[1].FillWeight = 30;
            dtg.Columns[2].FillWeight = 15;
            dtg.Columns[3].FillWeight = 20;
            dtg.Columns[4].FillWeight = 35;
            dtg.Columns[5].FillWeight = 30;
            dtg.Columns[6].FillWeight = 25;
            dtg.Columns[7].FillWeight = 15;
        }

        private void btnTaoTK_Click(object sender, EventArgs e)
        {
            if (txtManv.Text == "")
            {
                MessageBox.Show("Chưa nhập mã nhân viên");
                txtManv.Focus();
                return;
            }

            if (txttenNV.Text == "")
            {
                MessageBox.Show("Chưa nhập tên nhân viên");
                txttenNV.Focus();
                return;
            }

            if (txtSDT.Text == "")
            {
                MessageBox.Show("Chưa nhập số điện thoại");
                txtSDT.Focus();
                return;
            }

            if (txtMail.Text == "")
            {
                MessageBox.Show("Chưa nhập email");
                txtMail.Focus();
                return;
            }

            if (txtDiaChi.Text == "")
            {
                MessageBox.Show("Chưa nhập địa chỉ");
                txtDiaChi.Focus();
                return;
            }

            if (txtTenDN.Text == "")
            {
                MessageBox.Show("Chưa nhập tên đăng nhập");
                txtTenDN.Focus();
                return;
            }

            if (txtMK.Text == "")
            {
                MessageBox.Show("Chưa nhập mật khẩu");
                txtMK.Focus();
                return;
            }
            KetNoi.moketnoi();

            string sql = @"INSERT INTO NhanVien
                  VALUES(@ma,@ten,@gt,@sdt,
                         @email,@dc,@mk,@tdn,1)";

            SqlCommand cmd = new SqlCommand(sql, KetNoi.cnn);

            cmd.Parameters.AddWithValue("@ma", txtManv.Text);
            cmd.Parameters.AddWithValue("@ten", txttenNV.Text);
            cmd.Parameters.AddWithValue("@gt", cbbgt.Text);
            cmd.Parameters.AddWithValue("@sdt", txtSDT.Text);
            cmd.Parameters.AddWithValue("@email", txtMail.Text);
            cmd.Parameters.AddWithValue("@dc", txtDiaChi.Text);
            cmd.Parameters.AddWithValue("@mk", txtMK.Text);
            cmd.Parameters.AddWithValue("@tdn", txtTenDN.Text);

            cmd.ExecuteNonQuery();

            KetNoi.DongKetNoi();

            MessageBox.Show("Thêm thành công");

            LoadData();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dtg_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            txtManv.Text =
                dtg.CurrentRow.Cells[0].Value.ToString();

            txttenNV.Text =
                dtg.CurrentRow.Cells[1].Value.ToString();

            cbbgt.Text =
                dtg.CurrentRow.Cells[2].Value.ToString();

            txtSDT.Text =
                dtg.CurrentRow.Cells[3].Value.ToString();

            txtMail.Text =
                dtg.CurrentRow.Cells[4].Value.ToString();
            txtDiaChi.Text =
               dtg.CurrentRow.Cells[5].Value.ToString();


            txtTenDN.Text =
                dtg.CurrentRow.Cells[6].Value.ToString();
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dtg_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            txtManv.Text =
              dtg.CurrentRow.Cells[0].Value.ToString();

            txttenNV.Text =
                dtg.CurrentRow.Cells[1].Value.ToString();

            cbbgt.Text =
                dtg.CurrentRow.Cells[2].Value.ToString();

            txtSDT.Text =
                dtg.CurrentRow.Cells[3].Value.ToString();

            txtMail.Text =
                dtg.CurrentRow.Cells[4].Value.ToString();
            txtDiaChi.Text =
               dtg.CurrentRow.Cells[5].Value.ToString();


            txtTenDN.Text =
                dtg.CurrentRow.Cells[6].Value.ToString();
        }
    }
}
