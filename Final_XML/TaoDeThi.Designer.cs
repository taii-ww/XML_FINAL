using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Final_XML
{
    partial class TaoDeThi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlTop = new Guna2Panel(); pnlMain = new Guna2Panel(); guna2Panel1 = new Guna2Panel();
            lblTitle = new Label(); lblTieuDeThongTin = new Label(); lblMonHoc = new Label(); lblTenDe = new Label();
            lblThoiGian = new Label(); lblTieuDeCauHoi = new Label(); lblDe = new Label(); lblTrungBinh = new Label();
            lblKho = new Label(); lblSoCauHienCo = new Label();
            cboMonHoc = new Guna2ComboBox(); txtTenDe = new Guna2TextBox();
            numThoiGian = new Guna2NumericUpDown(); numDe = new Guna2NumericUpDown();
            numTrungBinh = new Guna2NumericUpDown(); numKho = new Guna2NumericUpDown();
            btnTaoDe = new Guna2Button(); btnTaoDeThuCong = new Guna2Button();
            tabCheDo = new Guna2TabControl(); tabNgauNhien = new TabPage(); tabTuChon = new TabPage();
            dgvChonCauHoi = new Guna2DataGridView();
            colChon = new DataGridViewCheckBoxColumn(); colMaCH = new DataGridViewTextBoxColumn();
            colNoiDung = new DataGridViewTextBoxColumn(); colDoKho = new DataGridViewTextBoxColumn();
            colLoai = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(dgvChonCauHoi)).BeginInit();
            SuspendLayout();

            // Header
            pnlTop.BackColor = Color.White; pnlTop.Dock = DockStyle.Top; pnlTop.Size = new Size(1333, 74);
            pnlTop.Controls.Add(lblTitle);
            lblTitle.AutoSize = true; lblTitle.Location = new Point(27, 18); lblTitle.Text = "TẠO ĐỀ THI MỚI";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold); lblTitle.ForeColor = Color.FromArgb(52, 73, 94);

            // Phần nhập dùng chung
            pnlMain.BackColor = Color.FromArgb(245, 246, 250); pnlMain.Dock = DockStyle.Fill; pnlMain.AutoScroll = true;
            pnlMain.Controls.AddRange(new Control[] { lblTieuDeThongTin, lblMonHoc, cboMonHoc, lblTenDe, txtTenDe,
                lblThoiGian, numThoiGian, tabCheDo });

            lblTieuDeThongTin.AutoSize = true; lblTieuDeThongTin.Location = new Point(67, 10); lblTieuDeThongTin.Text = "THÔNG TIN ĐỀ THI";
            lblTieuDeThongTin.Font = new Font("Segoe UI", 12F, FontStyle.Bold); lblTieuDeThongTin.ForeColor = Color.FromArgb(41, 128, 185);

            lblMonHoc.AutoSize = true; lblMonHoc.Location = new Point(63, 45); lblMonHoc.Text = "Môn học:";
            lblMonHoc.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            cboMonHoc.BorderRadius = 5; cboMonHoc.DropDownStyle = ComboBoxStyle.DropDownList; cboMonHoc.Font = new Font("Segoe UI", 10F);
            cboMonHoc.ItemHeight = 38; cboMonHoc.Location = new Point(67, 72); cboMonHoc.Size = new Size(500, 44); cboMonHoc.TabIndex = 0;
            cboMonHoc.SelectedIndexChanged += new System.EventHandler(cboMonHoc_SelectedIndexChanged);

            lblTenDe.AutoSize = true; lblTenDe.Location = new Point(586, 45); lblTenDe.Text = "Tên đề thi:";
            lblTenDe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtTenDe.BorderRadius = 5; txtTenDe.Font = new Font("Segoe UI", 10F); txtTenDe.PlaceholderText = "Nhập tên đề thi...";
            txtTenDe.Location = new Point(590, 72); txtTenDe.Size = new Size(440, 44); txtTenDe.TabIndex = 1;

            lblThoiGian.AutoSize = true; lblThoiGian.Location = new Point(1046, 45); lblThoiGian.Text = "Thời gian (phút):";
            lblThoiGian.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            numThoiGian.BackColor = Color.Transparent; numThoiGian.BorderRadius = 5; numThoiGian.Font = new Font("Segoe UI", 10F);
            numThoiGian.Location = new Point(1050, 72); numThoiGian.Size = new Size(217, 44); numThoiGian.TabIndex = 2;
            numThoiGian.Maximum = 600; numThoiGian.Minimum = 1; numThoiGian.Value = 45;

            // TabControl
            tabCheDo.Alignment = TabAlignment.Top; tabCheDo.ItemSize = new Size(220, 40);
            tabCheDo.Location = new Point(67, 135); tabCheDo.Size = new Size(1200, 510); tabCheDo.TabIndex = 3;
            tabCheDo.Controls.Add(tabNgauNhien); tabCheDo.Controls.Add(tabTuChon);
            tabCheDo.TabMenuBackColor = Color.White;
            tabCheDo.TabButtonIdleState.FillColor = Color.White;
            tabCheDo.TabButtonIdleState.ForeColor = Color.FromArgb(52, 73, 94);
            tabCheDo.TabButtonSelectedState.FillColor = Color.FromArgb(41, 128, 185);
            tabCheDo.TabButtonSelectedState.ForeColor = Color.White;

            // Tab 1
            tabNgauNhien.Text = "Tạo ngẫu nhiên"; tabNgauNhien.BackColor = Color.FromArgb(245, 246, 250);
            tabNgauNhien.Controls.Add(guna2Panel1); tabNgauNhien.Controls.Add(btnTaoDe);
            guna2Panel1.BackColor = Color.White; guna2Panel1.BorderColor = Color.LightGray; guna2Panel1.BorderThickness = 1;
            guna2Panel1.Location = new Point(0, 10); guna2Panel1.Size = new Size(1190, 246);
            guna2Panel1.Controls.AddRange(new Control[] { lblTieuDeCauHoi, lblDe, numDe, lblTrungBinh, numTrungBinh, lblKho, numKho, lblSoCauHienCo });

            lblTieuDeCauHoi.AutoSize = true; lblTieuDeCauHoi.Location = new Point(27, 12); lblTieuDeCauHoi.Text = "CẤU HÌNH SỐ LƯỢNG CÂU";
            lblTieuDeCauHoi.Font = new Font("Segoe UI", 12F, FontStyle.Bold); lblTieuDeCauHoi.ForeColor = Color.FromArgb(41, 128, 185);
            lblDe.AutoSize = true; lblDe.Location = new Point(67, 74); lblDe.Text = "Số câu dễ:"; lblDe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTrungBinh.AutoSize = true; lblTrungBinh.Location = new Point(67, 135); lblTrungBinh.Text = "Số câu TB:"; lblTrungBinh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKho.AutoSize = true; lblKho.Location = new Point(67, 197); lblKho.Text = "Số câu khó:"; lblKho.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            numDe.BackColor = Color.Transparent; numDe.BorderRadius = 5; numDe.Location = new Point(200, 62); numDe.Size = new Size(267, 44);
            numTrungBinh.BackColor = Color.Transparent; numTrungBinh.BorderRadius = 5; numTrungBinh.Location = new Point(200, 123); numTrungBinh.Size = new Size(267, 44);
            numKho.BackColor = Color.Transparent; numKho.BorderRadius = 5; numKho.Location = new Point(200, 185); numKho.Size = new Size(267, 44);
            lblSoCauHienCo.AutoSize = true; lblSoCauHienCo.Location = new Point(533, 86);
            lblSoCauHienCo.Font = new Font("Segoe UI", 10F, FontStyle.Italic); lblSoCauHienCo.ForeColor = Color.FromArgb(127, 140, 141);
            lblSoCauHienCo.Text = "Số câu hiện có trong ngân hàng:\n- Dễ: 0 câu\n- Trung bình: 0 câu\n- Khó: 0 câu";

            btnTaoDe.BorderRadius = 8; btnTaoDe.FillColor = Color.FromArgb(46, 204, 113); btnTaoDe.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnTaoDe.Location = new Point(330, 290); btnTaoDe.Size = new Size(533, 62); btnTaoDe.Text = "TẠO ĐỀ NGẪU NHIÊN";
            btnTaoDe.Click += new System.EventHandler(btnTaoDe_Click);

            // Tab 2
            tabTuChon.Text = "Tự chọn câu hỏi"; tabTuChon.BackColor = Color.FromArgb(245, 246, 250);
            tabTuChon.Controls.Add(dgvChonCauHoi); tabTuChon.Controls.Add(btnTaoDeThuCong);

            dgvChonCauHoi.Location = new Point(0, 10); dgvChonCauHoi.Size = new Size(1190, 375);
            dgvChonCauHoi.AllowUserToAddRows = false; dgvChonCauHoi.AllowUserToDeleteRows = false;
            dgvChonCauHoi.RowHeadersVisible = false; dgvChonCauHoi.ColumnHeadersHeight = 40; dgvChonCauHoi.RowTemplate.Height = 35;
            dgvChonCauHoi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChonCauHoi.Columns.AddRange(new DataGridViewColumn[] { colChon, colMaCH, colNoiDung, colDoKho, colLoai });
            dgvChonCauHoi.CurrentCellDirtyStateChanged += new System.EventHandler(dgvChonCauHoi_CurrentCellDirtyStateChanged);
            colChon.Name = "colChon"; colChon.HeaderText = "Chọn"; colChon.FillWeight = 8;
            colMaCH.Name = "colMaCH"; colMaCH.HeaderText = "Mã CH"; colMaCH.FillWeight = 12; colMaCH.ReadOnly = true;
            colNoiDung.Name = "colNoiDung"; colNoiDung.HeaderText = "Nội dung"; colNoiDung.FillWeight = 54; colNoiDung.ReadOnly = true;
            colDoKho.Name = "colDoKho"; colDoKho.HeaderText = "Độ khó"; colDoKho.FillWeight = 12; colDoKho.ReadOnly = true;
            colLoai.Name = "colLoai"; colLoai.HeaderText = "Loại"; colLoai.FillWeight = 14; colLoai.ReadOnly = true;

            btnTaoDeThuCong.BorderRadius = 8; btnTaoDeThuCong.FillColor = Color.FromArgb(41, 128, 185); btnTaoDeThuCong.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnTaoDeThuCong.Location = new Point(330, 395); btnTaoDeThuCong.Size = new Size(533, 55); btnTaoDeThuCong.Text = "TẠO ĐỀ TỪ CÂU ĐÃ CHỌN";
            btnTaoDeThuCong.Click += new System.EventHandler(btnTaoDeThuCong_Click);

            // Form
            AutoScaleDimensions = new SizeF(8F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1333, 738);
            Controls.Add(pnlMain); Controls.Add(pnlTop);
            FormBorderStyle = FormBorderStyle.None;
            Name = "TaoDeThi";
            Text = "Tạo đề thi";
            Load += new System.EventHandler(TaoDeThi_Load);
            ((System.ComponentModel.ISupportInitialize)(dgvChonCauHoi)).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Guna2Panel pnlTop, pnlMain, guna2Panel1;
        private Label lblTitle, lblTieuDeThongTin, lblMonHoc, lblTenDe, lblThoiGian, lblTieuDeCauHoi, lblDe, lblTrungBinh, lblKho, lblSoCauHienCo;
        private Guna2ComboBox cboMonHoc;
        private Guna2TextBox txtTenDe;
        private Guna2NumericUpDown numThoiGian, numDe, numTrungBinh, numKho;
        private Guna2Button btnTaoDe, btnTaoDeThuCong;
        private Guna2TabControl tabCheDo;
        private TabPage tabNgauNhien, tabTuChon;
        private Guna2DataGridView dgvChonCauHoi;
        private DataGridViewCheckBoxColumn colChon;
        private DataGridViewTextBoxColumn colMaCH, colNoiDung, colDoKho, colLoai;
    }
}
