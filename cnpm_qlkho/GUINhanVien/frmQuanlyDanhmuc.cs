using cnpm_qlkho.DAO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cnpm_qlkho.GUINhanVien
{
    public partial class frmQuanlyDanhmuc : Form
    {
        public frmQuanlyDanhmuc()
        {
            InitializeComponent();
        }

        // Tải dữ liệu lên DataGridView
        void LoadDanhMuc()
        {
            try
            {
                string sql = "SELECT * FROM DanhMuc";
                dtg.DataSource = KetNoi.docdulieu(sql);
                // Với Guna2DataGridView, định dạng cột sẽ đẹp hơn nếu chỉnh trong Designer
                // hoặc dùng code:
                dtg.Columns[0].HeaderText = "Mã Danh Mục";
                dtg.Columns[1].HeaderText = "Tên Danh Mục";
                dtg.Columns[2].HeaderText = "Mô Tả";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void frmQuanlyDanhmuc_Load(object sender, EventArgs e)
        {
            LoadDanhMuc();

            // Load dữ liệu cho các ComboBox Guna2
            cbbSapxep.Items.Clear();
            cbbSapxep.Items.Add("Mã danh mục");
            cbbSapxep.Items.Add("Tên danh mục");
            cbbSapxep.SelectedIndex = 0;

            cbbThutu.Items.Clear();
            cbbThutu.Items.Add("Tăng dần");
            cbbThutu.Items.Add("Giảm dần");
            cbbThutu.SelectedIndex = 0;
        }

        // Đổ dữ liệu từ Grid lên các TextBox khi click vào dòng
        private void dtg_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Sử dụng RowIndex để tránh lỗi khi click vào Header
            int i = e.RowIndex;
            if (i >= 0)
            {
                txtMa.Text = dtg.Rows[i].Cells[0].Value.ToString();
                txtTen.Text = dtg.Rows[i].Cells[1].Value.ToString();
                txtMota.Text = dtg.Rows[i].Cells[2].Value.ToString();

                // Khóa mã lại không cho sửa nếu là chế độ cập nhật (tùy chọn)
                // txtMa.ReadOnly = true; 
            }
        }

        // Chức năng Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMa.Text) || string.IsNullOrEmpty(txtTen.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên danh mục!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sql = string.Format("INSERT INTO DanhMuc(maDM, tenDM, moTa) VALUES('{0}', N'{1}', N'{2}')",
                                        txtMa.Text, txtTen.Text, txtMota.Text);

            try
            {
                KetNoi.ThucThiTruyVan(sql);
                MessageBox.Show("Thêm danh mục mới thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhMuc();
                ClearText();
            }
            catch
            {
                MessageBox.Show("Lỗi: Mã danh mục đã tồn tại!", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Chức năng Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMa.Text)) return;

            string sql = string.Format("UPDATE DanhMuc SET tenDM = N'{0}', moTa = N'{1}' WHERE maDM = '{2}'",
                                        txtTen.Text, txtMota.Text, txtMa.Text);

            KetNoi.ThucThiTruyVan(sql);
            MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo");
            LoadDanhMuc();
        }

        // Chức năng Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMa.Text)) return;

            // Kiểm tra ràng buộc khóa ngoại trước khi xóa
            string check = "SELECT * FROM MatHang WHERE maDM = '" + txtMa.Text + "'";
            DataTable dt = KetNoi.docdulieu(check);

            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Không thể xóa! Danh mục này đang chứa sản phẩm.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (MessageBox.Show("Bạn chắc chắn muốn xóa danh mục này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "DELETE FROM DanhMuc WHERE maDM = '" + txtMa.Text + "'";
                KetNoi.ThucThiTruyVan(sql);
                LoadDanhMuc();
                ClearText();
            }
        }

        // Chức năng Làm mới (Reset form)
        private void btnTimkim_Click(object sender, EventArgs e) // Đây là nút Làm mới
        {
            ClearText();
            txtTimdanhmuc.Clear();
            LoadDanhMuc();
            txtMa.Focus();
        }

        // Chức năng Lọc dữ liệu
        private void btnLoc_Click(object sender, EventArgs e)
        {
            string cot = (cbbSapxep.Text == "Tên danh mục") ? "tenDM" : "maDM";
            string thuTu = (cbbThutu.Text == "Giảm dần") ? "DESC" : "ASC";

            string sql = string.Format("SELECT * FROM DanhMuc ORDER BY {0} {1}", cot, thuTu);
            dtg.DataSource = KetNoi.docdulieu(sql);
        }

        // Chức năng Tìm kiếm theo tên
        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM DanhMuc WHERE tenDM LIKE N'%" + txtTimdanhmuc.Text + "%'";
            dtg.DataSource = KetNoi.docdulieu(sql);
        }

        void ClearText()
        {
            txtMa.Clear();
            txtTen.Clear();
            txtMota.Clear();
            // txtMa.ReadOnly = false;
        }

        private void frmQuanlyDanhmuc_Load_1(object sender, EventArgs e)
        {

        }

        private void dtg_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tnThem_Click(object sender, EventArgs e)
        {

        }

        private void gbDanhSach_Click(object sender, EventArgs e)
        {

        }
    }
}