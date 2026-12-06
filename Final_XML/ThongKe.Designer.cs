namespace Final_XML
{
    partial class ThongKe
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
            this.lblTongHop = new System.Windows.Forms.Label();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvDeThi = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lblTieuDeDeThi = new System.Windows.Forms.Label();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvDoKho = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lblTieuDeDoKho = new System.Windows.Forms.Label();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvCauHoi = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lblTieuDeCauHoi = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeThi)).BeginInit();
            this.guna2Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoKho)).BeginInit();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCauHoi)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1200, 60);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(150, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "THỐNG KÊ";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.pnlMain.Controls.Add(this.lblTongHop);
            this.pnlMain.Controls.Add(this.guna2Panel3);
            this.pnlMain.Controls.Add(this.guna2Panel2);
            this.pnlMain.Controls.Add(this.guna2Panel1);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 60);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1200, 660);
            this.pnlMain.TabIndex = 1;
            // 
            // lblTongHop
            // 
            this.lblTongHop.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTongHop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblTongHop.Location = new System.Drawing.Point(30, 10);
            this.lblTongHop.Name = "lblTongHop";
            this.lblTongHop.Size = new System.Drawing.Size(1140, 40);
            this.lblTongHop.TabIndex = 3;
            this.lblTongHop.Text = "Đang tải số liệu...";
            this.lblTongHop.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.BackColor = System.Drawing.Color.White;
            this.guna2Panel3.BorderColor = System.Drawing.Color.LightGray;
            this.guna2Panel3.BorderRadius = 10;
            this.guna2Panel3.BorderThickness = 1;
            this.guna2Panel3.Controls.Add(this.dgvDeThi);
            this.guna2Panel3.Controls.Add(this.lblTieuDeDeThi);
            this.guna2Panel3.Location = new System.Drawing.Point(800, 60);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(370, 570);
            this.guna2Panel3.TabIndex = 2;
            // 
            // dgvDeThi
            // 
            this.dgvDeThi.AllowUserToAddRows = false;
            this.dgvDeThi.AllowUserToDeleteRows = false;
            this.dgvDeThi.BackgroundColor = System.Drawing.Color.White;
            this.dgvDeThi.ColumnHeadersHeight = 40;
            this.dgvDeThi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDeThi.Location = new System.Drawing.Point(0, 40);
            this.dgvDeThi.Name = "dgvDeThi";
            this.dgvDeThi.ReadOnly = true;
            this.dgvDeThi.RowHeadersVisible = false;
            this.dgvDeThi.RowTemplate.Height = 35;
            this.dgvDeThi.Size = new System.Drawing.Size(370, 530);
            this.dgvDeThi.TabIndex = 1;
            this.dgvDeThi.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvDeThi.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvDeThi.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvDeThi.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvDeThi.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvDeThi.ThemeStyle.RowsStyle.Height = 35;
            // 
            // lblTieuDeDeThi
            // 
            this.lblTieuDeDeThi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDeDeThi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeDeThi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblTieuDeDeThi.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDeDeThi.Name = "lblTieuDeDeThi";
            this.lblTieuDeDeThi.Size = new System.Drawing.Size(370, 40);
            this.lblTieuDeDeThi.TabIndex = 0;
            this.lblTieuDeDeThi.Text = "SỐ ĐỀ THEO MÔN";
            this.lblTieuDeDeThi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BackColor = System.Drawing.Color.White;
            this.guna2Panel2.BorderColor = System.Drawing.Color.LightGray;
            this.guna2Panel2.BorderRadius = 10;
            this.guna2Panel2.BorderThickness = 1;
            this.guna2Panel2.Controls.Add(this.dgvDoKho);
            this.guna2Panel2.Controls.Add(this.lblTieuDeDoKho);
            this.guna2Panel2.Location = new System.Drawing.Point(415, 60);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(370, 570);
            this.guna2Panel2.TabIndex = 1;
            // 
            // dgvDoKho
            // 
            this.dgvDoKho.AllowUserToAddRows = false;
            this.dgvDoKho.AllowUserToDeleteRows = false;
            this.dgvDoKho.BackgroundColor = System.Drawing.Color.White;
            this.dgvDoKho.ColumnHeadersHeight = 40;
            this.dgvDoKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDoKho.Location = new System.Drawing.Point(0, 40);
            this.dgvDoKho.Name = "dgvDoKho";
            this.dgvDoKho.ReadOnly = true;
            this.dgvDoKho.RowHeadersVisible = false;
            this.dgvDoKho.RowTemplate.Height = 35;
            this.dgvDoKho.Size = new System.Drawing.Size(370, 530);
            this.dgvDoKho.TabIndex = 1;
            this.dgvDoKho.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvDoKho.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvDoKho.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvDoKho.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvDoKho.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvDoKho.ThemeStyle.RowsStyle.Height = 35;
            // 
            // lblTieuDeDoKho
            // 
            this.lblTieuDeDoKho.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDeDoKho.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeDoKho.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblTieuDeDoKho.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDeDoKho.Name = "lblTieuDeDoKho";
            this.lblTieuDeDoKho.Size = new System.Drawing.Size(370, 40);
            this.lblTieuDeDoKho.TabIndex = 0;
            this.lblTieuDeDoKho.Text = "SỐ CÂU THEO ĐỘ KHÓ TỪNG MÔN";
            this.lblTieuDeDoKho.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.White;
            this.guna2Panel1.BorderColor = System.Drawing.Color.LightGray;
            this.guna2Panel1.BorderRadius = 10;
            this.guna2Panel1.BorderThickness = 1;
            this.guna2Panel1.Controls.Add(this.dgvCauHoi);
            this.guna2Panel1.Controls.Add(this.lblTieuDeCauHoi);
            this.guna2Panel1.Location = new System.Drawing.Point(30, 60);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(370, 570);
            this.guna2Panel1.TabIndex = 0;
            // 
            // dgvCauHoi
            // 
            this.dgvCauHoi.AllowUserToAddRows = false;
            this.dgvCauHoi.AllowUserToDeleteRows = false;
            this.dgvCauHoi.BackgroundColor = System.Drawing.Color.White;
            this.dgvCauHoi.ColumnHeadersHeight = 40;
            this.dgvCauHoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCauHoi.Location = new System.Drawing.Point(0, 40);
            this.dgvCauHoi.Name = "dgvCauHoi";
            this.dgvCauHoi.ReadOnly = true;
            this.dgvCauHoi.RowHeadersVisible = false;
            this.dgvCauHoi.RowTemplate.Height = 35;
            this.dgvCauHoi.Size = new System.Drawing.Size(370, 530);
            this.dgvCauHoi.TabIndex = 1;
            this.dgvCauHoi.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvCauHoi.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvCauHoi.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvCauHoi.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvCauHoi.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvCauHoi.ThemeStyle.RowsStyle.Height = 35;
            // 
            // lblTieuDeCauHoi
            // 
            this.lblTieuDeCauHoi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDeCauHoi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeCauHoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblTieuDeCauHoi.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDeCauHoi.Name = "lblTieuDeCauHoi";
            this.lblTieuDeCauHoi.Size = new System.Drawing.Size(370, 40);
            this.lblTieuDeCauHoi.TabIndex = 0;
            this.lblTieuDeCauHoi.Text = "TỔNG SỐ CÂU THEO MÔN";
            this.lblTieuDeCauHoi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ThongKe";
            this.Text = "Thống kê";
            this.Load += new System.EventHandler(this.ThongKe_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.guna2Panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeThi)).EndInit();
            this.guna2Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoKho)).EndInit();
            this.guna2Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCauHoi)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlMain;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2DataGridView dgvCauHoi;
        private System.Windows.Forms.Label lblTieuDeCauHoi;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2DataGridView dgvDoKho;
        private System.Windows.Forms.Label lblTieuDeDoKho;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private Guna.UI2.WinForms.Guna2DataGridView dgvDeThi;
        private System.Windows.Forms.Label lblTieuDeDeThi;
        private System.Windows.Forms.Label lblTongHop;
    }
}