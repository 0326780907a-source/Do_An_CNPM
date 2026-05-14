namespace cnpm_qlkho.GUI
{
    partial class dangki
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.Label lblEmail;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dangki));
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtmk = new Guna.UI2.WinForms.Guna2TextBox();
            this.tknhaplaimk = new Guna.UI2.WinForms.Guna2TextBox();
            this.btndangki = new Guna.UI2.WinForms.Guna2Button();
            this.pic_an = new System.Windows.Forms.PictureBox();
            this.gunadangki = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.tkemail = new Guna.UI2.WinForms.Guna2TextBox();
            this.pic_hien = new System.Windows.Forms.PictureBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txttk = new Guna.UI2.WinForms.Guna2TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pic_an)).BeginInit();
            this.gunadangki.SuspendLayout();
            this.guna2Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_hien)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblTitle.Location = new System.Drawing.Point(35, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(450, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ĐĂNG KÝ TÀI KHOẢN";
            // 
            // lblPassword
            // 
            this.lblPassword.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.lblPassword.Location = new System.Drawing.Point(6, 148);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(125, 23);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Mật khẩu:";
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.lblConfirmPassword.Location = new System.Drawing.Point(6, 210);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(163, 23);
            this.lblConfirmPassword.TabIndex = 5;
            this.lblConfirmPassword.Text = "Nhập lại mật khẩu:";
            // 
            // lblEmail
            // 
            this.lblEmail.Font = new System.Drawing.Font("Times New Roman", 12F);
            this.lblEmail.Location = new System.Drawing.Point(6, 274);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(100, 23);
            this.lblEmail.TabIndex = 7;
            this.lblEmail.Text = "Email:";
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
            this.txtmk.Location = new System.Drawing.Point(174, 135);
            this.txtmk.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtmk.Name = "txtmk";
            this.txtmk.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtmk.PlaceholderText = "Nhập mật khẩu";
            this.txtmk.SelectedText = "";
            this.txtmk.Size = new System.Drawing.Size(282, 41);
            this.txtmk.TabIndex = 122;
            this.txtmk.UseSystemPasswordChar = true;
            // 
            // tknhaplaimk
            // 
            this.tknhaplaimk.AcceptsReturn = true;
            this.tknhaplaimk.BackColor = System.Drawing.Color.Transparent;
            this.tknhaplaimk.BorderColor = System.Drawing.Color.Black;
            this.tknhaplaimk.BorderRadius = 10;
            this.tknhaplaimk.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tknhaplaimk.DefaultText = "";
            this.tknhaplaimk.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tknhaplaimk.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tknhaplaimk.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tknhaplaimk.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tknhaplaimk.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tknhaplaimk.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.tknhaplaimk.ForeColor = System.Drawing.Color.Black;
            this.tknhaplaimk.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tknhaplaimk.IconLeftSize = new System.Drawing.Size(25, 25);
            this.tknhaplaimk.Location = new System.Drawing.Point(172, 201);
            this.tknhaplaimk.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tknhaplaimk.Name = "tknhaplaimk";
            this.tknhaplaimk.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.tknhaplaimk.PlaceholderText = "Nhập lại mật khẩu";
            this.tknhaplaimk.SelectedText = "";
            this.tknhaplaimk.Size = new System.Drawing.Size(282, 41);
            this.tknhaplaimk.TabIndex = 123;
            this.tknhaplaimk.UseSystemPasswordChar = true;
            // 
            // btndangki
            // 
            this.btndangki.BorderRadius = 10;
            this.btndangki.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btndangki.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btndangki.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btndangki.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btndangki.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btndangki.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btndangki.ForeColor = System.Drawing.Color.Black;
            this.btndangki.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(160)))), ((int)(((byte)(165)))));
            this.btndangki.Image = ((System.Drawing.Image)(resources.GetObject("btndangki.Image")));
            this.btndangki.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btndangki.ImageSize = new System.Drawing.Size(45, 40);
            this.btndangki.Location = new System.Drawing.Point(180, 337);
            this.btndangki.Name = "btndangki";
            this.btndangki.Size = new System.Drawing.Size(194, 63);
            this.btndangki.TabIndex = 125;
            this.btndangki.Text = "Đăng kí";
            this.btndangki.Click += new System.EventHandler(this.btnDangKy_Click);
            // 
            // pic_an
            // 
            this.pic_an.BackColor = System.Drawing.Color.Transparent;
            this.pic_an.Image = ((System.Drawing.Image)(resources.GetObject("pic_an.Image")));
            this.pic_an.Location = new System.Drawing.Point(462, 197);
            this.pic_an.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pic_an.Name = "pic_an";
            this.pic_an.Size = new System.Drawing.Size(48, 45);
            this.pic_an.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic_an.TabIndex = 131;
            this.pic_an.TabStop = false;
            this.pic_an.Click += new System.EventHandler(this.pic_an_Click);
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
            this.gunadangki.Size = new System.Drawing.Size(544, 420);
            this.gunadangki.TabIndex = 132;
            this.gunadangki.UseTransparentBackground = true;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BackColor = System.Drawing.Color.Silver;
            this.guna2Panel2.BorderRadius = 30;
            this.guna2Panel2.Controls.Add(this.tkemail);
            this.guna2Panel2.Controls.Add(this.pic_hien);
            this.guna2Panel2.Controls.Add(this.lblUsername);
            this.guna2Panel2.Controls.Add(this.lblTitle);
            this.guna2Panel2.Controls.Add(this.pic_an);
            this.guna2Panel2.Controls.Add(this.txttk);
            this.guna2Panel2.Controls.Add(this.btndangki);
            this.guna2Panel2.Controls.Add(this.lblPassword);
            this.guna2Panel2.Controls.Add(this.txtmk);
            this.guna2Panel2.Controls.Add(this.lblEmail);
            this.guna2Panel2.Controls.Add(this.lblConfirmPassword);
            this.guna2Panel2.Controls.Add(this.tknhaplaimk);
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel2.FillColor = System.Drawing.Color.Silver;
            this.guna2Panel2.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(544, 420);
            this.guna2Panel2.TabIndex = 133;
            // 
            // tkemail
            // 
            this.tkemail.BackColor = System.Drawing.Color.Transparent;
            this.tkemail.BorderColor = System.Drawing.Color.Black;
            this.tkemail.BorderRadius = 10;
            this.tkemail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tkemail.DefaultText = "";
            this.tkemail.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tkemail.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tkemail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tkemail.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tkemail.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tkemail.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.tkemail.ForeColor = System.Drawing.Color.Black;
            this.tkemail.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tkemail.IconLeftSize = new System.Drawing.Size(25, 25);
            this.tkemail.IconRightSize = new System.Drawing.Size(28, 28);
            this.tkemail.Location = new System.Drawing.Point(172, 264);
            this.tkemail.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tkemail.Name = "tkemail";
            this.tkemail.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.tkemail.PlaceholderText = "Nhập email";
            this.tkemail.SelectedText = "";
            this.tkemail.Size = new System.Drawing.Size(282, 42);
            this.tkemail.TabIndex = 133;
            // 
            // pic_hien
            // 
            this.pic_hien.BackColor = System.Drawing.Color.Transparent;
            this.pic_hien.Image = ((System.Drawing.Image)(resources.GetObject("pic_hien.Image")));
            this.pic_hien.Location = new System.Drawing.Point(462, 197);
            this.pic_hien.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pic_hien.Name = "pic_hien";
            this.pic_hien.Size = new System.Drawing.Size(48, 45);
            this.pic_hien.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic_hien.TabIndex = 132;
            this.pic_hien.TabStop = false;
            this.pic_hien.Click += new System.EventHandler(this.pic_hien_Click);
            // 
            // lblUsername
            // 
            this.lblUsername.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.Location = new System.Drawing.Point(6, 91);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(138, 23);
            this.lblUsername.TabIndex = 122;
            this.lblUsername.Text = "Tên đăng nhập:";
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
            this.txttk.Location = new System.Drawing.Point(172, 85);
            this.txttk.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txttk.Name = "txttk";
            this.txttk.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txttk.PlaceholderText = "Nhập tên đăng nhập";
            this.txttk.SelectedText = "";
            this.txttk.Size = new System.Drawing.Size(282, 42);
            this.txttk.TabIndex = 123;
            // 
            // dangki
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(544, 420);
            this.Controls.Add(this.gunadangki);
            this.Name = "dangki";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng Ký Tài Khoản";
            this.Load += new System.EventHandler(this.dangki_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pic_an)).EndInit();
            this.gunadangki.ResumeLayout(false);
            this.guna2Panel2.ResumeLayout(false);
            this.guna2Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_hien)).EndInit();
            this.ResumeLayout(false);

        }
        private Guna.UI2.WinForms.Guna2TextBox txtmk;
        private Guna.UI2.WinForms.Guna2TextBox tknhaplaimk;
        private Guna.UI2.WinForms.Guna2Button btndangki;
        private System.Windows.Forms.PictureBox pic_an;
        private Guna.UI2.WinForms.Guna2Panel gunadangki;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private System.Windows.Forms.Label lblUsername;
        private Guna.UI2.WinForms.Guna2TextBox txttk;
        private System.Windows.Forms.PictureBox pic_hien;
        private Guna.UI2.WinForms.Guna2TextBox tkemail;
    }
}