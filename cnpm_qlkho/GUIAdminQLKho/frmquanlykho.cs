using ClosedXML.Excel;
using cnpm_qlkho.BLL;
using cnpm_qlkho.GUI;
using System;
using System.Data;
using System.Windows.Forms;

namespace cnpm_qlkho.GUIAdminQLKho
{
    public partial class frmquanlykho : Form
    {
        public frmquanlykho()
        {
            InitializeComponent();
        }

        private void frmquanlykho_Load(object sender, EventArgs e)
        {
            for (int i = 2020; i <= 2030; i++) cb_Nam.Items.Add(i.ToString());
            for (int i = 1; i <= 12; i++) cb_Thang.Items.Add(i.ToString());

            cb_Nam.SelectedItem = "2026";
            cb_Thang.SelectedItem = "5";

            ConfigureDataGridViews();
            LoadData();
        }

        private void ConfigureDataGridViews()
        {
            dgvTonKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhapKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvXuatKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKiemKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Cài đặt Font Header cho đẹp
            dgvTonKho.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold);
            dgvNhapKho.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold);
            dgvXuatKho.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold);
        }

        private void btnloc_Click(object sender, EventArgs e) => LoadData();

        void LoadData()
        {
            try
            {
                if (cb_Nam.SelectedItem == null || cb_Thang.SelectedItem == null)
                    return;

                int nam = int.Parse(cb_Nam.SelectedItem.ToString());
                int thang = int.Parse(cb_Thang.SelectedItem.ToString());

                DataTable dtTon = BLL_BaoCao.LayTonKho(thang, nam);
                DataTable dtNhap = BLL_BaoCao.LayNhapKho(thang, nam);
                DataTable dtXuat = BLL_BaoCao.LayXuatKho(thang, nam);

                dgvTonKho.DataSource = dtTon;
                dgvNhapKho.DataSource = dtNhap;
                dgvXuatKho.DataSource = dtXuat;

                DinhDangTieuDe();

                // KIỂM TRA KHÔNG CÓ DỮ LIỆU
                if (dtNhap.Rows.Count == 0 && dtXuat.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Không có dữ liệu trong tháng " + thang + "/" + nam,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải dữ liệu: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void DinhDangTieuDe()
        {
            // Bảng Tồn Kho
            if (dgvTonKho.Columns.Count > 0)
            {
                if (dgvTonKho.Columns.Contains("maMH")) dgvTonKho.Columns["maMH"].HeaderText = "Mã Mặt Hàng";
                if (dgvTonKho.Columns.Contains("tenMH")) dgvTonKho.Columns["tenMH"].HeaderText = "Tên Mặt Hàng";
                if (dgvTonKho.Columns.Contains("DonViHang")) dgvTonKho.Columns["DonViHang"].HeaderText = "Đơn Vị Tính";
                if (dgvTonKho.Columns.Contains("soLuongTon")) dgvTonKho.Columns["soLuongTon"].HeaderText = "Số Lượng Tồn";
            }

            // Bảng Nhập Kho
            if (dgvNhapKho.Columns.Count > 0)
            {
                if (dgvNhapKho.Columns.Contains("maPhieuNX")) dgvNhapKho.Columns["maPhieuNX"].HeaderText = "Mã Phiếu";
                if (dgvNhapKho.Columns.Contains("tenMH")) dgvNhapKho.Columns["tenMH"].HeaderText = "Tên Mặt Hàng";
                if (dgvNhapKho.Columns.Contains("soLuong")) dgvNhapKho.Columns["soLuong"].HeaderText = "Số Lượng";
                if (dgvNhapKho.Columns.Contains("donGia")) dgvNhapKho.Columns["donGia"].HeaderText = "Đơn Giá";
                if (dgvNhapKho.Columns.Contains("ngayLap")) dgvNhapKho.Columns["ngayLap"].HeaderText = "Ngày Lập";
                if (dgvNhapKho.Columns.Contains("tenNV")) dgvNhapKho.Columns["tenNV"].HeaderText = "Nhân Viên";
            }

            // Bảng Xuất Kho
            if (dgvXuatKho.Columns.Count > 0)
            {
                if (dgvXuatKho.Columns.Contains("maPhieuNX")) dgvXuatKho.Columns["maPhieuNX"].HeaderText = "Mã Phiếu";
                if (dgvXuatKho.Columns.Contains("tenMH")) dgvXuatKho.Columns["tenMH"].HeaderText = "Tên Mặt Hàng";
                if (dgvXuatKho.Columns.Contains("soLuong")) dgvXuatKho.Columns["soLuong"].HeaderText = "Số Lượng";
                if (dgvXuatKho.Columns.Contains("donGia")) dgvXuatKho.Columns["donGia"].HeaderText = "Đơn Giá";
                if (dgvXuatKho.Columns.Contains("ngayLap")) dgvXuatKho.Columns["ngayLap"].HeaderText = "Ngày Lập";
                if (dgvXuatKho.Columns.Contains("tenNV")) dgvXuatKho.Columns["tenNV"].HeaderText = "Nhân Viên";
                if (dgvXuatKho.Columns.Contains("tenKH")) dgvXuatKho.Columns["tenKH"].HeaderText = "Khách Hàng";
            }
            if (dgvKiemKe.Columns.Count > 0)
            {
                if (dgvKiemKe.Columns.Contains("maMH")) dgvKiemKe.Columns["maMH"].HeaderText = "Mã Hàng";
                if (dgvKiemKe.Columns.Contains("tenMH")) dgvKiemKe.Columns["tenMH"].HeaderText = "Tên Hàng";
                if (dgvKiemKe.Columns.Contains("DonViHang")) dgvKiemKe.Columns["DonViHang"].HeaderText = "Đơn Vị";
                if (dgvKiemKe.Columns.Contains("soLuongTon")) dgvKiemKe.Columns["soLuongTon"].HeaderText = "Tồn Hệ Thống";
                if (dgvKiemKe.Columns.Contains("soLuongThucTe")) dgvKiemKe.Columns["soLuongThucTe"].HeaderText = "Tồn Thực Tế";
                if (dgvKiemKe.Columns.Contains("chenhLech")) dgvKiemKe.Columns["chenhLech"].HeaderText = "Chênh Lệch";
            }
        }

        private void bntthongke_Click(object sender, EventArgs e)
        {
            DataGridView dgvHienTai = null;
            string tieuDeBaoCao = "";
            string tenFileMacDinh = "";

            if (tabControl1.SelectedTab == tabTonKho) { dgvHienTai = dgvTonKho; tieuDeBaoCao = "BÁO CÁO TỒN KHO"; tenFileMacDinh = "BaoCaoTonKho"; }
            else if (tabControl1.SelectedTab == tabNhapKho) { dgvHienTai = dgvNhapKho; tieuDeBaoCao = "BÁO CÁO NHẬP KHO"; tenFileMacDinh = "BaoCaoNhapKho"; }
            else if (tabControl1.SelectedTab == tabXuatKho) { dgvHienTai = dgvXuatKho; tieuDeBaoCao = "BÁO CÁO XUẤT KHO"; tenFileMacDinh = "BaoCaoXuatKho"; }

            if (dgvHienTai != null && dgvHienTai.Rows.Count > 0)
                ExportToExcelCustom(dgvHienTai, tenFileMacDinh, tieuDeBaoCao);
            else
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ExportToExcelCustom(DataGridView dgv, string fileName, string titleName)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx" })
            {
                sfd.FileName = $"{fileName}_{cb_Thang.SelectedItem}_{cb_Nam.SelectedItem}.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var ws = workbook.Worksheets.Add("BaoCao");
                            int colCount = dgv.Columns.Count + 1;
                            int startRow = 6;

                            ws.Style.Font.FontName = "Times New Roman";
                            ws.Style.Font.FontSize = 12;

                            // Tiêu đề báo cáo
                            var titleRange = ws.Range(1, 1, 1, colCount);
                            titleRange.Merge().Value = $"{titleName} - THÁNG {cb_Thang.SelectedItem}/{cb_Nam.SelectedItem}";
                            titleRange.Style.Font.FontSize = 16;
                            titleRange.Style.Font.Bold = true;
                            titleRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                            // Header bảng Excel
                            ws.Cell(startRow, 1).Value = "STT";
                            for (int i = 0; i < dgv.Columns.Count; i++)
                                ws.Cell(startRow, i + 2).Value = dgv.Columns[i].HeaderText;

                            var headerRange = ws.Range(startRow, 1, startRow, colCount);
                            headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#BDD7EE");
                            headerRange.Style.Font.Bold = true;
                            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                            // Data rows
                            for (int r = 0; r < dgv.Rows.Count; r++)
                            {
                                int currentRow = startRow + r + 1;
                                ws.Cell(currentRow, 1).Value = r + 1;

                                for (int c = 0; c < dgv.Columns.Count; c++)
                                {
                                    var cell = ws.Cell(currentRow, c + 2);
                                    var val = dgv.Rows[r].Cells[c].Value;
                                    if (val != null)
                                    {
                                        string colHeader = dgv.Columns[c].HeaderText.ToLower();
                                        if (colHeader.Contains("giá") || colHeader.Contains("tiền"))
                                        {
                                            cell.Value = Convert.ToDouble(val);
                                            cell.Style.NumberFormat.Format = "#,##0\" đ\"";
                                        }
                                        else cell.Value = val.ToString();
                                    }
                                }
                                var rowRange = ws.Range(currentRow, 1, currentRow, colCount);
                                rowRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                                rowRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                                if (currentRow % 2 == 0) rowRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#F2F2F2");
                            }

                            ws.Columns().AdjustToContents();
                            workbook.SaveAs(sfd.FileName);
                        }
                        MessageBox.Show("Xuất file Excel thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi ghi file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnXacNhanKiemKe_Click(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)dgvKiemKe.DataSource;

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu kiểm kê!");
                return;
            }

            DialogResult rs = MessageBox.Show(
                "Xác nhận cập nhật tồn kho theo kiểm kê?",
                "Xác nhận",
                MessageBoxButtons.YesNo
            );

            if (rs == DialogResult.Yes)
            {
                if (BLL_BaoCao.ThucHienKiemKe("NV001", "Kiểm kê định kỳ", dt))
                {
                    MessageBox.Show("Cập nhật kho thành công!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Lỗi kiểm kê!");
                }
            }
        }

        private void dgvKiemKe_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvKiemKe.Columns[e.ColumnIndex].Name == "soLuongThucTe")
            {
                DataGridViewRow row = dgvKiemKe.Rows[e.RowIndex];

                if (row.Cells["soLuongTon"].Value != null && row.Cells["soLuongThucTe"].Value != null)
                {
                    double ton = Convert.ToDouble(row.Cells["soLuongTon"].Value);
                    double thucTe = Convert.ToDouble(row.Cells["soLuongThucTe"].Value);

                    row.Cells["chenhLech"].Value = thucTe - ton;
                }
            }
        }

        private void btnTaiKiemKe_Click(object sender, EventArgs e)
        {
            DataTable dt = BLL_BaoCao.LayDSHangHoaKiemKe();

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!");
                return;
            }
            if (!dt.Columns.Contains("soLuongThucTe"))
                dt.Columns.Add("soLuongThucTe", typeof(double));

            if (!dt.Columns.Contains("chenhLech"))
                dt.Columns.Add("chenhLech", typeof(double));

            dgvKiemKe.DataSource = dt;

            DinhDangTieuDe();
        }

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
    }
}