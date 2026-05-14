namespace cnpm_qlkho.GUIAdminQLKho
{
    partial class frmquanlykho
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmquanlykho));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnLogout = new Guna.UI2.WinForms.Guna2Button();
            this.btnTaiKiemKe = new Guna.UI2.WinForms.Guna2Button();
            this.btnXacNhanKiemKe = new Guna.UI2.WinForms.Guna2Button();
            this.bntthongke = new Guna.UI2.WinForms.Guna2Button();
            this.btnloc = new Guna.UI2.WinForms.Guna2Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cb_Nam = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cb_Thang = new Guna.UI2.WinForms.Guna2ComboBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabTonKho = new System.Windows.Forms.TabPage();
            this.dgvTonKho = new System.Windows.Forms.DataGridView();
            this.tabNhapKho = new System.Windows.Forms.TabPage();
            this.dgvNhapKho = new System.Windows.Forms.DataGridView();
            this.tabXuatKho = new System.Windows.Forms.TabPage();
            this.dgvXuatKho = new System.Windows.Forms.DataGridView();
            this.tabKiemKe = new System.Windows.Forms.TabPage();
            this.dgvKiemKe = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabTonKho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).BeginInit();
            this.tabNhapKho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhapKho)).BeginInit();
            this.tabXuatKho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvXuatKho)).BeginInit();
            this.tabKiemKe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKiemKe)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.panelTop.Controls.Add(this.btnLogout);
            this.panelTop.Controls.Add(this.btnTaiKiemKe);
            this.panelTop.Controls.Add(this.btnXacNhanKiemKe);
            this.panelTop.Controls.Add(this.bntthongke);
            this.panelTop.Controls.Add(this.btnloc);
            this.panelTop.Controls.Add(this.label1);
            this.panelTop.Controls.Add(this.cb_Nam);
            this.panelTop.Controls.Add(this.label2);
            this.panelTop.Controls.Add(this.cb_Thang);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1308, 80);
            this.panelTop.TabIndex = 1;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.Transparent;
            this.btnLogout.BorderRadius = 20;
            this.btnLogout.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(120)))), ((int)(((byte)(220)))));
            this.btnLogout.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLogout.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLogout.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLogout.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLogout.FillColor = System.Drawing.Color.Red;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(107)))), ((int)(((byte)(192)))));
            this.btnLogout.Image = ((System.Drawing.Image)(resources.GetObject("btnLogout.Image")));
            this.btnLogout.ImageSize = new System.Drawing.Size(30, 25);
            this.btnLogout.Location = new System.Drawing.Point(1123, 12);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.PressedColor = System.Drawing.Color.Transparent;
            this.btnLogout.ShadowDecoration.BorderRadius = 25;
            this.btnLogout.ShadowDecoration.Color = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnLogout.ShadowDecoration.Depth = 10;
            this.btnLogout.ShadowDecoration.Enabled = true;
            this.btnLogout.Size = new System.Drawing.Size(163, 59);
            this.btnLogout.TabIndex = 23;
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnTaiKiemKe
            // 
            this.btnTaiKiemKe.BorderRadius = 8;
            this.btnTaiKiemKe.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnTaiKiemKe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnTaiKiemKe.ForeColor = System.Drawing.Color.Black;
            this.btnTaiKiemKe.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiKiemKe.Image")));
            this.btnTaiKiemKe.ImageSize = new System.Drawing.Size(30, 25);
            this.btnTaiKiemKe.Location = new System.Drawing.Point(986, 25);
            this.btnTaiKiemKe.Name = "btnTaiKiemKe";
            this.btnTaiKiemKe.Size = new System.Drawing.Size(120, 40);
            this.btnTaiKiemKe.TabIndex = 73;
            this.btnTaiKiemKe.Text = "Kiểm kê";
            this.btnTaiKiemKe.Click += new System.EventHandler(this.btnTaiKiemKe_Click);
            // 
            // btnXacNhanKiemKe
            // 
            this.btnXacNhanKiemKe.BorderRadius = 8;
            this.btnXacNhanKiemKe.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnXacNhanKiemKe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXacNhanKiemKe.ForeColor = System.Drawing.Color.Black;
            this.btnXacNhanKiemKe.Location = new System.Drawing.Point(809, 25);
            this.btnXacNhanKiemKe.Name = "btnXacNhanKiemKe";
            this.btnXacNhanKiemKe.Size = new System.Drawing.Size(160, 40);
            this.btnXacNhanKiemKe.TabIndex = 72;
            this.btnXacNhanKiemKe.Text = "Xác nhận kiểm kê";
            this.btnXacNhanKiemKe.Click += new System.EventHandler(this.btnXacNhanKiemKe_Click);
            // 
            // bntthongke
            // 
            this.bntthongke.BorderRadius = 8;
            this.bntthongke.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.bntthongke.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.bntthongke.ForeColor = System.Drawing.Color.Black;
            this.bntthongke.Image = ((System.Drawing.Image)(resources.GetObject("bntthongke.Image")));
            this.bntthongke.ImageSize = new System.Drawing.Size(25, 20);
            this.bntthongke.Location = new System.Drawing.Point(668, 25);
            this.bntthongke.Name = "bntthongke";
            this.bntthongke.Size = new System.Drawing.Size(120, 40);
            this.bntthongke.TabIndex = 71;
            this.bntthongke.Text = "Thống kê";
            this.bntthongke.Click += new System.EventHandler(this.bntthongke_Click);
            // 
            // btnloc
            // 
            this.btnloc.BorderRadius = 8;
            this.btnloc.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnloc.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnloc.ForeColor = System.Drawing.Color.Black;
            this.btnloc.Image = ((System.Drawing.Image)(resources.GetObject("btnloc.Image")));
            this.btnloc.Location = new System.Drawing.Point(525, 25);
            this.btnloc.Name = "btnloc";
            this.btnloc.Size = new System.Drawing.Size(120, 40);
            this.btnloc.TabIndex = 70;
            this.btnloc.Text = "Lọc";
            this.btnloc.Click += new System.EventHandler(this.btnloc_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Orange;
            this.label1.Location = new System.Drawing.Point(20, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Năm:";
            // 
            // cb_Nam
            // 
            this.cb_Nam.BackColor = System.Drawing.Color.Transparent;
            this.cb_Nam.BorderRadius = 8;
            this.cb_Nam.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cb_Nam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_Nam.FocusedColor = System.Drawing.Color.Empty;
            this.cb_Nam.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cb_Nam.ForeColor = System.Drawing.Color.Orange;
            this.cb_Nam.ItemHeight = 30;
            this.cb_Nam.Location = new System.Drawing.Point(126, 25);
            this.cb_Nam.Name = "cb_Nam";
            this.cb_Nam.Size = new System.Drawing.Size(150, 36);
            this.cb_Nam.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Orange;
            this.label2.Location = new System.Drawing.Point(282, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tháng:";
            // 
            // cb_Thang
            // 
            this.cb_Thang.BackColor = System.Drawing.Color.Transparent;
            this.cb_Thang.BorderRadius = 8;
            this.cb_Thang.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cb_Thang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_Thang.FocusedColor = System.Drawing.Color.Empty;
            this.cb_Thang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cb_Thang.ForeColor = System.Drawing.Color.Orange;
            this.cb_Thang.ItemHeight = 30;
            this.cb_Thang.Location = new System.Drawing.Point(388, 25);
            this.cb_Thang.Name = "cb_Thang";
            this.cb_Thang.Size = new System.Drawing.Size(120, 36);
            this.cb_Thang.TabIndex = 3;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabTonKho);
            this.tabControl1.Controls.Add(this.tabNhapKho);
            this.tabControl1.Controls.Add(this.tabXuatKho);
            this.tabControl1.Controls.Add(this.tabKiemKe);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.tabControl1.Location = new System.Drawing.Point(0, 80);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1308, 697);
            this.tabControl1.TabIndex = 0;
            // 
            // tabTonKho
            // 
            this.tabTonKho.BackColor = System.Drawing.Color.Black;
            this.tabTonKho.Controls.Add(this.dgvTonKho);
            this.tabTonKho.Location = new System.Drawing.Point(4, 37);
            this.tabTonKho.Name = "tabTonKho";
            this.tabTonKho.Size = new System.Drawing.Size(1300, 656);
            this.tabTonKho.TabIndex = 0;
            this.tabTonKho.Text = "📦 Báo cáo tồn kho";
            // 
            // dgvTonKho
            // 
            this.dgvTonKho.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Orange;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            this.dgvTonKho.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTonKho.ColumnHeadersHeight = 40;
            this.dgvTonKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTonKho.EnableHeadersVisualStyles = false;
            this.dgvTonKho.Location = new System.Drawing.Point(0, 0);
            this.dgvTonKho.Name = "dgvTonKho";
            this.dgvTonKho.RowHeadersWidth = 51;
            this.dgvTonKho.Size = new System.Drawing.Size(1300, 656);
            this.dgvTonKho.TabIndex = 0;
            // 
            // tabNhapKho
            // 
            this.tabNhapKho.BackColor = System.Drawing.Color.Black;
            this.tabNhapKho.Controls.Add(this.dgvNhapKho);
            this.tabNhapKho.Location = new System.Drawing.Point(4, 37);
            this.tabNhapKho.Name = "tabNhapKho";
            this.tabNhapKho.Size = new System.Drawing.Size(1300, 656);
            this.tabNhapKho.TabIndex = 1;
            this.tabNhapKho.Text = "📥 Báo cáo nhập kho";
            // 
            // dgvNhapKho
            // 
            this.dgvNhapKho.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Orange;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.dgvNhapKho.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvNhapKho.ColumnHeadersHeight = 40;
            this.dgvNhapKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNhapKho.EnableHeadersVisualStyles = false;
            this.dgvNhapKho.Location = new System.Drawing.Point(0, 0);
            this.dgvNhapKho.Name = "dgvNhapKho";
            this.dgvNhapKho.RowHeadersWidth = 51;
            this.dgvNhapKho.Size = new System.Drawing.Size(1300, 656);
            this.dgvNhapKho.TabIndex = 0;
            // 
            // tabXuatKho
            // 
            this.tabXuatKho.BackColor = System.Drawing.Color.Black;
            this.tabXuatKho.Controls.Add(this.dgvXuatKho);
            this.tabXuatKho.Location = new System.Drawing.Point(4, 37);
            this.tabXuatKho.Name = "tabXuatKho";
            this.tabXuatKho.Size = new System.Drawing.Size(1300, 656);
            this.tabXuatKho.TabIndex = 2;
            this.tabXuatKho.Text = "📤 Báo cáo xuất kho";
            // 
            // dgvXuatKho
            // 
            this.dgvXuatKho.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.Orange;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.dgvXuatKho.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvXuatKho.ColumnHeadersHeight = 40;
            this.dgvXuatKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvXuatKho.EnableHeadersVisualStyles = false;
            this.dgvXuatKho.Location = new System.Drawing.Point(0, 0);
            this.dgvXuatKho.Name = "dgvXuatKho";
            this.dgvXuatKho.RowHeadersWidth = 51;
            this.dgvXuatKho.Size = new System.Drawing.Size(1300, 656);
            this.dgvXuatKho.TabIndex = 0;
            // 
            // tabKiemKe
            // 
            this.tabKiemKe.BackColor = System.Drawing.Color.Black;
            this.tabKiemKe.Controls.Add(this.dgvKiemKe);
            this.tabKiemKe.Location = new System.Drawing.Point(4, 37);
            this.tabKiemKe.Name = "tabKiemKe";
            this.tabKiemKe.Padding = new System.Windows.Forms.Padding(3);
            this.tabKiemKe.Size = new System.Drawing.Size(1300, 656);
            this.tabKiemKe.TabIndex = 3;
            this.tabKiemKe.Text = "🔍 Kiểm kê kho";
            // 
            // dgvKiemKe
            // 
            this.dgvKiemKe.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.Orange;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.dgvKiemKe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvKiemKe.ColumnHeadersHeight = 40;
            this.dgvKiemKe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKiemKe.EnableHeadersVisualStyles = false;
            this.dgvKiemKe.Location = new System.Drawing.Point(3, 3);
            this.dgvKiemKe.Name = "dgvKiemKe";
            this.dgvKiemKe.RowHeadersWidth = 51;
            this.dgvKiemKe.Size = new System.Drawing.Size(1294, 650);
            this.dgvKiemKe.TabIndex = 0;
            this.dgvKiemKe.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKiemKe_CellEndEdit);
            // 
            // frmquanlykho
            // 
            this.ClientSize = new System.Drawing.Size(1308, 777);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panelTop);
            this.Name = "frmquanlykho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BÁO CÁO QUẢN LÝ KHO";
            this.Load += new System.EventHandler(this.frmquanlykho_Load);
            this.panelTop.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabTonKho.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).EndInit();
            this.tabNhapKho.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhapKho)).EndInit();
            this.tabXuatKho.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvXuatKho)).EndInit();
            this.tabKiemKe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKiemKe)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2ComboBox cb_Nam;
        private Guna.UI2.WinForms.Guna2ComboBox cb_Thang;

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabTonKho;
        private System.Windows.Forms.TabPage tabNhapKho;
        private System.Windows.Forms.TabPage tabXuatKho;
        private System.Windows.Forms.TabPage tabKiemKe;

        private System.Windows.Forms.DataGridView dgvTonKho;
        private System.Windows.Forms.DataGridView dgvNhapKho;
        private System.Windows.Forms.DataGridView dgvXuatKho;
        private System.Windows.Forms.DataGridView dgvKiemKe;
        private Guna.UI2.WinForms.Guna2Button btnloc;
        private Guna.UI2.WinForms.Guna2Button bntthongke;
        private Guna.UI2.WinForms.Guna2Button btnXacNhanKiemKe;
        private Guna.UI2.WinForms.Guna2Button btnTaiKiemKe;
        private Guna.UI2.WinForms.Guna2Button btnLogout;
    }
}