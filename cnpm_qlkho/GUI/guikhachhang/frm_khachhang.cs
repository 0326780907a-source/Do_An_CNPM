using System;
using System.Windows.Forms;
using cnpm_qlkho.BLL;

namespace cnpm_qlkho.GUI.GUIKHACHHANG
{
    public partial class frm_khachhang : Form
    {
        BLL_KhachHang bll = new BLL_KhachHang();

        string maKH = "";
        string tenKH = "";

        public frm_khachhang(string _maKH, string _tenKH)
        {
            InitializeComponent();
            maKH = _maKH;
            tenKH = _tenKH;
        }

        // ================= LOAD FORM =================
        private void frm_khachhang_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maKH))
            {
                MessageBox.Show("Không có thông tin khách hàng!");
                this.Close();
                return;
            }

            lbTenKH.Text = tenKH;

            LoadPhieu();        // bên trái (chưa trả)
            LoadPhieuDaTra();   // bên phải (đã trả)
            LoadThongKe();
        }

        // ================= LOAD PHIẾU CHƯA TRẢ =================
        void LoadPhieu()
        {
            dgvPhieu.DataSource = bll.LayPhieuTheoKH(maKH);
        }

        // ================= LOAD PHIẾU ĐÃ TRẢ =================
        void LoadPhieuDaTra()
        {
            dgvPhieuDaTra.DataSource = bll.LayPhieuDaTra(maKH);
        }

        // ================= CLICK PHIẾU =================
        private void dgvPhieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0
                && dgvPhieu.Rows[e.RowIndex].Cells["maPhieuNX"].Value != null)
            {
                string maPhieu = dgvPhieu.Rows[e.RowIndex]
                                            .Cells["maPhieuNX"]
                                            .Value.ToString();

                dgvChiTiet.DataSource = bll.LayChiTietPhieu(maPhieu);
            }
        }

        // ================= TÌM KIẾM =================
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maKH)) return;

            dgvPhieu.DataSource = bll.TimPhieu(maKH, txtSearch.Text);
        }

        // ================= TRẢ HÀNG =================
        private void btnTraHang_Click(object sender, EventArgs e)
        {
            if (dgvPhieu.CurrentRow == null)
            {
                MessageBox.Show("Chọn phiếu cần trả!");
                return;
            }

            string maPhieu = dgvPhieu.CurrentRow
                                      .Cells["maPhieuNX"]
                                      .Value.ToString();

            DialogResult rs = MessageBox.Show(
                "Bạn chắc chắn muốn trả phiếu này?",
                "Xác nhận",
                MessageBoxButtons.YesNo);

            if (rs == DialogResult.Yes)
            {
                bool kq = bll.TraHang(maPhieu, maKH);

                if (kq)
                {
                    MessageBox.Show("Trả hàng thành công!");

                    LoadPhieu();        // ❌ mất bên trái
                    LoadPhieuDaTra();   // ✅ hiện bên phải

                    dgvChiTiet.DataSource = null;

                    LoadThongKe();
                }
                else
                {
                    MessageBox.Show("Trả hàng thất bại!");
                }
            }
        }

        // ================= LOAD LẠI =================
        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadPhieu();
            LoadPhieuDaTra();
            dgvChiTiet.DataSource = null;
        }

        // ================= THỐNG KÊ =================
        void LoadThongKe()
        {
            int tong = bll.DemPhieuTra(maKH);
            lbThongKe.Text = "📊 Tổng số phiếu đã trả: " + tong;
        }

        // ================= ĐĂNG XUẤT =================
        private void btnLogout_Click(object sender, EventArgs e)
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

        private void dgvChiTiet_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void header_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}