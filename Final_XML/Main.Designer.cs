namespace Final_XML
{
    partial class Main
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
            this.pnlMenu = new Guna.UI2.WinForms.Guna2Panel();
            this.btnDangXuat = new Guna.UI2.WinForms.Guna2Button();
            this.btnDoiMatKhau = new Guna.UI2.WinForms.Guna2Button();
            this.btnThongKe = new Guna.UI2.WinForms.Guna2Button();
            this.btnQLNguoiDung = new Guna.UI2.WinForms.Guna2Button();
            this.btnXemDe = new Guna.UI2.WinForms.Guna2Button();
            this.btnTaoDe = new Guna.UI2.WinForms.Guna2Button();
            this.btnQLCauHoi = new Guna.UI2.WinForms.Guna2Button();
            this.btnQLMonHoc = new Guna.UI2.WinForms.Guna2Button();
            this.pnlLogo = new Guna.UI2.WinForms.Guna2Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.btnClose = new Guna.UI2.WinForms.Guna2ControlBox();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.pnlContent = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.pnlMenu.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(47)))), ((int)(((byte)(61)))));
            this.pnlMenu.Controls.Add(this.btnDangXuat);
            this.pnlMenu.Controls.Add(this.btnDoiMatKhau);
            this.pnlMenu.Controls.Add(this.btnQLNguoiDung);
            this.pnlMenu.Controls.Add(this.btnThongKe);
            this.pnlMenu.Controls.Add(this.btnXemDe);
            this.pnlMenu.Controls.Add(this.btnTaoDe);
            this.pnlMenu.Controls.Add(this.btnQLCauHoi);
            this.pnlMenu.Controls.Add(this.btnQLMonHoc);
            this.pnlMenu.Controls.Add(this.pnlLogo);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(333, 886);
            this.pnlMenu.TabIndex = 0;
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.BackColor = System.Drawing.Color.Transparent;
            this.btnDangXuat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDangXuat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDangXuat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDangXuat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDangXuat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDangXuat.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangXuat.ForeColor = System.Drawing.Color.White;
            this.btnDangXuat.Location = new System.Drawing.Point(0, 812);
            this.btnDangXuat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(333, 74);
            this.btnDangXuat.TabIndex = 8;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnDoiMatKhau
            // 
            this.btnDoiMatKhau.BackColor = System.Drawing.Color.Transparent;
            this.btnDoiMatKhau.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDoiMatKhau.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDoiMatKhau.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDoiMatKhau.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDoiMatKhau.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDoiMatKhau.FillColor = System.Drawing.Color.Transparent;
            this.btnDoiMatKhau.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDoiMatKhau.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnDoiMatKhau.Location = new System.Drawing.Point(0, 616);
            this.btnDoiMatKhau.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDoiMatKhau.Name = "btnDoiMatKhau";
            this.btnDoiMatKhau.Size = new System.Drawing.Size(333, 74);
            this.btnDoiMatKhau.TabIndex = 7;
            this.btnDoiMatKhau.Text = "Đổi mật khẩu";
            this.btnDoiMatKhau.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnDoiMatKhau.TextOffset = new System.Drawing.Point(20, 0);
            this.btnDoiMatKhau.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnThongKe
            // 
            this.btnThongKe.BackColor = System.Drawing.Color.Transparent;
            this.btnThongKe.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnThongKe.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnThongKe.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnThongKe.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnThongKe.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnThongKe.FillColor = System.Drawing.Color.Transparent;
            this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThongKe.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnThongKe.Location = new System.Drawing.Point(0, 468);
            this.btnThongKe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(333, 74);
            this.btnThongKe.TabIndex = 5;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnThongKe.TextOffset = new System.Drawing.Point(20, 0);
            this.btnThongKe.Click += new System.EventHandler(this.btnMenu_Click);
            //
            // btnQLNguoiDung
            //
            this.btnQLNguoiDung.BackColor = System.Drawing.Color.Transparent;
            this.btnQLNguoiDung.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQLNguoiDung.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQLNguoiDung.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQLNguoiDung.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQLNguoiDung.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnQLNguoiDung.FillColor = System.Drawing.Color.Transparent;
            this.btnQLNguoiDung.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQLNguoiDung.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnQLNguoiDung.Location = new System.Drawing.Point(0, 542);
            this.btnQLNguoiDung.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnQLNguoiDung.Name = "btnQLNguoiDung";
            this.btnQLNguoiDung.Size = new System.Drawing.Size(333, 74);
            this.btnQLNguoiDung.TabIndex = 6;
            this.btnQLNguoiDung.Text = "Quản lý Người dùng";
            this.btnQLNguoiDung.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnQLNguoiDung.TextOffset = new System.Drawing.Point(20, 0);
            this.btnQLNguoiDung.Click += new System.EventHandler(this.btnMenu_Click);
            //
            // btnXemDe
            // 
            this.btnXemDe.BackColor = System.Drawing.Color.Transparent;
            this.btnXemDe.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnXemDe.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnXemDe.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnXemDe.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnXemDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnXemDe.FillColor = System.Drawing.Color.Transparent;
            this.btnXemDe.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXemDe.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnXemDe.Location = new System.Drawing.Point(0, 394);
            this.btnXemDe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnXemDe.Name = "btnXemDe";
            this.btnXemDe.Size = new System.Drawing.Size(333, 74);
            this.btnXemDe.TabIndex = 4;
            this.btnXemDe.Text = "Xem đề thi";
            this.btnXemDe.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnXemDe.TextOffset = new System.Drawing.Point(20, 0);
            this.btnXemDe.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnTaoDe
            // 
            this.btnTaoDe.BackColor = System.Drawing.Color.Transparent;
            this.btnTaoDe.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTaoDe.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTaoDe.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnTaoDe.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnTaoDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTaoDe.FillColor = System.Drawing.Color.Transparent;
            this.btnTaoDe.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaoDe.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnTaoDe.Location = new System.Drawing.Point(0, 320);
            this.btnTaoDe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTaoDe.Name = "btnTaoDe";
            this.btnTaoDe.Size = new System.Drawing.Size(333, 74);
            this.btnTaoDe.TabIndex = 3;
            this.btnTaoDe.Text = "Tạo đề thi";
            this.btnTaoDe.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnTaoDe.TextOffset = new System.Drawing.Point(20, 0);
            this.btnTaoDe.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnQLCauHoi
            // 
            this.btnQLCauHoi.BackColor = System.Drawing.Color.Transparent;
            this.btnQLCauHoi.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQLCauHoi.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQLCauHoi.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQLCauHoi.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQLCauHoi.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnQLCauHoi.FillColor = System.Drawing.Color.Transparent;
            this.btnQLCauHoi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQLCauHoi.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnQLCauHoi.Location = new System.Drawing.Point(0, 246);
            this.btnQLCauHoi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnQLCauHoi.Name = "btnQLCauHoi";
            this.btnQLCauHoi.Size = new System.Drawing.Size(333, 74);
            this.btnQLCauHoi.TabIndex = 2;
            this.btnQLCauHoi.Text = "Quản lý Câu hỏi";
            this.btnQLCauHoi.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnQLCauHoi.TextOffset = new System.Drawing.Point(20, 0);
            this.btnQLCauHoi.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnQLMonHoc
            // 
            this.btnQLMonHoc.BackColor = System.Drawing.Color.Transparent;
            this.btnQLMonHoc.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQLMonHoc.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQLMonHoc.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQLMonHoc.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQLMonHoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnQLMonHoc.FillColor = System.Drawing.Color.Transparent;
            this.btnQLMonHoc.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQLMonHoc.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnQLMonHoc.Location = new System.Drawing.Point(0, 172);
            this.btnQLMonHoc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnQLMonHoc.Name = "btnQLMonHoc";
            this.btnQLMonHoc.Size = new System.Drawing.Size(333, 74);
            this.btnQLMonHoc.TabIndex = 1;
            this.btnQLMonHoc.Text = "Quản lý Môn học";
            this.btnQLMonHoc.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnQLMonHoc.TextOffset = new System.Drawing.Point(20, 0);
            this.btnQLMonHoc.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // pnlLogo
            // 
            this.pnlLogo.Controls.Add(this.lblLogo);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(333, 172);
            this.pnlLogo.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(0, 0);
            this.lblLogo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(333, 172);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "EXAM BANK";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
           // this.lblLogo.Click += new System.EventHandler(this.lblLogo_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Controls.Add(this.lblUserInfo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(333, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1374, 74);
            this.pnlHeader.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FillColor = System.Drawing.Color.Transparent;
            this.btnClose.HoverState.FillColor = System.Drawing.Color.Red;
            this.btnClose.HoverState.IconColor = System.Drawing.Color.White;
            this.btnClose.IconColor = System.Drawing.Color.Black;
            this.btnClose.Location = new System.Drawing.Point(1314, 15);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(47, 43);
            this.btnClose.TabIndex = 0;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.AutoSize = true;
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblUserInfo.Location = new System.Drawing.Point(27, 22);
            this.lblUserInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(249, 28);
            this.lblUserInfo.TabIndex = 0;
            this.lblUserInfo.Text = "Xin chào, Admin (Admin)";
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(333, 74);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1374, 812);
            this.pnlContent.TabIndex = 2;
            // 
            // guna2DragControl1
            // 
            this.guna2DragControl1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2DragControl1.TargetControl = this.pnlHeader;
            this.guna2DragControl1.UseTransparentDrag = true;
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1707, 886);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlMenu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống Quản lý Đề thi";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Main_Load);
            this.pnlMenu.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlMenu;
        private Guna.UI2.WinForms.Guna2Panel pnlLogo;
        private System.Windows.Forms.Label lblLogo;
        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private System.Windows.Forms.Label lblUserInfo;
        private Guna.UI2.WinForms.Guna2Panel pnlContent;
        private Guna.UI2.WinForms.Guna2Button btnQLMonHoc;
        private Guna.UI2.WinForms.Guna2Button btnQLCauHoi;
        private Guna.UI2.WinForms.Guna2Button btnTaoDe;
        private Guna.UI2.WinForms.Guna2Button btnXemDe;
        private Guna.UI2.WinForms.Guna2Button btnThongKe;
        private Guna.UI2.WinForms.Guna2Button btnDoiMatKhau;
        private Guna.UI2.WinForms.Guna2Button btnQLNguoiDung;
        private Guna.UI2.WinForms.Guna2Button btnDangXuat;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;
        private Guna.UI2.WinForms.Guna2ControlBox btnClose;
    }
}