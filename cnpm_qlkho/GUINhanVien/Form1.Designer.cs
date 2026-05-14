namespace timkiem
{
    partial class Form1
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelTop = new System.Windows.Forms.Panel();
            this.groupBoxHangHoa = new System.Windows.Forms.GroupBox();
            this.cmbLocTonKho = new System.Windows.Forms.ComboBox();
            this.lblTonKho = new System.Windows.Forms.Label();
            this.cmbLocDanhMuc = new System.Windows.Forms.ComboBox();
            this.lblDanhMuc = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.groupBoxGiaoDich = new System.Windows.Forms.GroupBox();
            this.cmbLoaiGiaoDich = new System.Windows.Forms.ComboBox();
            this.lblLoaiGD = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.dgvTonKho = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            this.groupBoxHangHoa.SuspendLayout();
            this.groupBoxGiaoDich.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).BeginInit();
            this.SuspendLayout();
            

            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.panelTop.Controls.Add(this.groupBoxHangHoa);
            this.panelTop.Controls.Add(this.groupBoxGiaoDich);
            this.panelTop.Controls.Add(this.btnLamMoi);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(950, 150);
            this.panelTop.TabIndex = 0;
            

            this.groupBoxHangHoa.Controls.Add(this.cmbLocTonKho);
            this.groupBoxHangHoa.Controls.Add(this.lblTonKho);
            this.groupBoxHangHoa.Controls.Add(this.cmbLocDanhMuc);
            this.groupBoxHangHoa.Controls.Add(this.lblDanhMuc);
            this.groupBoxHangHoa.Controls.Add(this.txtTimKiem);
            this.groupBoxHangHoa.Controls.Add(this.lblTimKiem);
            this.groupBoxHangHoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxHangHoa.ForeColor = System.Drawing.Color.DarkOrange;
            this.groupBoxHangHoa.Location = new System.Drawing.Point(10, 10);
            this.groupBoxHangHoa.Name = "groupBoxHangHoa";
            this.groupBoxHangHoa.Size = new System.Drawing.Size(800, 60);
            this.groupBoxHangHoa.TabIndex = 0;
            this.groupBoxHangHoa.TabStop = false;
            this.groupBoxHangHoa.Text = "1. CHỨC NĂNG TÌM KIẾM MẶT HÀNG && TỒN KHO";
            

            this.cmbLocTonKho.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.cmbLocTonKho.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLocTonKho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbLocTonKho.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbLocTonKho.ForeColor = System.Drawing.Color.White;
            this.cmbLocTonKho.FormattingEnabled = true;
            this.cmbLocTonKho.Location = new System.Drawing.Point(640, 24);
            this.cmbLocTonKho.Name = "cmbLocTonKho";
            this.cmbLocTonKho.Size = new System.Drawing.Size(145, 28);
            this.cmbLocTonKho.TabIndex = 5;
            
            
            this.lblTonKho.AutoSize = true;
            this.lblTonKho.ForeColor = System.Drawing.Color.White;
            this.lblTonKho.Location = new System.Drawing.Point(565, 27);
            this.lblTonKho.Name = "lblTonKho";
            this.lblTonKho.Size = new System.Drawing.Size(70, 20);
            this.lblTonKho.TabIndex = 4;
            this.lblTonKho.Text = "Tồn kho:";
            

            this.cmbLocDanhMuc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.cmbLocDanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLocDanhMuc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbLocDanhMuc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbLocDanhMuc.ForeColor = System.Drawing.Color.White;
            this.cmbLocDanhMuc.FormattingEnabled = true;
            this.cmbLocDanhMuc.Location = new System.Drawing.Point(385, 24);
            this.cmbLocDanhMuc.Name = "cmbLocDanhMuc";
            this.cmbLocDanhMuc.Size = new System.Drawing.Size(160, 28);
            this.cmbLocDanhMuc.TabIndex = 3;
            

            this.lblDanhMuc.AutoSize = true;
            this.lblDanhMuc.ForeColor = System.Drawing.Color.White;
            this.lblDanhMuc.Location = new System.Drawing.Point(295, 27);
            this.lblDanhMuc.Name = "lblDanhMuc";
            this.lblDanhMuc.Size = new System.Drawing.Size(84, 20);
            this.lblDanhMuc.TabIndex = 2;
            this.lblDanhMuc.Text = "Danh mục:";
            

            this.txtTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimKiem.ForeColor = System.Drawing.Color.White;
            this.txtTimKiem.Location = new System.Drawing.Point(90, 24);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(180, 27);
            this.txtTimKiem.TabIndex = 1;
            

            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.ForeColor = System.Drawing.Color.White;
            this.lblTimKiem.Location = new System.Drawing.Point(15, 27);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(70, 20);
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Từ khóa:";
            

            this.groupBoxGiaoDich.Controls.Add(this.cmbLoaiGiaoDich);
            this.groupBoxGiaoDich.Controls.Add(this.lblLoaiGD);
            this.groupBoxGiaoDich.Controls.Add(this.dtpDenNgay);
            this.groupBoxGiaoDich.Controls.Add(this.lblDenNgay);
            this.groupBoxGiaoDich.Controls.Add(this.dtpTuNgay);
            this.groupBoxGiaoDich.Controls.Add(this.lblTuNgay);
            this.groupBoxGiaoDich.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxGiaoDich.ForeColor = System.Drawing.Color.DarkOrange;
            this.groupBoxGiaoDich.Location = new System.Drawing.Point(10, 80);
            this.groupBoxGiaoDich.Name = "groupBoxGiaoDich";
            this.groupBoxGiaoDich.Size = new System.Drawing.Size(800, 60);
            this.groupBoxGiaoDich.TabIndex = 1;
            this.groupBoxGiaoDich.TabStop = false;
            this.groupBoxGiaoDich.Text = "2. CHỨC NĂNG TÌM KIẾM GIAO DỊCH (NHẬP / XUẤT)";
            
            
            this.cmbLoaiGiaoDich.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.cmbLoaiGiaoDich.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoaiGiaoDich.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbLoaiGiaoDich.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbLoaiGiaoDich.ForeColor = System.Drawing.Color.White;
            this.cmbLoaiGiaoDich.FormattingEnabled = true;
            this.cmbLoaiGiaoDich.Location = new System.Drawing.Point(640, 25);
            this.cmbLoaiGiaoDich.Name = "cmbLoaiGiaoDich";
            this.cmbLoaiGiaoDich.Size = new System.Drawing.Size(145, 28);
            this.cmbLoaiGiaoDich.TabIndex = 5;
            

            this.lblLoaiGD.AutoSize = true;
            this.lblLoaiGD.ForeColor = System.Drawing.Color.White;
            this.lblLoaiGD.Location = new System.Drawing.Point(565, 28);
            this.lblLoaiGD.Name = "lblLoaiGD";
            this.lblLoaiGD.Size = new System.Drawing.Size(68, 20);
            this.lblLoaiGD.TabIndex = 4;
            this.lblLoaiGD.Text = "Loại GD:";
            
            
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(385, 25);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(160, 27);
            this.dtpDenNgay.TabIndex = 3;
            
            
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.ForeColor = System.Drawing.Color.White;
            this.lblDenNgay.Location = new System.Drawing.Point(295, 28);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(79, 20);
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "Đến ngày:";
            

            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(90, 25);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(180, 27);
            this.dtpTuNgay.TabIndex = 1;
            

            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.ForeColor = System.Drawing.Color.White;
            this.lblTuNgay.Location = new System.Drawing.Point(15, 28);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(70, 20);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày:";
            

            this.btnLamMoi.BackColor = System.Drawing.Color.DarkOrange;
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(820, 18);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(110, 122);
            this.btnLamMoi.TabIndex = 2;
            this.btnLamMoi.Text = "LÀM MỚI\r\nBỘ LỌC";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            

            this.dgvTonKho.AllowUserToAddRows = false;
            this.dgvTonKho.AllowUserToDeleteRows = false;
            this.dgvTonKho.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTonKho.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.dgvTonKho.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.DarkOrange;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DarkOrange;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTonKho.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTonKho.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(100)))), ((int)(((byte)(20)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTonKho.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTonKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTonKho.EnableHeadersVisualStyles = false;
            this.dgvTonKho.GridColor = System.Drawing.Color.DimGray;
            this.dgvTonKho.Location = new System.Drawing.Point(0, 150);
            this.dgvTonKho.MultiSelect = false;
            this.dgvTonKho.Name = "dgvTonKho";
            this.dgvTonKho.ReadOnly = true;
            this.dgvTonKho.RowHeadersWidth = 51;
            this.dgvTonKho.RowTemplate.Height = 24;
            this.dgvTonKho.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTonKho.Size = new System.Drawing.Size(950, 400);
            this.dgvTonKho.TabIndex = 1;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(950, 550);
            this.Controls.Add(this.dgvTonKho);
            this.Controls.Add(this.panelTop);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Tìm Kiếm Đa Điều Kiện";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelTop.ResumeLayout(false);
            this.groupBoxHangHoa.ResumeLayout(false);
            this.groupBoxHangHoa.PerformLayout();
            this.groupBoxGiaoDich.ResumeLayout(false);
            this.groupBoxGiaoDich.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.GroupBox groupBoxHangHoa;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblDanhMuc;
        private System.Windows.Forms.ComboBox cmbLocDanhMuc;
        private System.Windows.Forms.Label lblTonKho;
        private System.Windows.Forms.ComboBox cmbLocTonKho;
        private System.Windows.Forms.GroupBox groupBoxGiaoDich;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblLoaiGD;
        private System.Windows.Forms.ComboBox cmbLoaiGiaoDich;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.DataGridView dgvTonKho;
    }
}