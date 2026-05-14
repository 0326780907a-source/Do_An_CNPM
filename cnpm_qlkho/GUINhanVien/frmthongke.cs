using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using cnpm_qlkho.DAO;

namespace qlkhothongke
{
    public partial class frmthongke : Form
    {
        public frmthongke()
        {
            InitializeComponent();
        }

        // ─────────────────────────────────────────────
        // ComboBox thay đổi
        // ─────────────────────────────────────────────
        private void cbThongKe_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Tồn kho
            if (cbThongKe.SelectedIndex == 0)
            {
                dtpTuNgay.Enabled = false;
            }
            else
            {
                dtpTuNgay.Enabled = true;
            }
        }

        // ─────────────────────────────────────────────
        // Load Form
        // ─────────────────────────────────────────────
        private void frmthongke_Load(object sender, EventArgs e)
        {
            cbThongKe.SelectedIndexChanged += cbThongKe_SelectedIndexChanged;

            cbThongKe.Items.Clear();

            cbThongKe.Items.Add("Tồn kho");
            cbThongKe.Items.Add("Nhập xuất");
            cbThongKe.Items.Add("Tần suất giao dịch");
            cbThongKe.Items.Add("Hàng sắp hết hạn");

            cbThongKe.SelectedIndex = 0;

            // =====================================================
            // HIỂN THỊ NGÀY VIỆT NAM
            // =====================================================
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";

            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";

            // =====================================================
            // KHÔNG CHO CHỌN NGÀY LỚN HƠN HIỆN TẠI
            // =====================================================
            dtpTuNgay.MaxDate = DateTime.Today;
            dtpDenNgay.MaxDate = DateTime.Today;

            // =====================================================
            // GÁN NGÀY MẶC ĐỊNH
            // =====================================================
            dtpTuNgay.Value =
                new DateTime(
                    DateTime.Now.Year,
                    DateTime.Now.Month,
                    1);

            dtpDenNgay.Value = DateTime.Today;

            btnThongKe.PerformClick();
        }

        // ─────────────────────────────────────────────
        // Thống kê
        // ─────────────────────────────────────────────
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            string sql = "";

            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            switch (cbThongKe.SelectedIndex)
            {
                // =====================================================
                // TỒN KHO
                // =====================================================
                // =====================================================
                // TỒN KHO (LẤY TRỰC TIẾP TỪ CỘT soLuongTon)
                // =====================================================
                case 0:

                    sql = @"
                    SELECT 
                        mh.maMH AS N'Mã hàng',
                        mh.tenMH AS N'Tên hàng',
                        dm.tenDM AS N'Danh mục',
                        mh.DonViHang AS N'ĐVT',
                        CAST(mh.soLuongTon AS BIGINT) AS N'Số lượng'
                    FROM MatHang mh
                    LEFT JOIN DanhMuc dm ON mh.maDM = dm.maDM
                    WHERE mh.soLuongTon > 0";

                    break;

                // =====================================================
                // NHẬP XUẤT
                // =====================================================
                case 1:

                    sql = $@"
                    SELECT

                        mh.maMH AS N'Mã hàng',

                        mh.tenMH AS N'Tên hàng',

                        CAST
                        (
                            ISNULL
                            (
                                SUM
                                (
                                    CASE
                                        WHEN p.loaiPhieu = 1
                                        THEN ct.soLuong
                                        ELSE 0
                                    END
                                ),0
                            )
                        AS BIGINT) AS N'Nhập',

                        CAST
                        (
                            ISNULL
                            (
                                SUM
                                (
                                    CASE
                                        WHEN p.loaiPhieu = 0
                                        THEN ct.soLuong
                                        ELSE 0
                                    END
                                ),0
                            )
                        AS BIGINT) AS N'Xuất'

                    FROM MatHang mh

                    LEFT JOIN ChiTietPhieuNX ct
                        ON mh.maMH = ct.maMH

                    LEFT JOIN PhieuNhapXuat p
                        ON ct.maPhieuNX = p.maPhieuNX

                    WHERE CONVERT(date, p.ngayLap)
                    BETWEEN '{tuNgay:yyyy-MM-dd}'
                    AND '{denNgay:yyyy-MM-dd}'

                    GROUP BY
                        mh.maMH,
                        mh.tenMH";

                    break;

                // =====================================================
                // TẦN SUẤT GIAO DỊCH
                // =====================================================
                case 2:

                    sql = $@"
                    SELECT

                        mh.maMH AS N'Mã hàng',

                        mh.tenMH AS N'Tên hàng',

                        COUNT(ct.maCTPhieu)
                            AS N'Số lần giao dịch'

                    FROM MatHang mh

                    LEFT JOIN ChiTietPhieuNX ct
                        ON mh.maMH = ct.maMH

                    LEFT JOIN PhieuNhapXuat p
                        ON ct.maPhieuNX = p.maPhieuNX

                    WHERE CONVERT(date, p.ngayLap)
                    BETWEEN '{tuNgay:yyyy-MM-dd}'
                    AND '{denNgay:yyyy-MM-dd}'

                    GROUP BY
                        mh.maMH,
                        mh.tenMH

                    ORDER BY COUNT(ct.maCTPhieu) DESC";

                    break;

                // =====================================================
                // HÀNG SẮP HẾT HẠN
                // =====================================================
                case 3:

                    string sTu =
                        dtpTuNgay.Value.ToString("yyyy-MM-dd");

                    string sDen =
                        dtpDenNgay.Value.ToString("yyyy-MM-dd");

                    sql = $@"
                    SELECT

                        maMH AS N'Mã hàng',

                        tenMH AS N'Tên hàng',

                        CAST(soLuongTon AS BIGINT)
                            AS N'Số lượng',

                        CONVERT(VARCHAR,
                                ngayHetHan,
                                103)
                            AS N'Ngày hết hạn'

                    FROM MatHang

                    WHERE CONVERT(date, ngayHetHan)
                    BETWEEN '{sTu}'
                    AND '{sDen}'";

                    break;

                default:

                    MessageBox.Show(
                        "Vui lòng chọn loại thống kê!");

                    return;
            }

            // =====================================================
            // LOAD DỮ LIỆU
            // =====================================================
            DataTable dt = KetNoi.docdulieu(sql);

            dgvThongKe.DataSource = dt;

            dgvThongKe.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // =====================================================
            // RESET LABEL
            // =====================================================
            lblTongNhap.Text = "0";
            lblTongXuat.Text = "0";
            lblTonKho.Text = "0";

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Không có dữ liệu thống kê!");

                return;
            }

            // =====================================================
            // TỒN KHO + HẾT HẠN
            // =====================================================
            if (cbThongKe.SelectedIndex == 0 ||
                cbThongKe.SelectedIndex == 3)
            {
                long tongTon = dt.AsEnumerable()
                    .Sum(r => r.Field<long?>("Số lượng") ?? 0);

                lblTonKho.Text =
                    tongTon.ToString("N0");
            }

            // =====================================================
            // NHẬP XUẤT
            // =====================================================
            else if (cbThongKe.SelectedIndex == 1)
            {
                long tongNhap = dt.AsEnumerable()
                    .Sum(r => r.Field<long?>("Nhập") ?? 0);

                long tongXuat = dt.AsEnumerable()
                    .Sum(r => r.Field<long?>("Xuất") ?? 0);

                lblTongNhap.Text =
                    tongNhap.ToString("N0");

                lblTongXuat.Text =
                    tongXuat.ToString("N0");

                lblTonKho.Text =
                    (tongNhap - tongXuat)
                    .ToString("N0");
            }

            // =====================================================
            // TẦN SUẤT GIAO DỊCH
            // =====================================================
            else if (cbThongKe.SelectedIndex == 2)
            {
                int tongLan = dt.AsEnumerable()
                    .Sum(r =>
                        r.Field<int?>("Số lần giao dịch") ?? 0);

                lblTongNhap.Text =
                    tongLan.ToString();
            }
        }
    }
}