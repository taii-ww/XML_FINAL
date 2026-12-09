namespace Final_XML
{
    partial class XemDeThi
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
            this.pnlLeft = new Guna.UI2.WinForms.Guna2Panel();
            this.lstDeThi = new System.Windows.Forms.ListBox();
            this.lblDanhSach = new System.Windows.Forms.Label();
            this.pnlRight = new Guna.UI2.WinForms.Guna2Panel();
            this.wbXemDe = new System.Windows.Forms.WebBrowser();
            this.pnlBottom = new Guna.UI2.WinForms.Guna2Panel();
            this.btnXoaDe = new Guna.UI2.WinForms.Guna2Button();
            this.btnXuatPdf = new Guna.UI2.WinForms.Guna2Button();
            this.btnXuatHtml = new Guna.UI2.WinForms.Guna2Button();
            this.btnXemBanIn = new Guna.UI2.WinForms.Guna2Button();
            this.btnXemThuong = new Guna.UI2.WinForms.Guna2Button();
            this.pnlTop.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1600, 74);
            this.pnlTop.TabIndex = 0;
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblTitle.Location = new System.Drawing.Point(27, 18);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(169, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "XEM ĐỀ THI";
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.pnlLeft.Controls.Add(this.lstDeThi);
            this.pnlLeft.Controls.Add(this.lblDanhSach);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 74);
            this.pnlLeft.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(400, 812);
            this.pnlLeft.TabIndex = 1;
            // 
            // lstDeThi
            // 
            this.lstDeThi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstDeThi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstDeThi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lstDeThi.FormattingEnabled = true;
            this.lstDeThi.ItemHeight = 25;
            this.lstDeThi.Location = new System.Drawing.Point(0, 49);
            this.lstDeThi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lstDeThi.Name = "lstDeThi";
            this.lstDeThi.Size = new System.Drawing.Size(400, 763);
            this.lstDeThi.TabIndex = 1;
            this.lstDeThi.SelectedIndexChanged += new System.EventHandler(this.lstDeThi_SelectedIndexChanged);
            // 
            // lblDanhSach
            // 
            this.lblDanhSach.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDanhSach.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDanhSach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblDanhSach.Location = new System.Drawing.Point(0, 0);
            this.lblDanhSach.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDanhSach.Name = "lblDanhSach";
            this.lblDanhSach.Size = new System.Drawing.Size(400, 49);
            this.lblDanhSach.TabIndex = 0;
            this.lblDanhSach.Text = "DANH SÁCH ĐỀ THI";
            this.lblDanhSach.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.wbXemDe);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(400, 74);
            this.pnlRight.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(1200, 812);
            this.pnlRight.TabIndex = 2;
            // 
            // wbXemDe
            // 
            this.wbXemDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.wbXemDe.Location = new System.Drawing.Point(0, 0);
            this.wbXemDe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.wbXemDe.MinimumSize = new System.Drawing.Size(27, 25);
            this.wbXemDe.Name = "wbXemDe";
            this.wbXemDe.Size = new System.Drawing.Size(1200, 812);
            this.wbXemDe.TabIndex = 0;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.White;
            this.pnlBottom.Controls.Add(this.btnXoaDe);
            this.pnlBottom.Controls.Add(this.btnXuatPdf);
            this.pnlBottom.Controls.Add(this.btnXuatHtml);
            this.pnlBottom.Controls.Add(this.btnXemBanIn);
            this.pnlBottom.Controls.Add(this.btnXemThuong);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(400, 763);
            this.pnlBottom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1200, 123);
            this.pnlBottom.TabIndex = 3;
            // 
            // btnXoaDe
            // 
            this.btnXoaDe.BorderRadius = 5;
            this.btnXoaDe.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnXoaDe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXoaDe.ForeColor = System.Drawing.Color.White;
            this.btnXoaDe.Location = new System.Drawing.Point(973, 31);
            this.btnXoaDe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnXoaDe.Name = "btnXoaDe";
            this.btnXoaDe.Size = new System.Drawing.Size(200, 62);
            this.btnXoaDe.TabIndex = 4;
            this.btnXoaDe.Text = "Xóa đề";
            this.btnXoaDe.Click += new System.EventHandler(this.btnXoaDe_Click);
            // 
            // btnXuatPdf
            // 
            this.btnXuatPdf.BorderRadius = 5;
            this.btnXuatPdf.Enabled = false;
            this.btnXuatPdf.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnXuatPdf.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXuatPdf.ForeColor = System.Drawing.Color.White;
            this.btnXuatPdf.Location = new System.Drawing.Point(733, 31);
            this.btnXuatPdf.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnXuatPdf.Name = "btnXuatPdf";
            this.btnXuatPdf.Size = new System.Drawing.Size(200, 62);
            this.btnXuatPdf.TabIndex = 3;
            this.btnXuatPdf.Text = "Xuất PDF";
            this.btnXuatPdf.Click += new System.EventHandler(this.btnXuatPdf_Click);
            // 
            // btnXuatHtml
            // 
            this.btnXuatHtml.BorderRadius = 5;
            this.btnXuatHtml.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnXuatHtml.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXuatHtml.ForeColor = System.Drawing.Color.White;
            this.btnXuatHtml.Location = new System.Drawing.Point(493, 31);
            this.btnXuatHtml.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnXuatHtml.Name = "btnXuatHtml";
            this.btnXuatHtml.Size = new System.Drawing.Size(200, 62);
            this.btnXuatHtml.TabIndex = 2;
            this.btnXuatHtml.Text = "Xuất HTML";
            this.btnXuatHtml.Click += new System.EventHandler(this.btnXuatHtml_Click);
            // 
            // btnXemBanIn
            // 
            this.btnXemBanIn.BorderRadius = 5;
            this.btnXemBanIn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.btnXemBanIn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXemBanIn.ForeColor = System.Drawing.Color.White;
            this.btnXemBanIn.Location = new System.Drawing.Point(253, 31);
            this.btnXemBanIn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnXemBanIn.Name = "btnXemBanIn";
            this.btnXemBanIn.Size = new System.Drawing.Size(200, 62);
            this.btnXemBanIn.TabIndex = 1;
            this.btnXemBanIn.Text = "Xem bản in";
            this.btnXemBanIn.Click += new System.EventHandler(this.btnXemBanIn_Click);
            // 
            // btnXemThuong
            // 
            this.btnXemThuong.BorderRadius = 5;
            this.btnXemThuong.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnXemThuong.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXemThuong.ForeColor = System.Drawing.Color.White;
            this.btnXemThuong.Location = new System.Drawing.Point(13, 31);
            this.btnXemThuong.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnXemThuong.Name = "btnXemThuong";
            this.btnXemThuong.Size = new System.Drawing.Size(200, 62);
            this.btnXemThuong.TabIndex = 0;
            this.btnXemThuong.Text = "Xem có đáp án";
            this.btnXemThuong.Click += new System.EventHandler(this.btnXemThuong_Click);
            // 
            // XemDeThi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1600, 886);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "XemDeThi";
            this.Text = "Xem đề thi";
            this.Load += new System.EventHandler(this.XemDeThi_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlLeft.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlLeft;
        private System.Windows.Forms.ListBox lstDeThi;
        private System.Windows.Forms.Label lblDanhSach;
        private Guna.UI2.WinForms.Guna2Panel pnlRight;
        private System.Windows.Forms.WebBrowser wbXemDe;
        private Guna.UI2.WinForms.Guna2Panel pnlBottom;
        private Guna.UI2.WinForms.Guna2Button btnXoaDe;
        private Guna.UI2.WinForms.Guna2Button btnXuatPdf;
        private Guna.UI2.WinForms.Guna2Button btnXuatHtml;
        private Guna.UI2.WinForms.Guna2Button btnXemBanIn;
        private Guna.UI2.WinForms.Guna2Button btnXemThuong;
    }
}