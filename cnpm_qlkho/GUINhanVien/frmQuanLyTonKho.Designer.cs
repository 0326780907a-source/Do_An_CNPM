namespace cnpm_qlkho.GUINhanVien
{
    partial class frmQuanLyTonKho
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvTonKho = new System.Windows.Forms.DataGridView();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLichSu = new System.Windows.Forms.Button();
            this.btnKiemKe = new System.Windows.Forms.Button();
            this.btnKiemTraXuat = new System.Windows.Forms.Button();
            this.btnCapNhatTon = new System.Windows.Forms.Button();
            this.pnlKiemTra = new System.Windows.Forms.Panel();
            this.lblPanelTitle = new System.Windows.Forms.Label();
            this.lblChonHang = new System.Windows.Forms.Label();
            this.cmbChonHang = new System.Windows.Forms.ComboBox();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.txtSoLuongXuat = new System.Windows.Forms.TextBox();
            this.btnThemTest = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnDongPanel = new System.Windows.Forms.Button();
            this.dgvDanhSachTest = new System.Windows.Forms.DataGridView();
            this.pnlCapNhatTon = new System.Windows.Forms.Panel();
            this.lblTitleCapNhat = new System.Windows.Forms.Label();
            this.rdoNhapKho = new System.Windows.Forms.RadioButton();
            this.rdoXuatKho = new System.Windows.Forms.RadioButton();
            this.lblChonHangCapNhat = new System.Windows.Forms.Label();
            this.cmbHangCapNhat = new System.Windows.Forms.ComboBox();
            this.lblSoLuongCapNhat = new System.Windows.Forms.Label();
            this.txtSoLuongCapNhat = new System.Windows.Forms.TextBox();
            this.btnLuuCapNhat = new System.Windows.Forms.Button();
            this.btnDongCapNhat = new System.Windows.Forms.Button();
            this.pnlLichSu = new System.Windows.Forms.Panel();
            this.lblTitleLichSu = new System.Windows.Forms.Label();
            this.dgvLichSu = new System.Windows.Forms.DataGridView();
            this.btnDongLichSu = new System.Windows.Forms.Button();
            this.pnlKiemKe = new System.Windows.Forms.Panel();
            this.lblTitleKiemKe = new System.Windows.Forms.Label();
            this.dgvKiemKe = new System.Windows.Forms.DataGridView();
            this.btnLuuKiemKe = new System.Windows.Forms.Button();
            this.btnDongKiemKe = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            this.pnlKiemTra.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachTest)).BeginInit();
            this.pnlCapNhatTon.SuspendLayout();
            this.pnlLichSu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).BeginInit();
            this.pnlKiemKe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKiemKe)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.pnlHeader.Controls.Add(this.lblThongBao);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(260, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(920, 80);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblThongBao
            // 
            this.lblThongBao.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblThongBao.AutoSize = true;
            this.lblThongBao.BackColor = System.Drawing.Color.Transparent;
            this.lblThongBao.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblThongBao.ForeColor = System.Drawing.Color.Red;
            this.lblThongBao.Location = new System.Drawing.Point(387, 23);
            this.lblThongBao.Name = "lblThongBao";
            this.lblThongBao.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.lblThongBao.Size = new System.Drawing.Size(325, 38);
            this.lblThongBao.TabIndex = 0;
            this.lblThongBao.Text = "Thông báo: Hệ thống ổn định";
            this.lblThongBao.Click += new System.EventHandler(this.lblThongBao_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Black", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTitle.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblTitle.Location = new System.Drawing.Point(15, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(303, 41);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "QUẢN LÝ TỒN KHO";
            // 
            // dgvTonKho
            // 
            this.dgvTonKho.BackgroundColor = System.Drawing.Color.DarkGray;
            this.dgvTonKho.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTonKho.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTonKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTonKho.Location = new System.Drawing.Point(260, 80);
            this.dgvTonKho.Name = "dgvTonKho";
            this.dgvTonKho.RowHeadersWidth = 51;
            this.dgvTonKho.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTonKho.Size = new System.Drawing.Size(920, 478);
            this.dgvTonKho.TabIndex = 0;
            this.dgvTonKho.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTonKho_CellContentClick);
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.pnlSidebar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pnlSidebar.Controls.Add(this.btnLichSu);
            this.pnlSidebar.Controls.Add(this.btnKiemKe);
            this.pnlSidebar.Controls.Add(this.btnKiemTraXuat);
            this.pnlSidebar.Controls.Add(this.btnCapNhatTon);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(260, 558);
            this.pnlSidebar.TabIndex = 2;
            // 
            // btnLichSu
            // 
            this.btnLichSu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnLichSu.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnLichSu.FlatAppearance.BorderSize = 4;
            this.btnLichSu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLichSu.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnLichSu.ForeColor = System.Drawing.Color.White;
            this.btnLichSu.Location = new System.Drawing.Point(0, 281);
            this.btnLichSu.Name = "btnLichSu";
            this.btnLichSu.Size = new System.Drawing.Size(260, 60);
            this.btnLichSu.TabIndex = 0;
            this.btnLichSu.Text = "  🕒 Lịch Sử Thay Đổi";
            this.btnLichSu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLichSu.UseVisualStyleBackColor = false;
            this.btnLichSu.Click += new System.EventHandler(this.btnLichSu_Click);
            // 
            // btnKiemKe
            // 
            this.btnKiemKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnKiemKe.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnKiemKe.FlatAppearance.BorderSize = 4;
            this.btnKiemKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKiemKe.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnKiemKe.ForeColor = System.Drawing.Color.White;
            this.btnKiemKe.Location = new System.Drawing.Point(0, 225);
            this.btnKiemKe.Name = "btnKiemKe";
            this.btnKiemKe.Size = new System.Drawing.Size(260, 60);
            this.btnKiemKe.TabIndex = 1;
            this.btnKiemKe.Text = "  📋 Kiểm Kê Kho";
            this.btnKiemKe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKiemKe.UseVisualStyleBackColor = false;
            this.btnKiemKe.Click += new System.EventHandler(this.btnKiemKe_Click);
            // 
            // btnKiemTraXuat
            // 
            this.btnKiemTraXuat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnKiemTraXuat.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnKiemTraXuat.FlatAppearance.BorderSize = 4;
            this.btnKiemTraXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKiemTraXuat.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnKiemTraXuat.ForeColor = System.Drawing.Color.White;
            this.btnKiemTraXuat.Location = new System.Drawing.Point(0, 168);
            this.btnKiemTraXuat.Name = "btnKiemTraXuat";
            this.btnKiemTraXuat.Size = new System.Drawing.Size(260, 60);
            this.btnKiemTraXuat.TabIndex = 2;
            this.btnKiemTraXuat.Text = "  📤 Xuất Kho (Kiểm Tra)";
            this.btnKiemTraXuat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKiemTraXuat.UseVisualStyleBackColor = false;
            this.btnKiemTraXuat.Click += new System.EventHandler(this.btnKiemTraXuat_Click);
            // 
            // btnCapNhatTon
            // 
            this.btnCapNhatTon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnCapNhatTon.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnCapNhatTon.FlatAppearance.BorderSize = 4;
            this.btnCapNhatTon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapNhatTon.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnCapNhatTon.ForeColor = System.Drawing.Color.White;
            this.btnCapNhatTon.Location = new System.Drawing.Point(0, 111);
            this.btnCapNhatTon.Name = "btnCapNhatTon";
            this.btnCapNhatTon.Size = new System.Drawing.Size(260, 60);
            this.btnCapNhatTon.TabIndex = 3;
            this.btnCapNhatTon.Text = "  📥 Cập Nhật Tồn Kho";
            this.btnCapNhatTon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCapNhatTon.UseVisualStyleBackColor = false;
            this.btnCapNhatTon.Click += new System.EventHandler(this.btnCapNhatTon_Click);
            // 
            // pnlKiemTra
            // 
            this.pnlKiemTra.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlKiemTra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKiemTra.Controls.Add(this.lblPanelTitle);
            this.pnlKiemTra.Controls.Add(this.lblChonHang);
            this.pnlKiemTra.Controls.Add(this.cmbChonHang);
            this.pnlKiemTra.Controls.Add(this.lblSoLuong);
            this.pnlKiemTra.Controls.Add(this.txtSoLuongXuat);
            this.pnlKiemTra.Controls.Add(this.btnThemTest);
            this.pnlKiemTra.Controls.Add(this.btnLamMoi);
            this.pnlKiemTra.Controls.Add(this.btnDongPanel);
            this.pnlKiemTra.Controls.Add(this.dgvDanhSachTest);
            this.pnlKiemTra.Location = new System.Drawing.Point(359, 122);
            this.pnlKiemTra.Name = "pnlKiemTra";
            this.pnlKiemTra.Size = new System.Drawing.Size(738, 400);
            this.pnlKiemTra.TabIndex = 4;
            this.pnlKiemTra.Visible = false;
            // 
            // lblPanelTitle
            // 
            this.lblPanelTitle.AutoSize = true;
            this.lblPanelTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPanelTitle.Location = new System.Drawing.Point(183, 18);
            this.lblPanelTitle.Name = "lblPanelTitle";
            this.lblPanelTitle.Size = new System.Drawing.Size(348, 32);
            this.lblPanelTitle.TabIndex = 0;
            this.lblPanelTitle.Text = "DANH SÁCH KIỂM TRA XUẤT";
            // 
            // lblChonHang
            // 
            this.lblChonHang.AutoSize = true;
            this.lblChonHang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblChonHang.Location = new System.Drawing.Point(16, 70);
            this.lblChonHang.Name = "lblChonHang";
            this.lblChonHang.Size = new System.Drawing.Size(134, 23);
            this.lblChonHang.TabIndex = 1;
            this.lblChonHang.Text = "Chọn mặt hàng:";
            // 
            // cmbChonHang
            // 
            this.cmbChonHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbChonHang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbChonHang.Location = new System.Drawing.Point(156, 67);
            this.cmbChonHang.Name = "cmbChonHang";
            this.cmbChonHang.Size = new System.Drawing.Size(285, 31);
            this.cmbChonHang.TabIndex = 2;
            // 
            // lblSoLuong
            // 
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSoLuong.Location = new System.Drawing.Point(473, 70);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(82, 23);
            this.lblSoLuong.TabIndex = 3;
            this.lblSoLuong.Text = "Cần xuất:";
            // 
            // txtSoLuongXuat
            // 
            this.txtSoLuongXuat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSoLuongXuat.Location = new System.Drawing.Point(561, 66);
            this.txtSoLuongXuat.Name = "txtSoLuongXuat";
            this.txtSoLuongXuat.Size = new System.Drawing.Size(60, 30);
            this.txtSoLuongXuat.TabIndex = 4;
            // 
            // btnThemTest
            // 
            this.btnThemTest.BackColor = System.Drawing.Color.SteelBlue;
            this.btnThemTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemTest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnThemTest.ForeColor = System.Drawing.Color.White;
            this.btnThemTest.Location = new System.Drawing.Point(627, 67);
            this.btnThemTest.Name = "btnThemTest";
            this.btnThemTest.Size = new System.Drawing.Size(80, 29);
            this.btnThemTest.TabIndex = 5;
            this.btnThemTest.Text = "Thêm";
            this.btnThemTest.UseVisualStyleBackColor = false;
            this.btnThemTest.Click += new System.EventHandler(this.btnThemTest_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.Orange;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(340, 350);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(140, 35);
            this.btnLamMoi.TabIndex = 6;
            this.btnLamMoi.Text = "Làm mới danh sách";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnDongPanel
            // 
            this.btnDongPanel.BackColor = System.Drawing.Color.Red;
            this.btnDongPanel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDongPanel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDongPanel.ForeColor = System.Drawing.Color.White;
            this.btnDongPanel.Location = new System.Drawing.Point(490, 350);
            this.btnDongPanel.Name = "btnDongPanel";
            this.btnDongPanel.Size = new System.Drawing.Size(140, 35);
            this.btnDongPanel.TabIndex = 7;
            this.btnDongPanel.Text = "Đóng";
            this.btnDongPanel.UseVisualStyleBackColor = false;
            this.btnDongPanel.Click += new System.EventHandler(this.btnDongPanel_Click);
            // 
            // dgvDanhSachTest
            // 
            this.dgvDanhSachTest.AllowUserToAddRows = false;
            this.dgvDanhSachTest.BackgroundColor = System.Drawing.Color.White;
            this.dgvDanhSachTest.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDanhSachTest.Location = new System.Drawing.Point(20, 110);
            this.dgvDanhSachTest.Name = "dgvDanhSachTest";
            this.dgvDanhSachTest.ReadOnly = true;
            this.dgvDanhSachTest.RowHeadersWidth = 51;
            this.dgvDanhSachTest.Size = new System.Drawing.Size(687, 220);
            this.dgvDanhSachTest.TabIndex = 8;
            // 
            // pnlCapNhatTon
            // 
            this.pnlCapNhatTon.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlCapNhatTon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCapNhatTon.Controls.Add(this.lblTitleCapNhat);
            this.pnlCapNhatTon.Controls.Add(this.rdoNhapKho);
            this.pnlCapNhatTon.Controls.Add(this.rdoXuatKho);
            this.pnlCapNhatTon.Controls.Add(this.lblChonHangCapNhat);
            this.pnlCapNhatTon.Controls.Add(this.cmbHangCapNhat);
            this.pnlCapNhatTon.Controls.Add(this.lblSoLuongCapNhat);
            this.pnlCapNhatTon.Controls.Add(this.txtSoLuongCapNhat);
            this.pnlCapNhatTon.Controls.Add(this.btnLuuCapNhat);
            this.pnlCapNhatTon.Controls.Add(this.btnDongCapNhat);
            this.pnlCapNhatTon.Location = new System.Drawing.Point(494, 102);
            this.pnlCapNhatTon.Name = "pnlCapNhatTon";
            this.pnlCapNhatTon.Size = new System.Drawing.Size(496, 280);
            this.pnlCapNhatTon.TabIndex = 5;
            this.pnlCapNhatTon.Visible = false;
            // 
            // lblTitleCapNhat
            // 
            this.lblTitleCapNhat.AutoSize = true;
            this.lblTitleCapNhat.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitleCapNhat.Location = new System.Drawing.Point(91, 16);
            this.lblTitleCapNhat.Name = "lblTitleCapNhat";
            this.lblTitleCapNhat.Size = new System.Drawing.Size(326, 32);
            this.lblTitleCapNhat.TabIndex = 0;
            this.lblTitleCapNhat.Text = "CẬP NHẬT SỐ LƯỢNG KHO";
            // 
            // rdoNhapKho
            // 
            this.rdoNhapKho.AutoSize = true;
            this.rdoNhapKho.Checked = true;
            this.rdoNhapKho.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rdoNhapKho.ForeColor = System.Drawing.Color.Green;
            this.rdoNhapKho.Location = new System.Drawing.Point(120, 65);
            this.rdoNhapKho.Name = "rdoNhapKho";
            this.rdoNhapKho.Size = new System.Drawing.Size(110, 27);
            this.rdoNhapKho.TabIndex = 1;
            this.rdoNhapKho.TabStop = true;
            this.rdoNhapKho.Text = "Nhập Kho";
            // 
            // rdoXuatKho
            // 
            this.rdoXuatKho.AutoSize = true;
            this.rdoXuatKho.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rdoXuatKho.ForeColor = System.Drawing.Color.Red;
            this.rdoXuatKho.Location = new System.Drawing.Point(279, 65);
            this.rdoXuatKho.Name = "rdoXuatKho";
            this.rdoXuatKho.Size = new System.Drawing.Size(104, 27);
            this.rdoXuatKho.TabIndex = 2;
            this.rdoXuatKho.Text = "Xuất Kho";
            // 
            // lblChonHangCapNhat
            // 
            this.lblChonHangCapNhat.AutoSize = true;
            this.lblChonHangCapNhat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblChonHangCapNhat.Location = new System.Drawing.Point(30, 110);
            this.lblChonHangCapNhat.Name = "lblChonHangCapNhat";
            this.lblChonHangCapNhat.Size = new System.Drawing.Size(134, 23);
            this.lblChonHangCapNhat.TabIndex = 3;
            this.lblChonHangCapNhat.Text = "Chọn mặt hàng:";
            // 
            // cmbHangCapNhat
            // 
            this.cmbHangCapNhat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHangCapNhat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbHangCapNhat.Location = new System.Drawing.Point(181, 107);
            this.cmbHangCapNhat.Name = "cmbHangCapNhat";
            this.cmbHangCapNhat.Size = new System.Drawing.Size(260, 31);
            this.cmbHangCapNhat.TabIndex = 4;
            // 
            // lblSoLuongCapNhat
            // 
            this.lblSoLuongCapNhat.AutoSize = true;
            this.lblSoLuongCapNhat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSoLuongCapNhat.Location = new System.Drawing.Point(30, 160);
            this.lblSoLuongCapNhat.Name = "lblSoLuongCapNhat";
            this.lblSoLuongCapNhat.Size = new System.Drawing.Size(82, 23);
            this.lblSoLuongCapNhat.TabIndex = 5;
            this.lblSoLuongCapNhat.Text = "Số lượng:";
            // 
            // txtSoLuongCapNhat
            // 
            this.txtSoLuongCapNhat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSoLuongCapNhat.Location = new System.Drawing.Point(181, 157);
            this.txtSoLuongCapNhat.Name = "txtSoLuongCapNhat";
            this.txtSoLuongCapNhat.Size = new System.Drawing.Size(100, 30);
            this.txtSoLuongCapNhat.TabIndex = 6;
            // 
            // btnLuuCapNhat
            // 
            this.btnLuuCapNhat.BackColor = System.Drawing.Color.Orange;
            this.btnLuuCapNhat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuCapNhat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLuuCapNhat.ForeColor = System.Drawing.Color.White;
            this.btnLuuCapNhat.Location = new System.Drawing.Point(90, 215);
            this.btnLuuCapNhat.Name = "btnLuuCapNhat";
            this.btnLuuCapNhat.Size = new System.Drawing.Size(150, 35);
            this.btnLuuCapNhat.TabIndex = 7;
            this.btnLuuCapNhat.Text = "Lưu Cập Nhật";
            this.btnLuuCapNhat.UseVisualStyleBackColor = false;
            this.btnLuuCapNhat.Click += new System.EventHandler(this.btnLuuCapNhat_Click);
            // 
            // btnDongCapNhat
            // 
            this.btnDongCapNhat.BackColor = System.Drawing.Color.Red;
            this.btnDongCapNhat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDongCapNhat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDongCapNhat.ForeColor = System.Drawing.Color.White;
            this.btnDongCapNhat.Location = new System.Drawing.Point(230, 215);
            this.btnDongCapNhat.Name = "btnDongCapNhat";
            this.btnDongCapNhat.Size = new System.Drawing.Size(120, 35);
            this.btnDongCapNhat.TabIndex = 8;
            this.btnDongCapNhat.Text = "Đóng";
            this.btnDongCapNhat.UseVisualStyleBackColor = false;
            this.btnDongCapNhat.Click += new System.EventHandler(this.btnDongCapNhat_Click);
            // 
            // pnlLichSu
            // 
            this.pnlLichSu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlLichSu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLichSu.Controls.Add(this.lblTitleLichSu);
            this.pnlLichSu.Controls.Add(this.dgvLichSu);
            this.pnlLichSu.Controls.Add(this.btnDongLichSu);
            this.pnlLichSu.Location = new System.Drawing.Point(340, 100);
            this.pnlLichSu.Name = "pnlLichSu";
            this.pnlLichSu.Size = new System.Drawing.Size(780, 420);
            this.pnlLichSu.TabIndex = 9;
            this.pnlLichSu.Visible = false;
            // 
            // lblTitleLichSu
            // 
            this.lblTitleLichSu.AutoSize = true;
            this.lblTitleLichSu.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitleLichSu.Location = new System.Drawing.Point(195, 8);
            this.lblTitleLichSu.Name = "lblTitleLichSu";
            this.lblTitleLichSu.Size = new System.Drawing.Size(406, 37);
            this.lblTitleLichSu.TabIndex = 0;
            this.lblTitleLichSu.Text = "LỊCH SỬ BIẾN ĐỘNG TỒN KHO";
            // 
            // dgvLichSu
            // 
            this.dgvLichSu.AllowUserToAddRows = false;
            this.dgvLichSu.BackgroundColor = System.Drawing.Color.White;
            this.dgvLichSu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLichSu.Location = new System.Drawing.Point(20, 60);
            this.dgvLichSu.Name = "dgvLichSu";
            this.dgvLichSu.ReadOnly = true;
            this.dgvLichSu.RowHeadersWidth = 51;
            this.dgvLichSu.Size = new System.Drawing.Size(740, 300);
            this.dgvLichSu.TabIndex = 1;
            // 
            // btnDongLichSu
            // 
            this.btnDongLichSu.BackColor = System.Drawing.Color.Red;
            this.btnDongLichSu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDongLichSu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDongLichSu.ForeColor = System.Drawing.Color.White;
            this.btnDongLichSu.Location = new System.Drawing.Point(330, 370);
            this.btnDongLichSu.Name = "btnDongLichSu";
            this.btnDongLichSu.Size = new System.Drawing.Size(120, 35);
            this.btnDongLichSu.TabIndex = 2;
            this.btnDongLichSu.Text = "Đóng";
            this.btnDongLichSu.UseVisualStyleBackColor = false;
            this.btnDongLichSu.Click += new System.EventHandler(this.btnDongLichSu_Click);
            // 
            // pnlKiemKe
            // 
            this.pnlKiemKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.pnlKiemKe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKiemKe.Controls.Add(this.lblTitleKiemKe);
            this.pnlKiemKe.Controls.Add(this.dgvKiemKe);
            this.pnlKiemKe.Controls.Add(this.btnLuuKiemKe);
            this.pnlKiemKe.Controls.Add(this.btnDongKiemKe);
            this.pnlKiemKe.Location = new System.Drawing.Point(260, 80);
            this.pnlKiemKe.Name = "pnlKiemKe";
            this.pnlKiemKe.Size = new System.Drawing.Size(920, 478);
            this.pnlKiemKe.TabIndex = 10;
            this.pnlKiemKe.Visible = false;
            // 
            // lblTitleKiemKe
            // 
            this.lblTitleKiemKe.AutoSize = true;
            this.lblTitleKiemKe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitleKiemKe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.lblTitleKiemKe.Location = new System.Drawing.Point(280, 15);
            this.lblTitleKiemKe.Name = "lblTitleKiemKe";
            this.lblTitleKiemKe.Size = new System.Drawing.Size(277, 37);
            this.lblTitleKiemKe.TabIndex = 0;
            this.lblTitleKiemKe.Text = "PHIẾU KIỂM KÊ KHO";
            // 
            // dgvKiemKe
            // 
            this.dgvKiemKe.AllowUserToAddRows = false;
            this.dgvKiemKe.BackgroundColor = System.Drawing.Color.White;
            this.dgvKiemKe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKiemKe.Location = new System.Drawing.Point(20, 60);
            this.dgvKiemKe.Name = "dgvKiemKe";
            this.dgvKiemKe.RowHeadersWidth = 51;
            this.dgvKiemKe.Size = new System.Drawing.Size(760, 310);
            this.dgvKiemKe.TabIndex = 1;
            // 
            // btnLuuKiemKe
            // 
            this.btnLuuKiemKe.BackColor = System.Drawing.Color.Orange;
            this.btnLuuKiemKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuKiemKe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLuuKiemKe.ForeColor = System.Drawing.Color.White;
            this.btnLuuKiemKe.Location = new System.Drawing.Point(260, 390);
            this.btnLuuKiemKe.Name = "btnLuuKiemKe";
            this.btnLuuKiemKe.Size = new System.Drawing.Size(140, 35);
            this.btnLuuKiemKe.TabIndex = 2;
            this.btnLuuKiemKe.Text = "Lưu Kiểm Kê";
            this.btnLuuKiemKe.UseVisualStyleBackColor = false;
            this.btnLuuKiemKe.Click += new System.EventHandler(this.btnLuuKiemKe_Click);
            // 
            // btnDongKiemKe
            // 
            this.btnDongKiemKe.BackColor = System.Drawing.Color.Red;
            this.btnDongKiemKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDongKiemKe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDongKiemKe.ForeColor = System.Drawing.Color.White;
            this.btnDongKiemKe.Location = new System.Drawing.Point(420, 390);
            this.btnDongKiemKe.Name = "btnDongKiemKe";
            this.btnDongKiemKe.Size = new System.Drawing.Size(140, 35);
            this.btnDongKiemKe.TabIndex = 3;
            this.btnDongKiemKe.Text = "Đóng";
            this.btnDongKiemKe.UseVisualStyleBackColor = false;
            this.btnDongKiemKe.Click += new System.EventHandler(this.btnDongKiemKe_Click);
            // 
            // frmQuanLyTonKho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.ClientSize = new System.Drawing.Size(1180, 558);
            this.Controls.Add(this.pnlKiemKe);
            this.Controls.Add(this.pnlLichSu);
            this.Controls.Add(this.pnlCapNhatTon);
            this.Controls.Add(this.pnlKiemTra);
            this.Controls.Add(this.dgvTonKho);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "frmQuanLyTonKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Tồn Kho";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmQuanLyTonKho_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).EndInit();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlKiemTra.ResumeLayout(false);
            this.pnlKiemTra.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachTest)).EndInit();
            this.pnlCapNhatTon.ResumeLayout(false);
            this.pnlCapNhatTon.PerformLayout();
            this.pnlLichSu.ResumeLayout(false);
            this.pnlLichSu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).EndInit();
            this.pnlKiemKe.ResumeLayout(false);
            this.pnlKiemKe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKiemKe)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.DataGridView dgvTonKho;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.Button btnCapNhatTon;
        private System.Windows.Forms.Button btnKiemTraXuat;
        private System.Windows.Forms.Button btnKiemKe;
        private System.Windows.Forms.Button btnLichSu;
        private System.Windows.Forms.Panel pnlKiemTra;
        private System.Windows.Forms.Label lblPanelTitle;
        private System.Windows.Forms.Label lblChonHang;
        private System.Windows.Forms.ComboBox cmbChonHang;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.TextBox txtSoLuongXuat;
        private System.Windows.Forms.Button btnThemTest;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnDongPanel;
        private System.Windows.Forms.DataGridView dgvDanhSachTest;
        private System.Windows.Forms.Panel pnlCapNhatTon;
        private System.Windows.Forms.Label lblTitleCapNhat;
        private System.Windows.Forms.RadioButton rdoNhapKho;
        private System.Windows.Forms.RadioButton rdoXuatKho;
        private System.Windows.Forms.Label lblChonHangCapNhat;
        private System.Windows.Forms.ComboBox cmbHangCapNhat;
        private System.Windows.Forms.Label lblSoLuongCapNhat;
        private System.Windows.Forms.TextBox txtSoLuongCapNhat;
        private System.Windows.Forms.Button btnLuuCapNhat;
        private System.Windows.Forms.Button btnDongCapNhat;

        private System.Windows.Forms.Panel pnlLichSu;
        private System.Windows.Forms.Label lblTitleLichSu;
        private System.Windows.Forms.DataGridView dgvLichSu;
        private System.Windows.Forms.Button btnDongLichSu;

        private System.Windows.Forms.Panel pnlKiemKe;
        private System.Windows.Forms.Label lblTitleKiemKe;
        private System.Windows.Forms.DataGridView dgvKiemKe;
        private System.Windows.Forms.Button btnLuuKiemKe;
        private System.Windows.Forms.Button btnDongKiemKe;
    }
}
