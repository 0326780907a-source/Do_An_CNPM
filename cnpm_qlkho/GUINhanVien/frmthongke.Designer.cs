using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace qlkhothongke
{
    partial class frmthongke
    {
        private System.ComponentModel.IContainer components = null;

        private Guna2Button btnThongKe;
        private Label label1;
        private Guna2ComboBox cbThongKe;
        private Label label2;
        private Guna2DateTimePicker dtpTuNgay;
        private Guna2DateTimePicker dtpDenNgay;
        private Guna2DataGridView dgvThongKe;

        // ===== CARD PANEL =====
        private Guna2Panel pnlNhap;
        private Guna2Panel pnlXuat;
        private Guna2Panel pnlTon;

        private Label lblTitleNhap;
        private Label lblTitleXuat;
        private Label lblTitleTon;

        private Label lblTongNhap;
        private Label lblTongXuat;
        private Label lblTonKho;

        private Guna2Panel panel1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnThongKe = new Guna.UI2.WinForms.Guna2Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cbThongKe = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpTuNgay = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.dtpDenNgay = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.dgvThongKe = new Guna.UI2.WinForms.Guna2DataGridView();
            this.pnlNhap = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTitleNhap = new System.Windows.Forms.Label();
            this.lblTongNhap = new System.Windows.Forms.Label();
            this.pnlXuat = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTitleXuat = new System.Windows.Forms.Label();
            this.lblTongXuat = new System.Windows.Forms.Label();
            this.pnlTon = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTitleTon = new System.Windows.Forms.Label();
            this.lblTonKho = new System.Windows.Forms.Label();
            this.panel1 = new Guna.UI2.WinForms.Guna2Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKe)).BeginInit();
            this.pnlNhap.SuspendLayout();
            this.pnlXuat.SuspendLayout();
            this.pnlTon.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnThongKe
            // 
            this.btnThongKe.BorderRadius = 10;
            this.btnThongKe.FillColor = System.Drawing.Color.OrangeRed;
            this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnThongKe.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.Location = new System.Drawing.Point(812, 61);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(160, 45);
            this.btnThongKe.TabIndex = 5;
            this.btnThongKe.Text = "THỐNG KÊ";
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(380, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(332, 46);
            this.label1.TabIndex = 0;
            this.label1.Text = "📊 THỐNG KÊ KHO";
            // 
            // cbThongKe
            // 
            this.cbThongKe.BackColor = System.Drawing.Color.Transparent;
            this.cbThongKe.BorderRadius = 8;
            this.cbThongKe.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbThongKe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbThongKe.FocusedColor = System.Drawing.Color.Empty;
            this.cbThongKe.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbThongKe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbThongKe.ItemHeight = 30;
            this.cbThongKe.Location = new System.Drawing.Point(40, 61);
            this.cbThongKe.Name = "cbThongKe";
            this.cbThongKe.Size = new System.Drawing.Size(220, 36);
            this.cbThongKe.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(40, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(139, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Loại thống kê";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.BorderRadius = 8;
            this.dtpTuNgay.Checked = true;
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpTuNgay.Location = new System.Drawing.Point(295, 61);
            this.dtpTuNgay.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpTuNgay.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(232, 36);
            this.dtpTuNgay.TabIndex = 3;
            this.dtpTuNgay.Value = new System.DateTime(2026, 5, 6, 9, 26, 36, 647);
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.BorderRadius = 8;
            this.dtpDenNgay.Checked = true;
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpDenNgay.Location = new System.Drawing.Point(559, 61);
            this.dtpDenNgay.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpDenNgay.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(234, 36);
            this.dtpDenNgay.TabIndex = 4;
            this.dtpDenNgay.Value = new System.DateTime(2026, 5, 6, 9, 26, 36, 665);
            // 
            // dgvThongKe
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvThongKe.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvThongKe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvThongKe.ColumnHeadersHeight = 29;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvThongKe.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvThongKe.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvThongKe.Location = new System.Drawing.Point(40, 120);
            this.dgvThongKe.Name = "dgvThongKe";
            this.dgvThongKe.ReadOnly = true;
            this.dgvThongKe.RowHeadersVisible = false;
            this.dgvThongKe.RowHeadersWidth = 51;
            this.dgvThongKe.Size = new System.Drawing.Size(1080, 300);
            this.dgvThongKe.TabIndex = 6;
            this.dgvThongKe.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvThongKe.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvThongKe.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvThongKe.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvThongKe.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvThongKe.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvThongKe.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvThongKe.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.DodgerBlue;
            this.dgvThongKe.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvThongKe.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvThongKe.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvThongKe.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvThongKe.ThemeStyle.HeaderStyle.Height = 29;
            this.dgvThongKe.ThemeStyle.ReadOnly = true;
            this.dgvThongKe.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvThongKe.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvThongKe.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvThongKe.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvThongKe.ThemeStyle.RowsStyle.Height = 22;
            this.dgvThongKe.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvThongKe.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // pnlNhap
            // 
            this.pnlNhap.BorderRadius = 15;
            this.pnlNhap.Controls.Add(this.lblTitleNhap);
            this.pnlNhap.Controls.Add(this.lblTongNhap);
            this.pnlNhap.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.pnlNhap.Location = new System.Drawing.Point(60, 450);
            this.pnlNhap.Name = "pnlNhap";
            this.pnlNhap.Size = new System.Drawing.Size(300, 100);
            this.pnlNhap.TabIndex = 7;
            // 
            // lblTitleNhap
            // 
            this.lblTitleNhap.BackColor = System.Drawing.Color.Transparent;
            this.lblTitleNhap.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitleNhap.Location = new System.Drawing.Point(20, 31);
            this.lblTitleNhap.Name = "lblTitleNhap";
            this.lblTitleNhap.Size = new System.Drawing.Size(141, 42);
            this.lblTitleNhap.TabIndex = 0;
            this.lblTitleNhap.Text = "TỔNG NHẬP";
            // 
            // lblTongNhap
            // 
            this.lblTongNhap.BackColor = System.Drawing.Color.Transparent;
            this.lblTongNhap.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTongNhap.ForeColor = System.Drawing.Color.Black;
            this.lblTongNhap.Location = new System.Drawing.Point(157, 23);
            this.lblTongNhap.Name = "lblTongNhap";
            this.lblTongNhap.Size = new System.Drawing.Size(100, 45);
            this.lblTongNhap.TabIndex = 1;
            this.lblTongNhap.Text = "0";
            // 
            // pnlXuat
            // 
            this.pnlXuat.BorderRadius = 15;
            this.pnlXuat.Controls.Add(this.lblTitleXuat);
            this.pnlXuat.Controls.Add(this.lblTongXuat);
            this.pnlXuat.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.pnlXuat.Location = new System.Drawing.Point(420, 450);
            this.pnlXuat.Name = "pnlXuat";
            this.pnlXuat.Size = new System.Drawing.Size(300, 100);
            this.pnlXuat.TabIndex = 8;
            // 
            // lblTitleXuat
            // 
            this.lblTitleXuat.BackColor = System.Drawing.Color.Transparent;
            this.lblTitleXuat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitleXuat.Location = new System.Drawing.Point(18, 31);
            this.lblTitleXuat.Name = "lblTitleXuat";
            this.lblTitleXuat.Size = new System.Drawing.Size(129, 36);
            this.lblTitleXuat.TabIndex = 0;
            this.lblTitleXuat.Text = "TỔNG XUẤT";
            // 
            // lblTongXuat
            // 
            this.lblTongXuat.BackColor = System.Drawing.Color.Transparent;
            this.lblTongXuat.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTongXuat.ForeColor = System.Drawing.Color.Black;
            this.lblTongXuat.Location = new System.Drawing.Point(153, 23);
            this.lblTongXuat.Name = "lblTongXuat";
            this.lblTongXuat.Size = new System.Drawing.Size(100, 45);
            this.lblTongXuat.TabIndex = 1;
            this.lblTongXuat.Text = "0";
            // 
            // pnlTon
            // 
            this.pnlTon.BorderRadius = 15;
            this.pnlTon.Controls.Add(this.lblTitleTon);
            this.pnlTon.Controls.Add(this.lblTonKho);
            this.pnlTon.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.pnlTon.Location = new System.Drawing.Point(780, 450);
            this.pnlTon.Name = "pnlTon";
            this.pnlTon.Size = new System.Drawing.Size(300, 100);
            this.pnlTon.TabIndex = 9;
            // 
            // lblTitleTon
            // 
            this.lblTitleTon.BackColor = System.Drawing.Color.Transparent;
            this.lblTitleTon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitleTon.Location = new System.Drawing.Point(27, 31);
            this.lblTitleTon.Name = "lblTitleTon";
            this.lblTitleTon.Size = new System.Drawing.Size(117, 36);
            this.lblTitleTon.TabIndex = 0;
            this.lblTitleTon.Text = "TỒN KHO";
            // 
            // lblTonKho
            // 
            this.lblTonKho.BackColor = System.Drawing.Color.Transparent;
            this.lblTonKho.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTonKho.ForeColor = System.Drawing.Color.Black;
            this.lblTonKho.Location = new System.Drawing.Point(150, 23);
            this.lblTonKho.Name = "lblTonKho";
            this.lblTonKho.Size = new System.Drawing.Size(100, 45);
            this.lblTonKho.TabIndex = 1;
            this.lblTonKho.Text = "0";
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 100);
            this.panel1.TabIndex = 0;
            // 
            // frmthongke
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.ClientSize = new System.Drawing.Size(1200, 600);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbThongKe);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpTuNgay);
            this.Controls.Add(this.dtpDenNgay);
            this.Controls.Add(this.btnThongKe);
            this.Controls.Add(this.dgvThongKe);
            this.Controls.Add(this.pnlNhap);
            this.Controls.Add(this.pnlXuat);
            this.Controls.Add(this.pnlTon);
            this.Name = "frmthongke";
            this.Text = "Thống kê";
            this.Load += new System.EventHandler(this.frmthongke_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKe)).EndInit();
            this.pnlNhap.ResumeLayout(false);
            this.pnlXuat.ResumeLayout(false);
            this.pnlTon.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}