namespace cnpm_qlkho.GUI
{
    partial class quenmk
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

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(quenmk));
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.pic_hien = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txttk = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pic_an = new System.Windows.Forms.PictureBox();
            this.btnxacnhan = new Guna.UI2.WinForms.Guna2Button();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtmk = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtnewmk = new Guna.UI2.WinForms.Guna2TextBox();
            this.gunadangki = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_hien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_an)).BeginInit();
            this.gunadangki.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BackColor = System.Drawing.Color.Silver;
            this.guna2Panel2.BorderRadius = 30;
            this.guna2Panel2.Controls.Add(this.pic_hien);
            this.guna2Panel2.Controls.Add(this.label1);
            this.guna2Panel2.Controls.Add(this.txttk);
            this.guna2Panel2.Controls.Add(this.lblTitle);
            this.guna2Panel2.Controls.Add(this.pic_an);
            this.guna2Panel2.Controls.Add(this.btnxacnhan);
            this.guna2Panel2.Controls.Add(this.lblPassword);
            this.guna2Panel2.Controls.Add(this.txtmk);
            this.guna2Panel2.Controls.Add(this.lblConfirmPassword);
            this.guna2Panel2.Controls.Add(this.txtnewmk);
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel2.FillColor = System.Drawing.Color.Silver;
            this.guna2Panel2.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(539, 411);
            this.guna2Panel2.TabIndex = 133;
            // 
            // pic_hien
            // 
            this.pic_hien.BackColor = System.Drawing.Color.Transparent;
            this.pic_hien.Image = ((System.Drawing.Image)(resources.GetObject("pic_hien.Image")));
            this.pic_hien.Location = new System.Drawing.Point(456, 228);
            this.pic_hien.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pic_hien.Name = "pic_hien";
            this.pic_hien.Size = new System.Drawing.Size(48, 45);
            this.pic_hien.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic_hien.TabIndex = 136;
            this.pic_hien.TabStop = false;
            this.pic_hien.Click += new System.EventHandler(this.pic_hien_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.label1.Location = new System.Drawing.Point(14, 110);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 23);
            this.label1.TabIndex = 135;
            this.label1.Text = "Tên đăng nhập:";
            // 
            // txttk
            // 
            this.txttk.BackColor = System.Drawing.Color.Transparent;
            this.txttk.BorderColor = System.Drawing.Color.Black;
            this.txttk.BorderRadius = 10;
            this.txttk.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txttk.DefaultText = "";
            this.txttk.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txttk.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txttk.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txttk.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txttk.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txttk.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txttk.ForeColor = System.Drawing.Color.Black;
            this.txttk.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txttk.IconLeftSize = new System.Drawing.Size(25, 25);
            this.txttk.IconRightSize = new System.Drawing.Size(28, 28);
            this.txttk.Location = new System.Drawing.Point(180, 101);
            this.txttk.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txttk.Name = "txttk";
            this.txttk.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txttk.PlaceholderText = "Nhập tên đăng nhập";
            this.txttk.SelectedText = "";
            this.txttk.Size = new System.Drawing.Size(270, 42);
            this.txttk.TabIndex = 134;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblTitle.Location = new System.Drawing.Point(120, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(295, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Quên Mật Khẩu";
            // 
            // pic_an
            // 
            this.pic_an.BackColor = System.Drawing.Color.Transparent;
            this.pic_an.Image = ((System.Drawing.Image)(resources.GetObject("pic_an.Image")));
            this.pic_an.Location = new System.Drawing.Point(456, 228);
            this.pic_an.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pic_an.Name = "pic_an";
            this.pic_an.Size = new System.Drawing.Size(48, 45);
            this.pic_an.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic_an.TabIndex = 131;
            this.pic_an.TabStop = false;
            this.pic_an.Click += new System.EventHandler(this.pic_an_Click);
            // 
            // btnxacnhan
            // 
            this.btnxacnhan.BorderRadius = 10;
            this.btnxacnhan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnxacnhan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnxacnhan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnxacnhan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnxacnhan.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnxacnhan.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnxacnhan.ForeColor = System.Drawing.Color.Black;
            this.btnxacnhan.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(160)))), ((int)(((byte)(165)))));
            this.btnxacnhan.Image = ((System.Drawing.Image)(resources.GetObject("btnxacnhan.Image")));
            this.btnxacnhan.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnxacnhan.ImageSize = new System.Drawing.Size(30, 25);
            this.btnxacnhan.Location = new System.Drawing.Point(180, 318);
            this.btnxacnhan.Name = "btnxacnhan";
            this.btnxacnhan.Size = new System.Drawing.Size(194, 63);
            this.btnxacnhan.TabIndex = 125;
            this.btnxacnhan.Text = "Xác Nhận";
            this.btnxacnhan.Click += new System.EventHandler(this.btnxacnhan_Click);
            // 
            // lblPassword
            // 
            this.lblPassword.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.lblPassword.Location = new System.Drawing.Point(14, 175);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(125, 23);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Mật khẩu:";
            // 
            // txtmk
            // 
            this.txtmk.AcceptsReturn = true;
            this.txtmk.BackColor = System.Drawing.Color.Transparent;
            this.txtmk.BorderColor = System.Drawing.Color.Black;
            this.txtmk.BorderRadius = 10;
            this.txtmk.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtmk.DefaultText = "";
            this.txtmk.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtmk.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtmk.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtmk.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtmk.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtmk.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtmk.ForeColor = System.Drawing.Color.Black;
            this.txtmk.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtmk.IconLeftSize = new System.Drawing.Size(25, 25);
            this.txtmk.Location = new System.Drawing.Point(180, 166);
            this.txtmk.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtmk.Name = "txtmk";
            this.txtmk.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtmk.PlaceholderText = "Nhập mật khẩu";
            this.txtmk.SelectedText = "";
            this.txtmk.Size = new System.Drawing.Size(270, 41);
            this.txtmk.TabIndex = 122;
            this.txtmk.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.lblConfirmPassword.Location = new System.Drawing.Point(14, 237);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(163, 23);
            this.lblConfirmPassword.TabIndex = 5;
            this.lblConfirmPassword.Text = "Nhập lại mật khẩu mới :";
            // 
            // txtnewmk
            // 
            this.txtnewmk.AcceptsReturn = true;
            this.txtnewmk.BackColor = System.Drawing.Color.Transparent;
            this.txtnewmk.BorderColor = System.Drawing.Color.Black;
            this.txtnewmk.BorderRadius = 10;
            this.txtnewmk.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtnewmk.DefaultText = "";
            this.txtnewmk.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtnewmk.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtnewmk.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtnewmk.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtnewmk.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtnewmk.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtnewmk.ForeColor = System.Drawing.Color.Black;
            this.txtnewmk.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtnewmk.IconLeftSize = new System.Drawing.Size(25, 25);
            this.txtnewmk.Location = new System.Drawing.Point(180, 228);
            this.txtnewmk.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtnewmk.Name = "txtnewmk";
            this.txtnewmk.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtnewmk.PlaceholderText = "Nhập lại mật khẩu";
            this.txtnewmk.SelectedText = "";
            this.txtnewmk.Size = new System.Drawing.Size(270, 41);
            this.txtnewmk.TabIndex = 123;
            this.txtnewmk.UseSystemPasswordChar = true;
            // 
            // gunadangki
            // 
            this.gunadangki.BackColor = System.Drawing.Color.Transparent;
            this.gunadangki.BorderRadius = 30;
            this.gunadangki.Controls.Add(this.guna2Panel2);
            this.gunadangki.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gunadangki.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gunadangki.Location = new System.Drawing.Point(0, 0);
            this.gunadangki.Name = "gunadangki";
            this.gunadangki.Size = new System.Drawing.Size(539, 411);
            this.gunadangki.TabIndex = 133;
            this.gunadangki.UseTransparentBackground = true;
            // 
            // quenmk
            // 
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(539, 411);
            this.Controls.Add(this.gunadangki);
            this.Name = "quenmk";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quên Mật Khẩu";
            this.Load += new System.EventHandler(this.quenmk_Load);
            this.guna2Panel2.ResumeLayout(false);
            this.guna2Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_hien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_an)).EndInit();
            this.gunadangki.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pic_an;
        private Guna.UI2.WinForms.Guna2Button btnxacnhan;
        private System.Windows.Forms.Label lblPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtmk;
        private System.Windows.Forms.Label lblConfirmPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtnewmk;
        private Guna.UI2.WinForms.Guna2Panel gunadangki;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txttk;
        private System.Windows.Forms.PictureBox pic_hien;
    }
}