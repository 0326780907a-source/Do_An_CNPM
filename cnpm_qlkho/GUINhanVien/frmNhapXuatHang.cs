using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using cnpm_qlkho.BLL;

namespace cnpm_qlkho.GUI
{
    public partial class frmNhapXuatHang : Form
    {
        private BLL_PhieuNhapXuat bll = new BLL_PhieuNhapXuat();
        private bool _loaiPhieu;       // true = Nhập, false = Xuất
        private string _maNV;
        private string _maPhieuHienTai = null;
        private DataTable _dtChiTiet = new DataTable();

        public frmNhapXuatHang(bool loaiPhieu, string maNV)
        {
            InitializeComponent();
            this.AutoScroll = true;
            _loaiPhieu = loaiPhieu;
            _maNV = maNV;
        }

        private void frmNhapXuatHang_Load(object sender, EventArgs e)
        {
            this.Text = _loaiPhieu ? "Quản Lý Nhập Hàng" : "Quản Lý Xuất Hàng";
            lblTitle.Text = _loaiPhieu ? "QUẢN LÝ NHẬP HÀNG" : "QUẢN LÝ XUẤT HÀNG";

            // Ẩn khách hàng nếu là phiếu NHẬP
            cmbKhachHang.Visible = !_loaiPhieu;
           // lblKhachHang.Visible = !_loaiPhieu; // label "Khách hàng"

            btnTaoPhieu.BackColor = _loaiPhieu
                ? Color.FromArgb(34, 139, 34)
                : Color.FromArgb(200, 50, 50);

            if (!_loaiPhieu) LoadKhachHang();
            LoadMatHang();
            LoadDanhSachPhieu();

            _dtChiTiet.Columns.Add("maMH");
            _dtChiTiet.Columns.Add("Tên mặt hàng");
            _dtChiTiet.Columns.Add("Số lượng");
            _dtChiTiet.Columns.Add("Đơn giá");
            _dtChiTiet.Columns.Add("Thành tiền");
            dgvChiTiet.DataSource = _dtChiTiet;
        }

        // ── Load dữ liệu ───────────────────────────────────────────
        private void LoadKhachHang()
        {
            DataTable dt = bll.GetDanhSachKH();
            cmbKhachHang.DataSource = dt;
            cmbKhachHang.DisplayMember = "tenKH";
            cmbKhachHang.ValueMember = "maKH";
            cmbKhachHang.SelectedIndex = -1;
        }

        private void LoadMatHang()
        {
            DataTable dt = bll.GetDanhSachMH();
            cmbMatHang.DataSource = dt;
            cmbMatHang.DisplayMember = "HienThi";
            cmbMatHang.ValueMember = "maMH";
            cmbMatHang.SelectedIndex = -1;
        }

        private void LoadDanhSachPhieu()
        {
            dgvDanhSachPhieu.DataSource = bll.GetDanhSachPhieu(_loaiPhieu);

            dgvDanhSachPhieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDanhSachPhieu.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvDanhSachPhieu.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            if (dgvDanhSachPhieu.Columns.Count == 0) return;

            dgvDanhSachPhieu.Columns["maPhieuNX"].HeaderText = "Mã phiếu";
            dgvDanhSachPhieu.Columns["ngayLap"].HeaderText = "Ngày lập";
            dgvDanhSachPhieu.Columns["tongSoLuong"].HeaderText = "Tổng SL";
            dgvDanhSachPhieu.Columns["tenNV"].HeaderText = "Nhân viên";
            dgvDanhSachPhieu.Columns["tenKH"].HeaderText = "Khách hàng";
            dgvDanhSachPhieu.Columns["loai"].HeaderText = "Loại";
        }

        // ── Tạo phiếu mới ─────────────────────────────────────────
        private void btnTaoPhieu_Click(object sender, EventArgs e)
        {
            if (_loaiPhieu)
            {
                // NHẬP - không cần khách hàng
                _maPhieuHienTai = bll.TaoPhieuNhap(_maNV);
            }
            else
            {
                // XUẤT - cần khách hàng
                if (cmbKhachHang.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn khách hàng!", "Cảnh báo");
                    return;
                }
                string maKH = cmbKhachHang.SelectedValue.ToString().Trim();
                _maPhieuHienTai = bll.TaoPhieuXuat(_maNV, maKH);
            }

            if (_maPhieuHienTai != null)
            {
                lblMaPhieu.Text = "Mã phiếu: " + _maPhieuHienTai;
                _dtChiTiet.Rows.Clear();
                MessageBox.Show("Tạo phiếu thành công! Mã: " + _maPhieuHienTai);
            }
        }

        // ── Thêm mặt hàng vào chi tiết ────────────────────────────
        private void btnThemMH_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_maPhieuHienTai))
            {
                MessageBox.Show("Vui lòng tạo phiếu trước!", "Cảnh báo");
                return;
            }
            if (cmbMatHang.SelectedValue == null) return;

            string maMH = cmbMatHang.SelectedValue.ToString().Trim();
            string tenMH = cmbMatHang.Text.Split('(')[0].Trim();
            int soLuong = (int)numSoLuong.Value;
            long donGia = (long)numDonGia.Value;
            long thanhTien = soLuong * donGia;

            bool ok = bll.ThemChiTiet(_maPhieuHienTai, maMH, soLuong, donGia, _loaiPhieu);
            if (ok)
            {
                _dtChiTiet.Rows.Add(maMH, tenMH, soLuong, donGia, thanhTien);
                TinhTongTien();
            }
        }

        // ── Xóa dòng chi tiết ─────────────────────────────────────
        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null) return;
            dgvChiTiet.Rows.Remove(dgvChiTiet.CurrentRow);
            TinhTongTien();
        }

        // ── Lưu phiếu (cập nhật tồn kho) ─────────────────────────
        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_maPhieuHienTai))
            {
                MessageBox.Show("Chưa có phiếu để lưu!", "Cảnh báo");
                return;
            }
            if (_dtChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có mặt hàng nào trong phiếu!", "Cảnh báo");
                return;
            }

            string loaiText = _loaiPhieu ? "nhập" : "xuất";
            if (MessageBox.Show($"Xác nhận lưu phiếu {loaiText}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            bool ok = bll.LuuPhieu(_maPhieuHienTai, _loaiPhieu);
            if (ok)
            {
                MessageBox.Show($"Lưu phiếu {loaiText} thành công!", "Thông báo");
                LoadDanhSachPhieu();
                LoadMatHang(); // Refresh tồn kho mới
                _dtChiTiet.Rows.Clear();
                _maPhieuHienTai = null;
                lblMaPhieu.Text = "Mã phiếu: (chưa tạo)";
                lblTongTien.Text = "Tổng tiền: 0 VNĐ";
                cmbKhachHang.SelectedIndex = -1;
            }
        }

        // ── Click vào danh sách phiếu → xem chi tiết ──────────────
        private void dgvDanhSachPhieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string maPhieu = dgvDanhSachPhieu.Rows[e.RowIndex]
                             .Cells["maPhieuNX"].Value?.ToString().Trim();
            if (string.IsNullOrEmpty(maPhieu)) return;

            DataTable dt = bll.GetChiTietPhieu(maPhieu);
            dgvChiTietXem.DataSource = dt;
            if (dgvChiTietXem.Columns.Count == 0) return;
            dgvChiTietXem.Columns["maCTPhieu"].HeaderText = "Mã CT";
            dgvChiTietXem.Columns["tenMH"].HeaderText = "Tên MH";
            dgvChiTietXem.Columns["soLuong"].HeaderText = "Số lượng";
            dgvChiTietXem.Columns["donGia"].HeaderText = "Đơn giá";
            dgvChiTietXem.Columns["thanhTien"].HeaderText = "Thành tiền";
        }

        // ── Tính tổng tiền ─────────────────────────────────────────
        private void TinhTongTien()
        {
            long tong = 0;
            foreach (DataRow row in _dtChiTiet.Rows)
                tong += long.Parse(row["Thành tiền"].ToString());
            lblTongTien.Text = "Tổng tiền: " + tong.ToString("N0") + " VNĐ";
        }

        // ── ComboBox MH thay đổi → tự điền đơn giá ───────────────
        private void cmbMatHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMatHang.SelectedValue == null) return;
            DataTable dt = bll.GetDanhSachMH();
            string maMH = cmbMatHang.SelectedValue.ToString().Trim();
            foreach (DataRow row in dt.Rows)
            {
                if (row["maMH"].ToString().Trim() == maMH)
                {
                    numDonGia.Value = Convert.ToDecimal(row["donGia"]);
                    break;
                }
            }
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}