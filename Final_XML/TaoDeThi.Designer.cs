namespace Final_XML
{
    partial class TaoDeThi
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
            this.btnTaoDe = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblSoCauHienCo = new System.Windows.Forms.Label();
            this.numKho = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblKho = new System.Windows.Forms.Label();
            this.numTrungBinh = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblTrungBinh = new System.Windows.Forms.Label();
            this.numDe = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblDe = new System.Windows.Forms.Label();
            this.lblTieuDeCauHoi = new System.Windows.Forms.Label();
            this.numThoiGian = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblThoiGian = new System.Windows.Forms.Label();
            this.txtTenDe = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblTenDe = new System.Windows.Forms.Label();
            this.cboMonHoc = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblMonHoc = new System.Windows.Forms.Label();
            this.lblTieuDeThongTin = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTrungBinh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThoiGian)).BeginInit();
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
            this.pnlTop.Size = new System.Drawing.Size(1333, 74);
            this.pnlTop.TabIndex = 0;
           
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblTitle.Location = new System.Drawing.Point(27, 18);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(229, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "TẠO ĐỀ THI MỚI";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.pnlMain.Controls.Add(this.btnTaoDe);
            this.pnlMain.Controls.Add(this.guna2Panel1);
            this.pnlMain.Controls.Add(this.numThoiGian);
            this.pnlMain.Controls.Add(this.lblThoiGian);
            this.pnlMain.Controls.Add(this.txtTenDe);
            this.pnlMain.Controls.Add(this.lblTenDe);
            this.pnlMain.Controls.Add(this.cboMonHoc);
            this.pnlMain.Controls.Add(this.lblMonHoc);
            this.pnlMain.Controls.Add(this.lblTieuDeThongTin);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 74);
            this.pnlMain.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1333, 664);
            this.pnlMain.TabIndex = 1;
            // 
            // btnTaoDe
            // 
            this.btnTaoDe.BorderRadius = 8;
            this.btnTaoDe.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnTaoDe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaoDe.ForeColor = System.Drawing.Color.White;
            this.btnTaoDe.Location = new System.Drawing.Point(400, 554);
            this.btnTaoDe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTaoDe.Name = "btnTaoDe";
            this.btnTaoDe.Size = new System.Drawing.Size(533, 62);
            this.btnTaoDe.TabIndex = 8;
            this.btnTaoDe.Text = "TẠO ĐỀ THI NGẪU NHIÊN";
            this.btnTaoDe.Click += new System.EventHandler(this.btnTaoDe_Click);
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.White;
            this.guna2Panel1.BorderColor = System.Drawing.Color.LightGray;
            this.guna2Panel1.BorderRadius = 10;
            this.guna2Panel1.BorderThickness = 1;
            this.guna2Panel1.Controls.Add(this.lblSoCauHienCo);
            this.guna2Panel1.Controls.Add(this.numKho);
            this.guna2Panel1.Controls.Add(this.lblKho);
            this.guna2Panel1.Controls.Add(this.numTrungBinh);
            this.guna2Panel1.Controls.Add(this.lblTrungBinh);
            this.guna2Panel1.Controls.Add(this.numDe);
            this.guna2Panel1.Controls.Add(this.lblDe);
            this.guna2Panel1.Controls.Add(this.lblTieuDeCauHoi);
            this.guna2Panel1.Location = new System.Drawing.Point(67, 271);
            this.guna2Panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1200, 246);
            this.guna2Panel1.TabIndex = 7;
            // 
            // lblSoCauHienCo
            // 
            this.lblSoCauHienCo.AutoSize = true;
            this.lblSoCauHienCo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblSoCauHienCo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblSoCauHienCo.Location = new System.Drawing.Point(533, 86);
            this.lblSoCauHienCo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSoCauHienCo.Name = "lblSoCauHienCo";
            this.lblSoCauHienCo.Size = new System.Drawing.Size(248, 92);
            this.lblSoCauHienCo.TabIndex = 7;
            this.lblSoCauHienCo.Text = "Số câu hiện có trong ngân hàng:\r\n- Dễ: 0 câu\r\n- Trung bình: 0 câu\r\n- Khó: 0 câu";
            // 
            // numKho
            // 
            this.numKho.BackColor = System.Drawing.Color.Transparent;
            this.numKho.BorderColor = System.Drawing.Color.LightGray;
            this.numKho.BorderRadius = 5;
            this.numKho.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numKho.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numKho.Location = new System.Drawing.Point(200, 185);
            this.numKho.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.numKho.Name = "numKho";
            this.numKho.Size = new System.Drawing.Size(267, 44);
            this.numKho.TabIndex = 6;
            this.numKho.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            // 
            // lblKho
            // 
            this.lblKho.AutoSize = true;
            this.lblKho.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKho.Location = new System.Drawing.Point(67, 197);
            this.lblKho.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKho.Name = "lblKho";
            this.lblKho.Size = new System.Drawing.Size(102, 23);
            this.lblKho.TabIndex = 5;
            this.lblKho.Text = "Số câu khó:";
            // 
            // numTrungBinh
            // 
            this.numTrungBinh.BackColor = System.Drawing.Color.Transparent;
            this.numTrungBinh.BorderColor = System.Drawing.Color.LightGray;
            this.numTrungBinh.BorderRadius = 5;
            this.numTrungBinh.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numTrungBinh.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numTrungBinh.Location = new System.Drawing.Point(200, 123);
            this.numTrungBinh.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.numTrungBinh.Name = "numTrungBinh";
            this.numTrungBinh.Size = new System.Drawing.Size(267, 44);
            this.numTrungBinh.TabIndex = 4;
            this.numTrungBinh.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            // 
            // lblTrungBinh
            // 
            this.lblTrungBinh.AutoSize = true;
            this.lblTrungBinh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTrungBinh.Location = new System.Drawing.Point(67, 135);
            this.lblTrungBinh.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTrungBinh.Name = "lblTrungBinh";
            this.lblTrungBinh.Size = new System.Drawing.Size(93, 23);
            this.lblTrungBinh.TabIndex = 3;
            this.lblTrungBinh.Text = "Số câu TB:";
            // 
            // numDe
            // 
            this.numDe.BackColor = System.Drawing.Color.Transparent;
            this.numDe.BorderColor = System.Drawing.Color.LightGray;
            this.numDe.BorderRadius = 5;
            this.numDe.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numDe.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numDe.Location = new System.Drawing.Point(200, 62);
            this.numDe.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.numDe.Name = "numDe";
            this.numDe.Size = new System.Drawing.Size(267, 44);
            this.numDe.TabIndex = 2;
            this.numDe.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            // 
            // lblDe
            // 
            this.lblDe.AutoSize = true;
            this.lblDe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDe.Location = new System.Drawing.Point(67, 74);
            this.lblDe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDe.Name = "lblDe";
            this.lblDe.Size = new System.Drawing.Size(92, 23);
            this.lblDe.TabIndex = 1;
            this.lblDe.Text = "Số câu dễ:";
            // 
            // lblTieuDeCauHoi
            // 
            this.lblTieuDeCauHoi.AutoSize = true;
            this.lblTieuDeCauHoi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeCauHoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblTieuDeCauHoi.Location = new System.Drawing.Point(27, 12);
            this.lblTieuDeCauHoi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieuDeCauHoi.Name = "lblTieuDeCauHoi";
            this.lblTieuDeCauHoi.Size = new System.Drawing.Size(266, 28);
            this.lblTieuDeCauHoi.TabIndex = 0;
            this.lblTieuDeCauHoi.Text = "CẤU HÌNH SỐ LƯỢNG CÂU";
            // 
            // numThoiGian
            // 
            this.numThoiGian.BackColor = System.Drawing.Color.Transparent;
            this.numThoiGian.BorderColor = System.Drawing.Color.LightGray;
            this.numThoiGian.BorderRadius = 5;
            this.numThoiGian.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numThoiGian.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numThoiGian.Location = new System.Drawing.Point(800, 197);
            this.numThoiGian.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.numThoiGian.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.numThoiGian.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numThoiGian.Name = "numThoiGian";
            this.numThoiGian.Size = new System.Drawing.Size(467, 44);
            this.numThoiGian.TabIndex = 6;
            this.numThoiGian.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.numThoiGian.Value = new decimal(new int[] {
            45,
            0,
            0,
            0});
            // 
            // lblThoiGian
            // 
            this.lblThoiGian.AutoSize = true;
            this.lblThoiGian.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblThoiGian.Location = new System.Drawing.Point(795, 160);
            this.lblThoiGian.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblThoiGian.Name = "lblThoiGian";
            this.lblThoiGian.Size = new System.Drawing.Size(211, 23);
            this.lblThoiGian.TabIndex = 5;
            this.lblThoiGian.Text = "Thời gian làm bài (phút):";
            // 
            // txtTenDe
            // 
            this.txtTenDe.BorderColor = System.Drawing.Color.LightGray;
            this.txtTenDe.BorderRadius = 5;
            this.txtTenDe.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTenDe.DefaultText = "";
            this.txtTenDe.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.txtTenDe.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTenDe.Location = new System.Drawing.Point(800, 98);
            this.txtTenDe.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtTenDe.Name = "txtTenDe";
            this.txtTenDe.PasswordChar = '\0';
            this.txtTenDe.PlaceholderText = "Nhập tên đề thi...";
            this.txtTenDe.SelectedText = "";
            this.txtTenDe.Size = new System.Drawing.Size(467, 44);
            this.txtTenDe.TabIndex = 4;
            // 
            // lblTenDe
            // 
            this.lblTenDe.AutoSize = true;
            this.lblTenDe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTenDe.Location = new System.Drawing.Point(795, 62);
            this.lblTenDe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTenDe.Name = "lblTenDe";
            this.lblTenDe.Size = new System.Drawing.Size(94, 23);
            this.lblTenDe.TabIndex = 3;
            this.lblTenDe.Text = "Tên đề thi:";
            // 
            // cboMonHoc
            // 
            this.cboMonHoc.BackColor = System.Drawing.Color.Transparent;
            this.cboMonHoc.BorderColor = System.Drawing.Color.LightGray;
            this.cboMonHoc.BorderRadius = 5;
            this.cboMonHoc.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboMonHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMonHoc.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.cboMonHoc.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.cboMonHoc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboMonHoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cboMonHoc.ItemHeight = 30;
            this.cboMonHoc.Location = new System.Drawing.Point(67, 197);
            this.cboMonHoc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboMonHoc.Name = "cboMonHoc";
            this.cboMonHoc.Size = new System.Drawing.Size(665, 36);
            this.cboMonHoc.TabIndex = 2;
            this.cboMonHoc.SelectedIndexChanged += new System.EventHandler(this.cboMonHoc_SelectedIndexChanged);
            // 
            // lblMonHoc
            // 
            this.lblMonHoc.AutoSize = true;
            this.lblMonHoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMonHoc.Location = new System.Drawing.Point(61, 160);
            this.lblMonHoc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMonHoc.Name = "lblMonHoc";
            this.lblMonHoc.Size = new System.Drawing.Size(84, 23);
            this.lblMonHoc.TabIndex = 1;
            this.lblMonHoc.Text = "Môn học:";
            // 
            // lblTieuDeThongTin
            // 
            this.lblTieuDeThongTin.AutoSize = true;
            this.lblTieuDeThongTin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeThongTin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblTieuDeThongTin.Location = new System.Drawing.Point(67, 25);
            this.lblTieuDeThongTin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieuDeThongTin.Name = "lblTieuDeThongTin";
            this.lblTieuDeThongTin.Size = new System.Drawing.Size(195, 28);
            this.lblTieuDeThongTin.TabIndex = 0;
            this.lblTieuDeThongTin.Text = "THÔNG TIN ĐỀ THI";
            // 
            // TaoDeThi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1333, 738);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "TaoDeThi";
            this.Text = "Tạo đề thi";
            this.Load += new System.EventHandler(this.TaoDeThi_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numKho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTrungBinh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThoiGian)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlMain;
        private System.Windows.Forms.Label lblTieuDeThongTin;
        private Guna.UI2.WinForms.Guna2ComboBox cboMonHoc;
        private System.Windows.Forms.Label lblMonHoc;
        private Guna.UI2.WinForms.Guna2TextBox txtTenDe;
        private System.Windows.Forms.Label lblTenDe;
        private Guna.UI2.WinForms.Guna2NumericUpDown numThoiGian;
        private System.Windows.Forms.Label lblThoiGian;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Label lblTieuDeCauHoi;
        private Guna.UI2.WinForms.Guna2NumericUpDown numDe;
        private System.Windows.Forms.Label lblDe;
        private Guna.UI2.WinForms.Guna2NumericUpDown numTrungBinh;
        private System.Windows.Forms.Label lblTrungBinh;
        private Guna.UI2.WinForms.Guna2NumericUpDown numKho;
        private System.Windows.Forms.Label lblKho;
        private System.Windows.Forms.Label lblSoCauHienCo;
        private Guna.UI2.WinForms.Guna2Button btnTaoDe;
    }
}