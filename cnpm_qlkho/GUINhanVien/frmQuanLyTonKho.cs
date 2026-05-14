using cnpm_qlkho.DAO;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;


namespace cnpm_qlkho.GUINhanVien
{
    public partial class frmQuanLyTonKho : Form
    {
        DataTable dtDanhSachTest = new DataTable();

        public frmQuanLyTonKho()
        {
            InitializeComponent();
            SetupInterface();
        }

        private void SetupInterface()
        {
            this.DoubleBuffered = true;
            Button[] buttons = { btnCapNhatTon, btnKiemTraXuat, btnKiemKe, btnLichSu };

            foreach (Button btn in buttons)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.BackColor = Color.Transparent;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, Color.White);
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, Color.White);
            }

            pnlSidebar.BackColor = Color.Transparent;
            lblThongBao.FlatStyle = FlatStyle.Flat;
        }

        private void LoadData()
        {
            try
            {
                string sql = @"SELECT mh.maMH as [Mã Hàng], 
                                     mh.tenMH as [Tên Hàng], 
                                     dm.tenDM as [Danh Mục], 
                                     mh.DonViHang as [ĐVT], 
                                     mh.soLuongTon as [Số Lượng] 
                               FROM MatHang mh 
                               INNER JOIN DanhMuc dm ON mh.maDM = dm.maDM";

                DataTable dt = KetNoi.docdulieu(sql);
                dgvTonKho.DataSource = dt;
                dgvTonKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                ToMauDongCanhBao();
                KiemTraCanhBao(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị: " + ex.Message);
            }
        }

        private void ToMauDongCanhBao()
        {
            foreach (DataGridViewRow row in dgvTonKho.Rows)
            {
                if (row.Cells["Số Lượng"].Value != null)
                {
                    int sl = Convert.ToInt32(row.Cells["Số Lượng"].Value);
                    if (sl < 5)
                    {
                        row.DefaultCellStyle.BackColor = Color.Yellow;
                        row.DefaultCellStyle.ForeColor = Color.Red;
                    }
                }
            }
        }

        private void frmQuanLyTonKho_Load(object sender, EventArgs e)
        {
            LoadData();

            dtDanhSachTest.Columns.Add("Tên Hàng");
            dtDanhSachTest.Columns.Add("Cần Xuất");
            dtDanhSachTest.Columns.Add("Tồn Kho");
            dtDanhSachTest.Columns.Add("Đánh Giá");

            dgvDanhSachTest.DataSource = dtDanhSachTest;
            dgvDanhSachTest.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void KiemTraCanhBao(DataTable dt)
        {
            int count = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToInt32(row["Số Lượng"]) < 5) count++;
            }

            if (count > 0)
            {
                lblThongBao.Text = "$⚠️ CẢNH BÁO: Có { count}mặt hàng sắp hết hàng!";
                lblThongBao.ForeColor = Color.Red;
                lblThongBao.BackColor = Color.FromArgb(200, Color.Transparent);
            }
            else
            {
                lblThongBao.Text = "✅ Thông báo: Hệ thống ổn định";
                lblThongBao.ForeColor = Color.Green;
                lblThongBao.BackColor = Color.FromArgb(200, Color.Transparent);
            }
        }


        // =========================================================================

        private void btnKiemTraXuat_Click(object sender, EventArgs e)
        {
            pnlCapNhatTon.Visible = false;
            pnlLichSu.Visible = false;
            pnlKiemKe.Visible = false;
            this.Controls.Add(pnlKiemTra);

            string sql = "SELECT maMH, tenMH + N' (Tồn: ' + CAST(soLuongTon as varchar) + N')' as HienThi, soLuongTon FROM MatHang";
            cmbChonHang.DataSource = KetNoi.docdulieu(sql);
            cmbChonHang.DisplayMember = "HienThi";
            cmbChonHang.ValueMember = "maMH";

            pnlKiemTra.Visible = true;
            pnlKiemTra.BringToFront();
        }

        private void btnThemTest_Click(object sender, EventArgs e)
        {
            if (cmbChonHang.SelectedValue == null) return;
            string maHang = cmbChonHang.SelectedValue.ToString();
            string tenHang = cmbChonHang.Text.Split('(')[0].Trim();

            if (!int.TryParse(txtSoLuongXuat.Text, out int slXuat) || slXuat <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ (>0)!", "Lỗi nhập");
                return;
            }

            string sqlCheck = $"SELECT soLuongTon, DonViHang FROM MatHang WHERE maMH = '{maHang}'";
            DataTable dtCheck = KetNoi.docdulieu(sqlCheck);

            if (dtCheck.Rows.Count > 0)
            {
                int tonKho = Convert.ToInt32(dtCheck.Rows[0]["soLuongTon"]);
                string dvt = dtCheck.Rows[0]["DonViHang"].ToString();
                string danhGia = (slXuat > tonKho) ? "❌ THIẾU HÀNG" : "✅ ĐỦ XUẤT";
                dtDanhSachTest.Rows.Add(tenHang, slXuat + " " + dvt, tonKho + " " + dvt, danhGia);
                ToMauLuoiTest();
                txtSoLuongXuat.Clear();
                txtSoLuongXuat.Focus();
            }
        }

        private void ToMauLuoiTest()
        {
            foreach (DataGridViewRow row in dgvDanhSachTest.Rows)
            {
                if (row.Cells["Đánh Giá"].Value != null)
                {
                    string danhGia = row.Cells["Đánh Giá"].Value.ToString();
                    if (danhGia.Contains("THIẾU"))
                    {
                        row.DefaultCellStyle.BackColor = Color.Transparent;
                        row.DefaultCellStyle.ForeColor = Color.Red;
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.Transparent;
                        row.DefaultCellStyle.ForeColor = Color.Green;
                    }
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) { dtDanhSachTest.Rows.Clear(); }
        private void btnDongPanel_Click(object sender, EventArgs e) { pnlKiemTra.Visible = false; }


        // =========================================================================

        private void btnCapNhatTon_Click(object sender, EventArgs e)
        {
            pnlKiemTra.Visible = false;
            pnlLichSu.Visible = false;
            pnlKiemKe.Visible = false;
            this.Controls.Add(pnlCapNhatTon);

            string sql = "SELECT maMH, tenMH + N' (Tồn: ' + CAST(soLuongTon as varchar) + N')' as HienThi FROM MatHang";
            cmbHangCapNhat.DataSource = KetNoi.docdulieu(sql);
            cmbHangCapNhat.DisplayMember = "HienThi";
            cmbHangCapNhat.ValueMember = "maMH";

            pnlCapNhatTon.Visible = true;
            pnlCapNhatTon.BringToFront();
        }

        private void btnDongCapNhat_Click(object sender, EventArgs e)
        {
            pnlCapNhatTon.Visible = false;
            txtSoLuongCapNhat.Clear();
        }

        private void btnLuuCapNhat_Click(object sender, EventArgs e)
        {
            if (cmbHangCapNhat.SelectedValue == null) return;
            string maHang = cmbHangCapNhat.SelectedValue.ToString();
            string tenHang = cmbHangCapNhat.Text.Split('(')[0].Trim();

            if (!int.TryParse(txtSoLuongCapNhat.Text, out int slDieuChinh) || slDieuChinh <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ (>0)!", "Lỗi");
                return;
            }

            try
            {
                string sqlCheck = $"SELECT soLuongTon FROM MatHang WHERE maMH = '{maHang}'";
                DataTable dt = KetNoi.docdulieu(sqlCheck);
                int tonHienTai = Convert.ToInt32(dt.Rows[0][0]);

                string sqlUpdateStock = "";
                string loaiBienDong = "";
                int soLuongThayDoi = slDieuChinh;

                if (rdoNhapKho.Checked)
                {
                    sqlUpdateStock = $"UPDATE MatHang SET soLuongTon = soLuongTon + {slDieuChinh} WHERE maMH = '{maHang}'";
                    loaiBienDong = "Nhập điều chỉnh";
                }
                else
                {
                    if (slDieuChinh > tonHienTai)
                    {
                        MessageBox.Show("Số lượng xuất điều chỉnh vượt quá tồn kho!", "Lỗi");
                        return;
                    }
                    sqlUpdateStock = $"UPDATE MatHang SET soLuongTon = soLuongTon - {slDieuChinh} WHERE maMH = '{maHang}'";
                    loaiBienDong = "Xuất điều chỉnh";
                    soLuongThayDoi = -slDieuChinh;
                }

                KetNoi.ThucThiTruyVan(sqlUpdateStock);
                string ngayHT = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string sqlHistory = $@"INSERT INTO LichSuTonKho (maMH, ngayThayDoi, soLuong, loai) 
                               VALUES ('{maHang}', '{ngayHT}', {soLuongThayDoi}, N'{loaiBienDong}')";

                KetNoi.ThucThiTruyVan(sqlHistory);
                MessageBox.Show($"Đã {loaiBienDong} thành công sản phẩm {tenHang}!", "Thông báo");

                LoadData();
                pnlCapNhatTon.Visible = false;
                txtSoLuongCapNhat.Clear();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi hệ thống: " + ex.Message); }
        }


        // =========================================================================

        private void btnLichSu_Click(object sender, EventArgs e)
        {
            pnlKiemTra.Visible = false;
            pnlCapNhatTon.Visible = false;
            pnlKiemKe.Visible = false;
            this.Controls.Add(pnlLichSu);

            string sqlLichSu = @"
                SELECT 
                    ls.id as [Mã Phiếu],
                    mh.tenMH as [Tên Hàng Hóa],
                    FORMAT(ls.ngayThayDoi, 'dd/MM/yyyy HH:mm') as [Thời Gian],
                    ls.soLuong as [Biến Động],
                    ls.loai as [Loại Giao Dịch]
                FROM LichSuTonKho ls
                INNER JOIN MatHang mh ON ls.maMH = mh.maMH
                ORDER BY ls.ngayThayDoi DESC";

            try
            {
                DataTable dtLichSu = KetNoi.docdulieu(sqlLichSu);
                dgvLichSu.DataSource = dtLichSu;
                dgvLichSu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                foreach (DataGridViewRow row in dgvLichSu.Rows)
                {
                    if (row.Cells["Biến Động"].Value != null)
                    {
                        int sl = Convert.ToInt32(row.Cells["Biến Động"].Value);
                        if (sl > 0) row.DefaultCellStyle.ForeColor = Color.Green;
                        if (sl < 0) row.DefaultCellStyle.ForeColor = Color.Red;
                    }
                }
                pnlLichSu.Visible = true;
                pnlLichSu.BringToFront();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi lấy dữ liệu lịch sử: " + ex.Message); }
        }

        private void btnDongLichSu_Click(object sender, EventArgs e) { pnlLichSu.Visible = false; }


        // =========================================================================

        private void btnKiemKe_Click(object sender, EventArgs e)
        {
            pnlKiemTra.Visible = false;
            pnlCapNhatTon.Visible = false;
            pnlLichSu.Visible = false;
            this.Controls.Add(pnlKiemKe);

            string sql = "SELECT maMH as [Mã Hàng], tenMH as [Tên Hàng], soLuongTon as [Tồn Hệ Thống] FROM MatHang";
                DataTable dtKiemKe = KetNoi.docdulieu(sql);

            if (!dtKiemKe.Columns.Contains("Tồn Thực Tế"))
            {
                dtKiemKe.Columns.Add("Tồn Thực Tế", typeof(int));
            }

            dgvKiemKe.DataSource = dtKiemKe;
            dgvKiemKe.Columns["Mã Hàng"].ReadOnly = true;
            dgvKiemKe.Columns["Tên Hàng"].ReadOnly = true;
            dgvKiemKe.Columns["Tồn Hệ Thống"].ReadOnly = true;
            dgvKiemKe.Columns["Tồn Thực Tế"].DefaultCellStyle.BackColor = Color.LightYellow;

            pnlKiemKe.Visible = true;
            pnlKiemKe.BringToFront();
        }

        private void btnDongKiemKe_Click(object sender, EventArgs e) { pnlKiemKe.Visible = false; }

        private void btnLuuKiemKe_Click(object sender, EventArgs e)
        {
            try
            {
                string maPhieu = "PK" + DateTime.Now.ToString("ddHHmmss");
                KetNoi.ThucThiTruyVan($"INSERT INTO PhieuKiemKe (maPhieuKiem) VALUES ('{maPhieu}')");

                int soMatHangBiLech = 0;
                int count = 0;

                foreach (DataGridViewRow row in dgvKiemKe.Rows)
                {
                    if (row.Cells["Tồn Thực Tế"].Value != DBNull.Value && row.Cells["Tồn Thực Tế"].Value != null)
                    {
                        string maMH = row.Cells["Mã Hàng"].Value.ToString();
                        int tonHeThong = Convert.ToInt32(row.Cells["Tồn Hệ Thống"].Value);
                        int tonThucTe = Convert.ToInt32(row.Cells["Tồn Thực Tế"].Value);

                        if (tonHeThong != tonThucTe)
                        {
                            int chenhLech = tonThucTe - tonHeThong;

                            KetNoi.ThucThiTruyVan($@"
INSERT INTO ChiTietKiemKe
(maPhieuKiem, maMH, sLHeThong, sLThucTe)
VALUES
('{maPhieu}', '{maMH}', {tonHeThong}, {tonThucTe})");
                            KetNoi.ThucThiTruyVan($"UPDATE MatHang SET soLuongTon = {tonThucTe} WHERE maMH = '{maMH}'");

                            string ngayHT = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            string loai = chenhLech > 0 ? "Kiểm kê (Dư)" : "Kiểm kê (Hao hụt)";
                            KetNoi.ThucThiTruyVan($"INSERT INTO LichSuTonKho (maMH, ngayThayDoi, soLuong, loai) VALUES ('{maMH}', '{ngayHT}', {chenhLech}, N'{loai}')");

                            soMatHangBiLech++;
                            count++;
                        }
                    }
                }
                MessageBox.Show($"Đã cập nhật {soMatHangBiLech} mặt hàng bị chênh lệch!", "Thành công");
                LoadData();
                pnlKiemKe.Visible = false;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void pnlKiemTra_Paint(object sender, PaintEventArgs e) { }

        private void dgvTonKho_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblThongBao_Click(object sender, EventArgs e)
        {

        }
    }
}