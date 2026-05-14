using cnpm_qlkho.DAO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace cnpm_qlkho.GUINhanVien
{
    public partial class frm_Xemlichsu : Form
    {
        Bitmap bmp;
        private void Pd_PrintPage(object sender,PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

           
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

           
            Font fontTieuDe = new Font("Arial", 22, FontStyle.Bold);
            Font fontHeader = new Font("Arial", 9, FontStyle.Bold);
            Font fontBody = new Font("Arial", 9, FontStyle.Regular);
            Brush brush = Brushes.Black;
            Pen pen = new Pen(Color.Black, 0.5f);

            int marginX = 20;
            int currentY = 40;
            int availableWidth = e.PageSettings.PaperSize.Width - (marginX * 2);
            int rowHeight = 30;

           
            string tieuDe = "LỊCH SỬ GIAO DỊCH";
            StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString(tieuDe, fontTieuDe, brush, new RectangleF(0, currentY, e.PageSettings.PaperSize.Width, 50), sfCenter);
            currentY += 65;

            
            float[] colPercents = { 9, 14, 18, 5, 20, 5, 13, 16 };
            string[] headers = { "Mã phiếu", "Nhân viên", "Khách hàng", "Loại", "Mặt hàng", "SL", "Đơn giá", "Ngày lập" };

            
            float currentX = marginX;
            g.FillRectangle(new SolidBrush(Color.FromArgb(235, 235, 235)), marginX, currentY, availableWidth, rowHeight);

            for (int i = 0; i < headers.Length; i++)
            {
                float colW = (availableWidth * colPercents[i]) / 100;
                g.DrawRectangle(pen, currentX, currentY, colW, rowHeight);
                StringFormat sfH = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(headers[i], fontHeader, brush, new RectangleF(currentX, currentY, colW, rowHeight), sfH);
                currentX += colW;
            }
            currentY += rowHeight;

            
            if (dtgLS.DataSource == null) return;
            DataTable dt = (DataTable)dtgLS.DataSource;

            foreach (DataRow row in dt.Rows)
            {
                currentX = marginX;
                if (currentY + rowHeight > e.PageSettings.PaperSize.Height - 60)
                {
                    e.HasMorePages = true;
                    return;
                }

                for (int i = 0; i < colPercents.Length; i++)
                {
                    float colW = (availableWidth * colPercents[i]) / 100;
                    g.DrawRectangle(pen, currentX, currentY, colW, rowHeight);

                    string value = row[i].ToString();

                   
                    if (i == 6 && decimal.TryParse(value, out decimal d)) value = d.ToString("N0");
                    if (i == 7 && DateTime.TryParse(value, out DateTime dtOut)) value = dtOut.ToString("dd/MM/yyyy");

                    StringFormat sfCell = new StringFormat
                    {
                        Alignment = StringAlignment.Near,
                        LineAlignment = StringAlignment.Center,
                        FormatFlags = StringFormatFlags.NoWrap,
                        Trimming = StringTrimming.EllipsisCharacter
                    };

                   
                    if (i == 0 || i == 3 || i == 5) sfCell.Alignment = StringAlignment.Center;

                    RectangleF rect = new RectangleF(currentX + 2, currentY, colW - 4, rowHeight);
                    g.DrawString(value, fontBody, brush, rect, sfCell);

                    currentX += colW;
                }
                currentY += rowHeight;
            }
            e.HasMorePages = false;
        }
        public frm_Xemlichsu()
        {
            InitializeComponent();
        }
        void LoadData()
        {
            try
            {
                
                string sql = @"
        SELECT 
            p.maPhieuNX AS N'Mã phiếu',
            nv.tenNV AS N'Nhân viên',
            kh.tenKH AS N'Khách hàng',
            CASE WHEN p.loaiPhieu = 1 THEN N'Nhập' ELSE N'Xuất' END AS N'Loại phiếu',
            mh.tenMH AS N'Mặt hàng',
            ct.soLuong AS N'Số lượng', 
            ct.donGia AS N'Đơn giá',
            p.ngayLap AS N'Ngày lập'
        FROM PhieuNhapXuat p
        JOIN NhanVien nv ON p.maNV = nv.maNV
        JOIN KhachHang kh ON p.maKH = kh.maKH
        JOIN ChiTietPhieuNX ct ON p.maPhieuNX = ct.maPhieuNX
        JOIN MatHang mh ON ct.maMH = mh.maMH";

                DataTable dt = KetNoi.docdulieu(sql);

                
                dtgLS.DataSource = null;
                dtgLS.Columns.Clear();
                dtgLS.AutoGenerateColumns = true;
                dtgLS.DataSource = dt;

                if (dtgLS.Columns.Count > 0)
                {
                    
                    dtgLS.AllowUserToAddRows = false;
                    dtgLS.RowHeadersVisible = false;
                    dtgLS.BackgroundColor = Color.White;
                    dtgLS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dtgLS.ReadOnly = true; 

                   

                  
                    if (dtgLS.Columns.Contains("Mặt hàng"))
                    {
                        dtgLS.Columns["Mặt hàng"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                        dtgLS.Columns["Mặt hàng"].MinimumWidth = 200;
                    }

                  
                    if (dtgLS.Columns.Contains("Đơn giá"))
                    {
                     
                        dtgLS.Columns["Đơn giá"].DefaultCellStyle.Format = "N0";
                        dtgLS.Columns["Đơn giá"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                       
                        dtgLS.Columns["Đơn giá"].Width = 100;

                    }

                   
                    if (dtgLS.Columns.Contains("Số lượng"))
                    {
                        dtgLS.Columns["Số lượng"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }

                    
                    dtgLS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

               
                    dtgLS.DefaultCellStyle.Font = new Font("Segoe UI", 9);
                    dtgLS.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    dtgLS.ColumnHeadersHeight = 30;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void frm_Xemlichsu_Load(object sender, EventArgs e)
        {
            cbbLoai.Items.Add("Tất cả");
            cbbLoai.Items.Add("Nhập");
            cbbLoai.Items.Add("Xuất");

            cbbLoai.SelectedIndex = 0;
            dtTuNgay.Value = new DateTime(2026, 1, 1);
            dtDenNgay.Value = new DateTime(2026, 12, 31);

            LoadData();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
          
                dtgLS.SuspendLayout(); 
                if (dtgLS.IsCurrentCellInEditMode) dtgLS.EndEdit();
                dtgLS.CurrentCell = null;

             
                string sql = @"
        SELECT 
            p.maPhieuNX AS N'Mã phiếu',
            nv.tenNV AS N'Nhân viên',
            kh.tenKH AS N'Khách hàng',
            CASE WHEN p.loaiPhieu = 1 THEN N'Nhập' ELSE N'Xuất' END AS N'Loại phiếu',
            mh.tenMH AS N'Mặt hàng',
            ct.soLuong AS N'Số lượng',
            ct.donGia AS N'Đơn giá',
            p.ngayLap AS N'Ngày lập'
        FROM PhieuNhapXuat p
        JOIN NhanVien nv ON p.maNV = nv.maNV
        JOIN KhachHang kh ON p.maKH = kh.maKH
        JOIN ChiTietPhieuNX ct ON p.maPhieuNX = ct.maPhieuNX
        JOIN MatHang mh ON ct.maMH = mh.maMH
        WHERE 1=1 ";

        
                if (!string.IsNullOrEmpty(txtMaPhieu.Text))
                    sql += " AND p.maPhieuNX LIKE N'%" + txtMaPhieu.Text.Trim() + "%'";

                if (cbbLoai.Text == "Nhập") sql += " AND p.loaiPhieu = 1";
                else if (cbbLoai.Text == "Xuất") sql += " AND p.loaiPhieu = 0";

                if (!string.IsNullOrEmpty(txtNhanVien.Text))
                    sql += " AND nv.tenNV LIKE N'%" + txtNhanVien.Text.Trim() + "%'";

                sql += " AND p.ngayLap BETWEEN '" + dtTuNgay.Value.ToString("yyyy-MM-dd") +
                       "' AND '" + dtDenNgay.Value.ToString("yyyy-MM-dd") + "'";

                DataTable dt = KetNoi.docdulieu(sql);
                dtgLS.DataSource = dt;

          
                if (dt != null && dt.Rows.Count >= 0)
                {
                    dtgLS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    if (dtgLS.Columns.Contains("Mặt hàng"))
                    {
                        dtgLS.Columns["Mặt hàng"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                        dtgLS.Columns["Mặt hàng"].MinimumWidth = 200;
                    }
                    if (dtgLS.Columns.Contains("Đơn giá"))
                        dtgLS.Columns["Đơn giá"].DefaultCellStyle.Format = "N0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                
                dtgLS.ResumeLayout();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaPhieu.Clear();

            txtNhanVien.Clear();

            txtMatHang.Clear();

            cbbLoai.SelectedIndex = 0;

         
            dtTuNgay.Value = new DateTime(2026, 1, 1);

            dtDenNgay.Value = new DateTime(2026, 12, 31);

            LoadData();
        }


        private void btnChiTiet_Click(object sender, EventArgs e)
        {
            if (dtgLS.CurrentRow == null) return;

            try
            {
              
                string maPhieu = dtgLS.CurrentRow.Cells[0].Value.ToString().Trim();
                string tenKH = dtgLS.CurrentRow.Cells[2].Value?.ToString() ?? "";

             
                string sql = $@"
            SELECT 
                mh.tenMH AS [Tên Mặt Hàng], 
                ct.soLuong AS [Số Lượng], 
                ct.donGia AS [Đơn Giá], 
                (ct.soLuong * ct.donGia) AS [Thành Tiền]
            FROM ChiTietPhieuNX ct
            JOIN MatHang mh ON ct.maMH = mh.maMH
            WHERE ct.maPhieuNX = '{maPhieu}'
            ORDER BY mh.tenMH ASC";

                DataTable dt = KetNoi.docdulieu(sql);

              
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy mặt hàng nào cho phiếu: " + maPhieu);
                    return;
                }

            
                Form frm = new Form();
                frm.Text = "DANH SÁCH MẶT HÀNG PHIẾU: " + maPhieu;
                frm.Width = 900;
                frm.Height = 500;
                frm.StartPosition = FormStartPosition.CenterScreen;

                DataGridView dgv = new DataGridView();
                dgv.Dock = DockStyle.Fill;
                dgv.ReadOnly = true;
                dgv.AllowUserToAddRows = false;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

              
                dgv.DataSource = dt;

            
                if (dgv.Columns.Count >= 4)
                {
                    dgv.Columns[2].DefaultCellStyle.Format = "N0";
                    dgv.Columns[3].DefaultCellStyle.Format = "N0";

                  
                    dgv.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgv.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgv.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                frm.Controls.Add(dgv);
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void btnIn_Click(object sender, EventArgs e)
        {
         
            int oldHeight = dtgLS.Height;
            int oldWidth = dtgLS.Width;

          
            int fullWidth = 0;
            foreach (DataGridViewColumn col in dtgLS.Columns)
            {
                if (col.Visible) fullWidth += col.Width;
            }
      
            fullWidth += 20;

            int fullHeight = (dtgLS.RowCount * dtgLS.RowTemplate.Height) + dtgLS.ColumnHeadersHeight + 10;

           
            dtgLS.Width = fullWidth;
            dtgLS.Height = fullHeight;

            bmp = new Bitmap(dtgLS.Width, dtgLS.Height);
            dtgLS.DrawToBitmap(bmp, new Rectangle(0, 0, dtgLS.Width, dtgLS.Height));

       
            dtgLS.Width = oldWidth;
            dtgLS.Height = oldHeight;

         
            PrintPreviewDialog pp = new PrintPreviewDialog();
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += Pd_PrintPage;
            pp.Document = pd;
            ((Form)pp).WindowState = FormWindowState.Maximized;
            pp.ShowDialog();
        }
        
        private void dtgLS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridViewRow row = dtgLS.Rows[e.RowIndex];

              
                string GetValueByHeader(string headerName)
                {
                    foreach (DataGridViewColumn col in dtgLS.Columns)
                    {
                        if (col.HeaderText == headerName)
                            return row.Cells[col.Index].Value?.ToString() ?? "";
                    }
                    return "";
                }

                txtMaPhieu.Text = GetValueByHeader("Mã phiếu");
                txtNhanVien.Text = GetValueByHeader("Nhân viên");
                cbbLoai.Text = GetValueByHeader("Loại phiếu");
                txtMatHang.Text = GetValueByHeader("Mặt hàng");

               
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex.Message);
            }
        }

        private void guna2GroupBox2_Click(object sender, EventArgs e)
        {

        }
    }
    }

    
        
    
    
    
    

