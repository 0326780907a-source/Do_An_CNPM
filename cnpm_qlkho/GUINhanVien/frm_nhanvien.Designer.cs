using System.Windows.Forms;

namespace cnpm_qlkho.GUINhanVien
{
    partial class frm_nhanvien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_nhanvien));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlSidebar = new Guna.UI2.WinForms.Guna2Panel();
            this.btntimkiem = new Guna.UI2.WinForms.Guna2Button();
            this.btnthongke = new Guna.UI2.WinForms.Guna2Button();
            this.btnDangXuat = new Guna.UI2.WinForms.Guna2Button();
            this.btnLichSu = new Guna.UI2.WinForms.Guna2Button();
            this.btnKho = new Guna.UI2.WinForms.Guna2Button();
            this.btnTonKho = new Guna.UI2.WinForms.Guna2Button();
            this.btnDanhMuc = new Guna.UI2.WinForms.Guna2Button();
            this.btnMatHang = new Guna.UI2.WinForms.Guna2Button();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlKhoCon = new Guna.UI2.WinForms.Guna2Panel();
            this.btnNhapHang = new Guna.UI2.WinForms.Guna2Button();
            this.btnXuatHang = new Guna.UI2.WinForms.Guna2Button();
            this.pnlContent = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvData = new Guna.UI2.WinForms.Guna2DataGridView();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.pnlSidebar.SuspendLayout();
            this.pnlKhoCon.SuspendLayout();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.Transparent;
            this.pnlSidebar.BorderRadius = 20;
            this.pnlSidebar.Controls.Add(this.btntimkiem);
            this.pnlSidebar.Controls.Add(this.btnthongke);
            this.pnlSidebar.Controls.Add(this.btnDangXuat);
            this.pnlSidebar.Controls.Add(this.btnLichSu);
            this.pnlSidebar.Controls.Add(this.btnKho);
            this.pnlSidebar.Controls.Add(this.btnTonKho);
            this.pnlSidebar.Controls.Add(this.btnDanhMuc);
            this.pnlSidebar.Controls.Add(this.btnMatHang);
            this.pnlSidebar.Controls.Add(this.lblLogo);
            this.pnlSidebar.Controls.Add(this.pnlKhoCon);
            this.pnlSidebar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.pnlSidebar.Location = new System.Drawing.Point(12, 15);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(262, 851);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btntimkiem
            // 
            this.btntimkiem.Animated = true;
            this.btntimkiem.BorderRadius = 12;
            this.btntimkiem.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btntimkiem.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btntimkiem.FillColor = System.Drawing.Color.Orange;
            this.btntimkiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btntimkiem.ForeColor = System.Drawing.Color.Black;
            this.btntimkiem.Image = ((System.Drawing.Image)(resources.GetObject("btntimkiem.Image")));
            this.btntimkiem.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btntimkiem.ImageSize = new System.Drawing.Size(45, 40);
            this.btntimkiem.Location = new System.Drawing.Point(20, 447);
            this.btntimkiem.Name = "btntimkiem";
            this.btntimkiem.Size = new System.Drawing.Size(210, 50);
            this.btntimkiem.TabIndex = 9;
            this.btntimkiem.Text = "Tìm kiếm";
            this.btntimkiem.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btntimkiem.TextOffset = new System.Drawing.Point(15, 0);
            this.btntimkiem.Click += new System.EventHandler(this.btntimkiem_Click);
            // 
            // btnthongke
            // 
            this.btnthongke.Animated = true;
            this.btnthongke.BorderRadius = 12;
            this.btnthongke.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnthongke.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnthongke.FillColor = System.Drawing.Color.Orange;
            this.btnthongke.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnthongke.ForeColor = System.Drawing.Color.Black;
            this.btnthongke.Image = ((System.Drawing.Image)(resources.GetObject("btnthongke.Image")));
            this.btnthongke.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnthongke.ImageSize = new System.Drawing.Size(45, 40);
            this.btnthongke.Location = new System.Drawing.Point(20, 380);
            this.btnthongke.Name = "btnthongke";
            this.btnthongke.Size = new System.Drawing.Size(210, 50);
            this.btnthongke.TabIndex = 8;
            this.btnthongke.Text = "Thống Kê";
            this.btnthongke.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnthongke.TextOffset = new System.Drawing.Point(15, 0);
            this.btnthongke.Click += new System.EventHandler(this.btnthongke_Click);
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDangXuat.BorderColor = System.Drawing.Color.Transparent;
            this.btnDangXuat.BorderRadius = 12;
            this.btnDangXuat.FillColor = System.Drawing.Color.Red;
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDangXuat.ForeColor = System.Drawing.Color.White;
            this.btnDangXuat.Image = ((System.Drawing.Image)(resources.GetObject("btnDangXuat.Image")));
            this.btnDangXuat.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnDangXuat.ImageSize = new System.Drawing.Size(40, 35);
            this.btnDangXuat.Location = new System.Drawing.Point(30, 782);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(210, 45);
            this.btnDangXuat.TabIndex = 6;
            this.btnDangXuat.Text = "Đăng Xuất";
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnLichSu
            // 
            this.btnLichSu.Animated = true;
            this.btnLichSu.BorderRadius = 12;
            this.btnLichSu.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnLichSu.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnLichSu.FillColor = System.Drawing.Color.Orange;
            this.btnLichSu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLichSu.ForeColor = System.Drawing.Color.Black;
            this.btnLichSu.Image = ((System.Drawing.Image)(resources.GetObject("btnLichSu.Image")));
            this.btnLichSu.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnLichSu.ImageSize = new System.Drawing.Size(45, 40);
            this.btnLichSu.Location = new System.Drawing.Point(20, 315);
            this.btnLichSu.Name = "btnLichSu";
            this.btnLichSu.Size = new System.Drawing.Size(210, 50);
            this.btnLichSu.TabIndex = 5;
            this.btnLichSu.Text = "Lịch Sử";
            this.btnLichSu.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnLichSu.TextOffset = new System.Drawing.Point(15, 0);
            this.btnLichSu.Click += new System.EventHandler(this.btnLichSu_Click);
            // 
            // btnKho
            // 
            this.btnKho.Animated = true;
            this.btnKho.BorderRadius = 12;
            this.btnKho.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnKho.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnKho.FillColor = System.Drawing.Color.Orange;
            this.btnKho.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKho.ForeColor = System.Drawing.Color.Black;
            this.btnKho.Image = ((System.Drawing.Image)(resources.GetObject("btnKho.Image")));
            this.btnKho.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnKho.ImageSize = new System.Drawing.Size(45, 40);
            this.btnKho.Location = new System.Drawing.Point(20, 516);
            this.btnKho.Name = "btnKho";
            this.btnKho.Size = new System.Drawing.Size(210, 50);
            this.btnKho.TabIndex = 4;
            this.btnKho.Text = "Quản Lý Kho";
            this.btnKho.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnKho.TextOffset = new System.Drawing.Point(15, 0);
            this.btnKho.Click += new System.EventHandler(this.btnKho_Click);
            // 
            // btnTonKho
            // 
            this.btnTonKho.Animated = true;
            this.btnTonKho.BorderRadius = 12;
            this.btnTonKho.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnTonKho.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnTonKho.FillColor = System.Drawing.Color.Orange;
            this.btnTonKho.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTonKho.ForeColor = System.Drawing.Color.Black;
            this.btnTonKho.Image = ((System.Drawing.Image)(resources.GetObject("btnTonKho.Image")));
            this.btnTonKho.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnTonKho.ImageSize = new System.Drawing.Size(45, 40);
            this.btnTonKho.Location = new System.Drawing.Point(20, 250);
            this.btnTonKho.Name = "btnTonKho";
            this.btnTonKho.Size = new System.Drawing.Size(210, 50);
            this.btnTonKho.TabIndex = 3;
            this.btnTonKho.Text = "Tồn Kho";
            this.btnTonKho.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnTonKho.TextOffset = new System.Drawing.Point(15, 0);
            this.btnTonKho.Click += new System.EventHandler(this.btnTonKho_Click);
            // 
            // btnDanhMuc
            // 
            this.btnDanhMuc.Animated = true;
            this.btnDanhMuc.BorderRadius = 12;
            this.btnDanhMuc.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnDanhMuc.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnDanhMuc.CheckedState.ForeColor = System.Drawing.Color.White;
            this.btnDanhMuc.FillColor = System.Drawing.Color.Orange;
            this.btnDanhMuc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDanhMuc.ForeColor = System.Drawing.Color.Black;
            this.btnDanhMuc.Image = ((System.Drawing.Image)(resources.GetObject("btnDanhMuc.Image")));
            this.btnDanhMuc.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnDanhMuc.ImageSize = new System.Drawing.Size(45, 40);
            this.btnDanhMuc.Location = new System.Drawing.Point(20, 185);
            this.btnDanhMuc.Name = "btnDanhMuc";
            this.btnDanhMuc.Size = new System.Drawing.Size(210, 50);
            this.btnDanhMuc.TabIndex = 2;
            this.btnDanhMuc.Text = "Danh Mục";
            this.btnDanhMuc.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnDanhMuc.TextOffset = new System.Drawing.Point(15, 0);
            this.btnDanhMuc.Click += new System.EventHandler(this.btnDanhMuc_Click);
            // 
            // btnMatHang
            // 
            this.btnMatHang.Animated = true;
            this.btnMatHang.BorderRadius = 12;
            this.btnMatHang.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnMatHang.Checked = true;
            this.btnMatHang.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnMatHang.CheckedState.ForeColor = System.Drawing.Color.White;
            this.btnMatHang.FillColor = System.Drawing.Color.Orange;
            this.btnMatHang.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMatHang.ForeColor = System.Drawing.Color.Black;
            this.btnMatHang.Image = ((System.Drawing.Image)(resources.GetObject("btnMatHang.Image")));
            this.btnMatHang.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnMatHang.ImageSize = new System.Drawing.Size(45, 40);
            this.btnMatHang.Location = new System.Drawing.Point(20, 120);
            this.btnMatHang.Name = "btnMatHang";
            this.btnMatHang.Size = new System.Drawing.Size(210, 50);
            this.btnMatHang.TabIndex = 1;
            this.btnMatHang.Text = "Mặt Hàng";
            this.btnMatHang.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnMatHang.TextOffset = new System.Drawing.Point(15, 0);
            this.btnMatHang.Click += new System.EventHandler(this.btnMatHang_Click);
            // 
            // lblLogo
            // 
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblLogo.Location = new System.Drawing.Point(0, 30);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(250, 50);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "Quản Lý Kho";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlKhoCon
            // 
            this.pnlKhoCon.Controls.Add(this.btnNhapHang);
            this.pnlKhoCon.Controls.Add(this.btnXuatHang);
            this.pnlKhoCon.Location = new System.Drawing.Point(20, 572);
            this.pnlKhoCon.Name = "pnlKhoCon";
            this.pnlKhoCon.Size = new System.Drawing.Size(210, 110);
            this.pnlKhoCon.TabIndex = 7;
            this.pnlKhoCon.Visible = false;
            // 
            // btnNhapHang
            // 
            this.btnNhapHang.BorderRadius = 10;
            this.btnNhapHang.FillColor = System.Drawing.Color.DarkOrange;
            this.btnNhapHang.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNhapHang.ForeColor = System.Drawing.Color.Black;
            this.btnNhapHang.Image = ((System.Drawing.Image)(resources.GetObject("btnNhapHang.Image")));
            this.btnNhapHang.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNhapHang.ImageSize = new System.Drawing.Size(45, 40);
            this.btnNhapHang.Location = new System.Drawing.Point(0, 4);
            this.btnNhapHang.Name = "btnNhapHang";
            this.btnNhapHang.Size = new System.Drawing.Size(210, 45);
            this.btnNhapHang.TabIndex = 0;
            this.btnNhapHang.Text = "   Nhập Hàng";
            this.btnNhapHang.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNhapHang.Click += new System.EventHandler(this.btnNhapHang_Click_1);
            // 
            // btnXuatHang
            // 
            this.btnXuatHang.BorderRadius = 10;
            this.btnXuatHang.FillColor = System.Drawing.Color.DarkOrange;
            this.btnXuatHang.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnXuatHang.ForeColor = System.Drawing.Color.Black;
            this.btnXuatHang.Image = ((System.Drawing.Image)(resources.GetObject("btnXuatHang.Image")));
            this.btnXuatHang.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnXuatHang.ImageSize = new System.Drawing.Size(45, 40);
            this.btnXuatHang.Location = new System.Drawing.Point(0, 55);
            this.btnXuatHang.Name = "btnXuatHang";
            this.btnXuatHang.Size = new System.Drawing.Size(210, 45);
            this.btnXuatHang.TabIndex = 1;
            this.btnXuatHang.Text = "   Xuất Hàng";
            this.btnXuatHang.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnXuatHang.Click += new System.EventHandler(this.btnXuatHang_Click_1);
            // 
            // pnlContent
            // 
            this.pnlContent.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlContent.BackColor = System.Drawing.Color.Transparent;
            this.pnlContent.BorderRadius = 25;
            this.pnlContent.Controls.Add(this.dgvData);
            this.pnlContent.FillColor = System.Drawing.Color.White;
            this.pnlContent.Location = new System.Drawing.Point(283, 6);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(20);
            this.pnlContent.ShadowDecoration.BorderRadius = 25;
            this.pnlContent.ShadowDecoration.Enabled = true;
            this.pnlContent.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(5, 5, 12, 12);
            this.pnlContent.Size = new System.Drawing.Size(1293, 860);
            this.pnlContent.TabIndex = 2;
            // 
            // dgvData
            // 
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            this.dgvData.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvData.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvData.ColumnHeadersHeight = 45;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(239)))), ((int)(((byte)(222)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvData.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvData.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvData.Location = new System.Drawing.Point(20, 23);
            this.dgvData.Name = "dgvData";
            this.dgvData.RowHeadersVisible = false;
            this.dgvData.RowHeadersWidth = 51;
            this.dgvData.RowTemplate.Height = 50;
            this.dgvData.Size = new System.Drawing.Size(1250, 738);
            this.dgvData.TabIndex = 0;
            this.dgvData.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvData.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvData.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvData.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvData.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvData.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvData.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvData.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dgvData.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvData.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvData.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvData.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvData.ThemeStyle.HeaderStyle.Height = 45;
            this.dgvData.ThemeStyle.ReadOnly = false;
            this.dgvData.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvData.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvData.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvData.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvData.ThemeStyle.RowsStyle.Height = 50;
            this.dgvData.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvData.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 30;
            this.guna2Elipse1.TargetControl = this;
            // 
            // guna2DragControl1
            // 
            this.guna2DragControl1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2DragControl1.UseTransparentDrag = true;
            // 
            // frm_nhanvien
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1585, 907);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_nhanvien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frm_nhanvien_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlKhoCon.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Panel pnlKhoCon;
        private Guna.UI2.WinForms.Guna2Button btnNhapHang;
        private Guna.UI2.WinForms.Guna2Button btnXuatHang;
        private Guna.UI2.WinForms.Guna2Panel pnlSidebar;
        private Guna.UI2.WinForms.Guna2Button btnMatHang;
        private Guna.UI2.WinForms.Guna2Button btnDanhMuc;
        private Guna.UI2.WinForms.Guna2Button btnTonKho;
        private Guna.UI2.WinForms.Guna2Button btnKho;
        private Guna.UI2.WinForms.Guna2Button btnLichSu;
        private Guna.UI2.WinForms.Guna2Button btnDangXuat;
        private System.Windows.Forms.Label lblLogo;
        private Guna.UI2.WinForms.Guna2Panel pnlContent;
        private Guna.UI2.WinForms.Guna2DataGridView dgvData;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;
        private Guna.UI2.WinForms.Guna2Button btnthongke;
        private Guna.UI2.WinForms.Guna2Button btntimkiem;
    }
}