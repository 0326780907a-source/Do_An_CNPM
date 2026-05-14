namespace cnpm_qlkho.GUINhanVien
{
    partial class frmQuanlyDanhmuc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuanlyDanhmuc));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMa = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtTen = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtMota = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSua = new Guna.UI2.WinForms.Guna2Button();
            this.btnXoa = new Guna.UI2.WinForms.Guna2Button();
            this.btnThem = new Guna.UI2.WinForms.Guna2Button();
            this.btnLammoi = new Guna.UI2.WinForms.Guna2Button();
            this.gbBoLoc = new Guna.UI2.WinForms.Guna2GroupBox();
            this.btnLoc = new Guna.UI2.WinForms.Guna2Button();
            this.cbbThutu = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cbbSapxep = new Guna.UI2.WinForms.Guna2ComboBox();
            this.gbTimKiem = new Guna.UI2.WinForms.Guna2GroupBox();
            this.btnTimkiem = new Guna.UI2.WinForms.Guna2Button();
            this.txtTimdanhmuc = new Guna.UI2.WinForms.Guna2TextBox();
            this.gbDanhSach = new Guna.UI2.WinForms.Guna2GroupBox();
            this.dtg = new Guna.UI2.WinForms.Guna2DataGridView();
            this.guna2ShadowForm1 = new Guna.UI2.WinForms.Guna2ShadowForm(this.components);
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.gbBoLoc.SuspendLayout();
            this.gbTimKiem.SuspendLayout();
            this.gbDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtg)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(30, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(395, 50);
            this.label1.TabIndex = 10;
            this.label1.Text = "QUẢN LÝ DANH MỤC";
            // 
            // txtMa
            // 
            this.txtMa.BorderRadius = 5;
            this.txtMa.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMa.DefaultText = "";
            this.txtMa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMa.Location = new System.Drawing.Point(38, 90);
            this.txtMa.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtMa.Name = "txtMa";
            this.txtMa.PlaceholderText = "Mã danh mục";
            this.txtMa.SelectedText = "";
            this.txtMa.Size = new System.Drawing.Size(300, 45);
            this.txtMa.TabIndex = 9;
            // 
            // txtTen
            // 
            this.txtTen.BorderRadius = 5;
            this.txtTen.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTen.DefaultText = "";
            this.txtTen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTen.Location = new System.Drawing.Point(360, 90);
            this.txtTen.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtTen.Name = "txtTen";
            this.txtTen.PlaceholderText = "Tên danh mục";
            this.txtTen.SelectedText = "";
            this.txtTen.Size = new System.Drawing.Size(300, 45);
            this.txtTen.TabIndex = 8;
            // 
            // txtMota
            // 
            this.txtMota.BorderRadius = 5;
            this.txtMota.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMota.DefaultText = "";
            this.txtMota.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMota.Location = new System.Drawing.Point(680, 90);
            this.txtMota.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtMota.Name = "txtMota";
            this.txtMota.PlaceholderText = "Mô tả chi tiết...";
            this.txtMota.SelectedText = "";
            this.txtMota.Size = new System.Drawing.Size(580, 45);
            this.txtMota.TabIndex = 7;
            // 
            // btnSua
            // 
            this.btnSua.BorderRadius = 8;
            this.btnSua.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.Black;
            this.btnSua.Image = ((System.Drawing.Image)(resources.GetObject("btnSua.Image")));
            this.btnSua.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnSua.ImageSize = new System.Drawing.Size(30, 25);
            this.btnSua.Location = new System.Drawing.Point(185, 155);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(130, 45);
            this.btnSua.TabIndex = 6;
            this.btnSua.Text = "SỬA";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BorderRadius = 8;
            this.btnXoa.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.Black;
            this.btnXoa.Image = ((System.Drawing.Image)(resources.GetObject("btnXoa.Image")));
            this.btnXoa.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnXoa.ImageSize = new System.Drawing.Size(30, 25);
            this.btnXoa.Location = new System.Drawing.Point(335, 155);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(130, 45);
            this.btnXoa.TabIndex = 5;
            this.btnXoa.Text = "XÓA";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnThem
            // 
            this.btnThem.BorderRadius = 8;
            this.btnThem.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.Black;
            this.btnThem.Image = ((System.Drawing.Image)(resources.GetObject("btnThem.Image")));
            this.btnThem.Location = new System.Drawing.Point(38, 155);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(130, 45);
            this.btnThem.TabIndex = 4;
            this.btnThem.Text = "THÊM";
            this.btnThem.Click += new System.EventHandler(this.tnThem_Click);
            // 
            // btnLammoi
            // 
            this.btnLammoi.BorderRadius = 8;
            this.btnLammoi.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnLammoi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLammoi.ForeColor = System.Drawing.Color.Black;
            this.btnLammoi.Image = ((System.Drawing.Image)(resources.GetObject("btnLammoi.Image")));
            this.btnLammoi.Location = new System.Drawing.Point(485, 155);
            this.btnLammoi.Name = "btnLammoi";
            this.btnLammoi.Size = new System.Drawing.Size(130, 45);
            this.btnLammoi.TabIndex = 3;
            this.btnLammoi.Text = "LÀM MỚI";
            this.btnLammoi.Click += new System.EventHandler(this.btnTimkim_Click);
            // 
            // gbBoLoc
            // 
            this.gbBoLoc.BorderRadius = 10;
            this.gbBoLoc.Controls.Add(this.btnLoc);
            this.gbBoLoc.Controls.Add(this.cbbThutu);
            this.gbBoLoc.Controls.Add(this.cbbSapxep);
            this.gbBoLoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbBoLoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.gbBoLoc.Location = new System.Drawing.Point(38, 230);
            this.gbBoLoc.Name = "gbBoLoc";
            this.gbBoLoc.Size = new System.Drawing.Size(622, 120);
            this.gbBoLoc.TabIndex = 2;
            this.gbBoLoc.Text = "BỘ LỌC";
            // 
            // btnLoc
            // 
            this.btnLoc.BorderRadius = 5;
            this.btnLoc.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnLoc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLoc.ForeColor = System.Drawing.Color.White;
            this.btnLoc.Location = new System.Drawing.Point(470, 60);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Size = new System.Drawing.Size(130, 36);
            this.btnLoc.TabIndex = 0;
            this.btnLoc.Text = "LỌC";
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);
            // 
            // cbbThutu
            // 
            this.cbbThutu.BackColor = System.Drawing.Color.Transparent;
            this.cbbThutu.BorderRadius = 5;
            this.cbbThutu.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbbThutu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbThutu.FocusedColor = System.Drawing.Color.Empty;
            this.cbbThutu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbbThutu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbbThutu.ItemHeight = 30;
            this.cbbThutu.Location = new System.Drawing.Point(250, 60);
            this.cbbThutu.Name = "cbbThutu";
            this.cbbThutu.Size = new System.Drawing.Size(200, 36);
            this.cbbThutu.TabIndex = 1;
            // 
            // cbbSapxep
            // 
            this.cbbSapxep.BackColor = System.Drawing.Color.Transparent;
            this.cbbSapxep.BorderRadius = 5;
            this.cbbSapxep.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbbSapxep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSapxep.FocusedColor = System.Drawing.Color.Empty;
            this.cbbSapxep.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbbSapxep.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbbSapxep.ItemHeight = 30;
            this.cbbSapxep.Location = new System.Drawing.Point(15, 60);
            this.cbbSapxep.Name = "cbbSapxep";
            this.cbbSapxep.Size = new System.Drawing.Size(220, 36);
            this.cbbSapxep.TabIndex = 2;
            // 
            // gbTimKiem
            // 
            this.gbTimKiem.BorderRadius = 10;
            this.gbTimKiem.Controls.Add(this.btnTimkiem);
            this.gbTimKiem.Controls.Add(this.txtTimdanhmuc);
            this.gbTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbTimKiem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.gbTimKiem.Location = new System.Drawing.Point(680, 230);
            this.gbTimKiem.Name = "gbTimKiem";
            this.gbTimKiem.Size = new System.Drawing.Size(580, 120);
            this.gbTimKiem.TabIndex = 1;
            this.gbTimKiem.Text = "TÌM KIẾM";
            // 
            // btnTimkiem
            // 
            this.btnTimkiem.BorderRadius = 5;
            this.btnTimkiem.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnTimkiem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnTimkiem.ForeColor = System.Drawing.Color.White;
            this.btnTimkiem.Location = new System.Drawing.Point(420, 60);
            this.btnTimkiem.Name = "btnTimkiem";
            this.btnTimkiem.Size = new System.Drawing.Size(130, 36);
            this.btnTimkiem.TabIndex = 0;
            this.btnTimkiem.Text = "TÌM KIẾM";
            this.btnTimkiem.Click += new System.EventHandler(this.btnTimkiem_Click);
            // 
            // txtTimdanhmuc
            // 
            this.txtTimdanhmuc.BorderRadius = 5;
            this.txtTimdanhmuc.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTimdanhmuc.DefaultText = "";
            this.txtTimdanhmuc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTimdanhmuc.Location = new System.Drawing.Point(20, 60);
            this.txtTimdanhmuc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTimdanhmuc.Name = "txtTimdanhmuc";
            this.txtTimdanhmuc.PlaceholderText = "Nhập tên danh mục cần tìm...";
            this.txtTimdanhmuc.SelectedText = "";
            this.txtTimdanhmuc.Size = new System.Drawing.Size(380, 36);
            this.txtTimdanhmuc.TabIndex = 1;
            // 
            // gbDanhSach
            // 
            this.gbDanhSach.BorderRadius = 10;
            this.gbDanhSach.Controls.Add(this.dtg);
            this.gbDanhSach.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbDanhSach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.gbDanhSach.Location = new System.Drawing.Point(38, 380);
            this.gbDanhSach.Name = "gbDanhSach";
            this.gbDanhSach.Size = new System.Drawing.Size(1222, 380);
            this.gbDanhSach.TabIndex = 0;
            this.gbDanhSach.Text = "DANH SÁCH CHI TIẾT";
            this.gbDanhSach.Click += new System.EventHandler(this.gbDanhSach_Click);
            // 
            // dtg
            // 
            this.dtg.AllowUserToAddRows = false;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.White;
            this.dtg.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            this.dtg.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtg.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.dtg.ColumnHeadersHeight = 29;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtg.DefaultCellStyle = dataGridViewCellStyle12;
            this.dtg.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dtg.Location = new System.Drawing.Point(15, 60);
            this.dtg.Name = "dtg";
            this.dtg.RowHeadersVisible = false;
            this.dtg.RowHeadersWidth = 51;
            this.dtg.Size = new System.Drawing.Size(1190, 300);
            this.dtg.TabIndex = 0;
            this.dtg.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dtg.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dtg.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dtg.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dtg.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dtg.ThemeStyle.BackColor = System.Drawing.Color.WhiteSmoke;
            this.dtg.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dtg.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dtg.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dtg.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dtg.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dtg.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dtg.ThemeStyle.HeaderStyle.Height = 29;
            this.dtg.ThemeStyle.ReadOnly = false;
            this.dtg.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dtg.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dtg.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dtg.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dtg.ThemeStyle.RowsStyle.Height = 22;
            this.dtg.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dtg.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dtg.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtg_CellClick);
            this.dtg.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtg_CellContentClick);
            // 
            // frmQuanlyDanhmuc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.ClientSize = new System.Drawing.Size(1300, 800);
            this.Controls.Add(this.gbDanhSach);
            this.Controls.Add(this.gbTimKiem);
            this.Controls.Add(this.gbBoLoc);
            this.Controls.Add(this.btnLammoi);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.txtMota);
            this.Controls.Add(this.txtTen);
            this.Controls.Add(this.txtMa);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmQuanlyDanhmuc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Danh Mục";
            this.Load += new System.EventHandler(this.frmQuanlyDanhmuc_Load);
            this.gbBoLoc.ResumeLayout(false);
            this.gbTimKiem.ResumeLayout(false);
            this.gbDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtg)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txtMa;
        private Guna.UI2.WinForms.Guna2TextBox txtTen;
        private Guna.UI2.WinForms.Guna2TextBox txtMota;
        private Guna.UI2.WinForms.Guna2Button btnSua;
        private Guna.UI2.WinForms.Guna2Button btnXoa;
        private Guna.UI2.WinForms.Guna2Button btnThem;
        private Guna.UI2.WinForms.Guna2Button btnLammoi;
        private Guna.UI2.WinForms.Guna2GroupBox gbBoLoc;
        private Guna.UI2.WinForms.Guna2GroupBox gbTimKiem;
        private Guna.UI2.WinForms.Guna2GroupBox gbDanhSach;
        private Guna.UI2.WinForms.Guna2ComboBox cbbThutu;
        private Guna.UI2.WinForms.Guna2ComboBox cbbSapxep;
        private Guna.UI2.WinForms.Guna2Button btnLoc;
        private Guna.UI2.WinForms.Guna2Button btnTimkiem;
        private Guna.UI2.WinForms.Guna2TextBox txtTimdanhmuc;
        private Guna.UI2.WinForms.Guna2DataGridView dtg;
        private Guna.UI2.WinForms.Guna2ShadowForm guna2ShadowForm1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
    }
}