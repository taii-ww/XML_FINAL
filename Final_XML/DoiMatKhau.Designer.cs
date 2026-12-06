namespace Final_XML
{
    partial class DoiMatKhau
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
            this.pnlTop = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlMain = new Guna.UI2.WinForms.Guna2Panel();
            this.btnDoiMatKhau = new Guna.UI2.WinForms.Guna2Button();
            this.txtXacNhan = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblXacNhan = new System.Windows.Forms.Label();
            this.txtMoi = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblMoi = new System.Windows.Forms.Label();
            this.txtCu = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblCu = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(600, 60);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ĐỔI MẬT KHẨU";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.pnlMain.Controls.Add(this.btnDoiMatKhau);
            this.pnlMain.Controls.Add(this.txtXacNhan);
            this.pnlMain.Controls.Add(this.lblXacNhan);
            this.pnlMain.Controls.Add(this.txtMoi);
            this.pnlMain.Controls.Add(this.lblMoi);
            this.pnlMain.Controls.Add(this.txtCu);
            this.pnlMain.Controls.Add(this.lblCu);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 60);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(600, 440);
            this.pnlMain.TabIndex = 1;
            // 
            // btnDoiMatKhau
            // 
            this.btnDoiMatKhau.BorderRadius = 8;
            this.btnDoiMatKhau.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnDoiMatKhau.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnDoiMatKhau.ForeColor = System.Drawing.Color.White;
            this.btnDoiMatKhau.Location = new System.Drawing.Point(100, 330);
            this.btnDoiMatKhau.Name = "btnDoiMatKhau";
            this.btnDoiMatKhau.Size = new System.Drawing.Size(400, 50);
            this.btnDoiMatKhau.TabIndex = 6;
            this.btnDoiMatKhau.Text = "XÁC NHẬN ĐỔI MẬT KHẨU";
            this.btnDoiMatKhau.Click += new System.EventHandler(this.btnDoiMatKhau_Click);
            // 
            // txtXacNhan
            // 
            this.txtXacNhan.BorderColor = System.Drawing.Color.LightGray;
            this.txtXacNhan.BorderRadius = 5;
            this.txtXacNhan.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtXacNhan.DefaultText = "";
            this.txtXacNhan.FillColor = System.Drawing.Color.White;
            this.txtXacNhan.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.txtXacNhan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtXacNhan.Location = new System.Drawing.Point(100, 250);
            this.txtXacNhan.Name = "txtXacNhan";
            this.txtXacNhan.PasswordChar = '●';
            this.txtXacNhan.PlaceholderText = "Nhập lại mật khẩu mới...";
            this.txtXacNhan.Size = new System.Drawing.Size(400, 36);
            this.txtXacNhan.TabIndex = 5;
            // 
            // lblXacNhan
            // 
            this.lblXacNhan.AutoSize = true;
            this.lblXacNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblXacNhan.Location = new System.Drawing.Point(96, 220);
            this.lblXacNhan.Name = "lblXacNhan";
            this.lblXacNhan.Size = new System.Drawing.Size(150, 19);
            this.lblXacNhan.TabIndex = 4;
            this.lblXacNhan.Text = "Xác nhận mật khẩu mới:";
            // 
            // txtMoi
            // 
            this.txtMoi.BorderColor = System.Drawing.Color.LightGray;
            this.txtMoi.BorderRadius = 5;
            this.txtMoi.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMoi.DefaultText = "";
            this.txtMoi.FillColor = System.Drawing.Color.White;
            this.txtMoi.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.txtMoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMoi.Location = new System.Drawing.Point(100, 170);
            this.txtMoi.Name = "txtMoi";
            this.txtMoi.PasswordChar = '●';
            this.txtMoi.PlaceholderText = "Nhập mật khẩu mới...";
            this.txtMoi.Size = new System.Drawing.Size(400, 36);
            this.txtMoi.TabIndex = 3;
            // 
            // lblMoi
            // 
            this.lblMoi.AutoSize = true;
            this.lblMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMoi.Location = new System.Drawing.Point(96, 140);
            this.lblMoi.Name = "lblMoi";
            this.lblMoi.Size = new System.Drawing.Size(100, 19);
            this.lblMoi.TabIndex = 2;
            this.lblMoi.Text = "Mật khẩu mới:";
            // 
            // txtCu
            // 
            this.txtCu.BorderColor = System.Drawing.Color.LightGray;
            this.txtCu.BorderRadius = 5;
            this.txtCu.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCu.DefaultText = "";
            this.txtCu.FillColor = System.Drawing.Color.White;
            this.txtCu.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.txtCu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCu.Location = new System.Drawing.Point(100, 90);
            this.txtCu.Name = "txtCu";
            this.txtCu.PasswordChar = '●';
            this.txtCu.PlaceholderText = "Nhập mật khẩu hiện tại...";
            this.txtCu.Size = new System.Drawing.Size(400, 36);
            this.txtCu.TabIndex = 1;
            // 
            // lblCu
            // 
            this.lblCu.AutoSize = true;
            this.lblCu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCu.Location = new System.Drawing.Point(96, 60);
            this.lblCu.Name = "lblCu";
            this.lblCu.Size = new System.Drawing.Size(120, 19);
            this.lblCu.TabIndex = 0;
            this.lblCu.Text = "Mật khẩu hiện tại:";
            // 
            // DoiMatKhau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 500);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DoiMatKhau";
            this.Text = "Đổi mật khẩu";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlMain;
        private Guna.UI2.WinForms.Guna2TextBox txtCu;
        private System.Windows.Forms.Label lblCu;
        private Guna.UI2.WinForms.Guna2TextBox txtXacNhan;
        private System.Windows.Forms.Label lblXacNhan;
        private Guna.UI2.WinForms.Guna2TextBox txtMoi;
        private System.Windows.Forms.Label lblMoi;
        private Guna.UI2.WinForms.Guna2Button btnDoiMatKhau;
    }
}