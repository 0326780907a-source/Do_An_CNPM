using cnpm_qlkho.DAO;
using System;
using System.Data;
using System.Windows.Forms; 
namespace timkiem
{
    public partial class Form1 : Form
    {
        private bool isLoaded = false;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadCacBoLoc();
            isLoaded = true;
            ThucHienTimKiem(); 
        }

        private void LoadCacBoLoc()
        {
            string sqlDM = "SELECT 'ALL' as maDM, N'-- Tất cả --' as tenDM UNION ALL SELECT maDM, tenDM FROM DanhMuc";
            cmbLocDanhMuc.DataSource = KetNoi.docdulieu(sqlDM);
            cmbLocDanhMuc.DisplayMember = "tenDM";
            cmbLocDanhMuc.ValueMember = "maDM";
            cmbLocDanhMuc.SelectedIndex = 0;

            cmbLocTonKho.Items.Clear();
            cmbLocTonKho.Items.Add("-- Tất cả --");
            cmbLocTonKho.Items.Add("Còn hàng (>0)");
            cmbLocTonKho.Items.Add("Hết hàng (=0)");
            cmbLocTonKho.Items.Add("Sắp hết (<5)");
            cmbLocTonKho.SelectedIndex = 0;

            cmbLoaiGiaoDich.Items.Clear();
            cmbLoaiGiaoDich.Items.Add("-- Không lọc GD --"); 
            cmbLoaiGiaoDich.Items.Add("Nhập kho");           
            cmbLoaiGiaoDich.Items.Add("Xuất kho");          
            cmbLoaiGiaoDich.SelectedIndex = 0;

            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dtpDenNgay.Value = DateTime.Now;

            txtTimKiem.TextChanged += BoLoc_ThayDoi;
            cmbLocDanhMuc.SelectedIndexChanged += BoLoc_ThayDoi;
            cmbLocTonKho.SelectedIndexChanged += BoLoc_ThayDoi;
            cmbLoaiGiaoDich.SelectedIndexChanged += BoLoc_ThayDoi;
            dtpTuNgay.ValueChanged += BoLoc_ThayDoi;
            dtpDenNgay.ValueChanged += BoLoc_ThayDoi;
            btnLamMoi.Click += BtnLamMoi_Click;
        }

        
        private void BoLoc_ThayDoi(object sender, EventArgs e)
        {
            if (isLoaded) 
            {
                ThucHienTimKiem();
            }
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            isLoaded = false; 
            txtTimKiem.Clear();
            cmbLocDanhMuc.SelectedIndex = 0;
            cmbLocTonKho.SelectedIndex = 0;
            cmbLoaiGiaoDich.SelectedIndex = 0;
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dtpDenNgay.Value = DateTime.Now;
            isLoaded = true;

            ThucHienTimKiem();
        }

        private void ThucHienTimKiem()
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            string danhMuc = cmbLocDanhMuc.SelectedValue?.ToString();

            if (cmbLoaiGiaoDich.SelectedIndex <= 0)
            {
                string sql = @"SELECT mh.maMH AS [Mã Hàng], mh.tenMH AS [Tên Hàng hóa], dm.tenDM AS [Danh Mục], 
                                      mh.soLuongTon AS [Tồn Kho], mh.DonViHang AS [ĐVT], mh.donGia AS [Đơn Giá]
                               FROM MatHang mh JOIN DanhMuc dm ON mh.maDM = dm.maDM WHERE 1=1 ";

                if (!string.IsNullOrEmpty(tuKhoa))
                    sql += $" AND (mh.maMH LIKE '%{tuKhoa}%' OR mh.tenMH LIKE N'%{tuKhoa}%') ";

                if (danhMuc != "ALL" && danhMuc != null)
                    sql += $" AND mh.maDM = '{danhMuc}' ";

                if (cmbLocTonKho.SelectedIndex == 1) sql += " AND mh.soLuongTon > 0 ";
                else if (cmbLocTonKho.SelectedIndex == 2) sql += " AND mh.soLuongTon = 0 ";
                else if (cmbLocTonKho.SelectedIndex == 3) sql += " AND mh.soLuongTon > 0 AND mh.soLuongTon < 5 ";

                dgvTonKho.DataSource = KetNoi.docdulieu(sql);
            }
            else
            {
                string sqlGD = @"SELECT p.maPhieuNX AS [Mã Phiếu], p.ngayLap AS [Ngày Lập], 
                                        CASE WHEN p.loaiPhieu = 1 THEN N'Nhập Kho' ELSE N'Xuất Kho' END AS [Loại],
                                        mh.tenMH AS [Mặt Hàng], ct.soLuong AS [SL Giao Dịch]
                                 FROM PhieuNhapXuat p
                                 JOIN ChiTietPhieuNX ct ON p.maPhieuNX = ct.maPhieuNX
                                 JOIN MatHang mh ON ct.maMH = mh.maMH WHERE 1=1 ";

                sqlGD += $" AND p.ngayLap >= '{dtpTuNgay.Value.ToString("yyyy-MM-dd 00:00:00")}' ";
                sqlGD += $" AND p.ngayLap <= '{dtpDenNgay.Value.ToString("yyyy-MM-dd 23:59:59")}' ";

                if (cmbLoaiGiaoDich.SelectedIndex == 1) sqlGD += " AND p.loaiPhieu = 1 ";
                if (cmbLoaiGiaoDich.SelectedIndex == 2) sqlGD += " AND p.loaiPhieu = 0 "; 

                if (!string.IsNullOrEmpty(tuKhoa))
                    sqlGD += $" AND (mh.maMH LIKE '%{tuKhoa}%' OR mh.tenMH LIKE N'%{tuKhoa}%') ";

                if (danhMuc != "ALL" && danhMuc != null)
                    sqlGD += $" AND mh.maDM = '{danhMuc}' ";

                sqlGD += " ORDER BY p.ngayLap DESC"; 

                dgvTonKho.DataSource = KetNoi.docdulieu(sqlGD);
            }
        }
    }
}