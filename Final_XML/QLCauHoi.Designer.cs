using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Final_XML
{
    partial class QLCauHoi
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
            components = new System.ComponentModel.Container();
            pnlTop = new Guna2Panel(); pnlSearch = new Guna2Panel(); pnlLeft = new Guna2Panel();
            pnlRight = new Guna2Panel(); pnlDapAn = new Guna2Panel(); pnlLoaiCauHoi = new Guna2Panel();
            lblTitle = new Label(); lblMaCauHoi = new Label(); lblLoaiCauHoi = new Label();
            lblNoiDung = new Label(); lblDoKho = new Label(); lblMonHoc = new Label(); lblDapAn = new Label();
            txtTimKiem = new Guna2TextBox(); txtMaCauHoi = new Guna2TextBox(); txtNoiDung = new Guna2TextBox();
            txtDapAnA = new Guna2TextBox(); txtDapAnB = new Guna2TextBox(); txtDapAnC = new Guna2TextBox(); txtDapAnD = new Guna2TextBox();
            cboLocMon = new Guna2ComboBox(); cboDoKho = new Guna2ComboBox(); cboMonHoc = new Guna2ComboBox();
            btnTimKiem = new Guna2Button(); btnThem = new Guna2Button(); btnSua = new Guna2Button();
            btnXoa = new Guna2Button(); btnLamMoi = new Guna2Button();
            rdA = new Guna2RadioButton(); rdB = new Guna2RadioButton(); rdC = new Guna2RadioButton(); rdD = new Guna2RadioButton();
            rdTracNghiem = new Guna2RadioButton(); rdTuLuan = new Guna2RadioButton();
            dgvCauHoi = new Guna2DataGridView();
            ((System.ComponentModel.ISupportInitialize)(dgvCauHoi)).BeginInit();
            SuspendLayout();

            // Tiêu đề
            pnlTop.BackColor = Color.White; pnlTop.Dock = DockStyle.Top; pnlTop.Size = new Size(1200, 60);
            pnlTop.Controls.Add(lblTitle);
            lblTitle.AutoSize = true; lblTitle.Location = new Point(20, 15); lblTitle.Text = "QUẢN LÝ CÂU HỎI";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(52, 73, 94);

            // Tìm kiếm
            pnlSearch.BackColor = Color.FromArgb(245, 246, 250); pnlSearch.Dock = DockStyle.Top; pnlSearch.Size = new Size(720, 60);
            pnlSearch.Controls.Add(btnTimKiem); pnlSearch.Controls.Add(cboLocMon); pnlSearch.Controls.Add(txtTimKiem);
            txtTimKiem.BorderColor = Color.LightGray; txtTimKiem.BorderRadius = 5; txtTimKiem.Font = new Font("Segoe UI", 10F);
            txtTimKiem.Location = new Point(20, 12); txtTimKiem.Size = new Size(350, 36); txtTimKiem.TabIndex = 0;
            txtTimKiem.PlaceholderText = "Nhập nội dung cần tìm...";
            cboLocMon.BorderRadius = 5; cboLocMon.DropDownStyle = ComboBoxStyle.DropDownList; cboLocMon.Font = new Font("Segoe UI", 10F);
            cboLocMon.ItemHeight = 30; cboLocMon.Location = new Point(390, 12); cboLocMon.Size = new Size(180, 36); cboLocMon.TabIndex = 1;
            btnTimKiem.BorderRadius = 5; btnTimKiem.FillColor = Color.FromArgb(41, 128, 185); btnTimKiem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTimKiem.Location = new Point(580, 12); btnTimKiem.Size = new Size(120, 36); btnTimKiem.TabIndex = 2; btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.Click += new System.EventHandler(btnTimKiem_Click);

            // Cột trái
            pnlLeft.AutoScroll = true; pnlLeft.BackColor = Color.FromArgb(245, 246, 250);
            pnlLeft.Dock = DockStyle.Left; pnlLeft.Size = new Size(480, 690);
            pnlLeft.Controls.AddRange(new Control[] { lblMaCauHoi, txtMaCauHoi, pnlLoaiCauHoi, lblNoiDung, txtNoiDung,
                lblDoKho, cboDoKho, lblMonHoc, cboMonHoc, lblDapAn, pnlDapAn, btnThem, btnSua, btnXoa, btnLamMoi });

            lblMaCauHoi.AutoSize = true; lblMaCauHoi.Location = new Point(16, 0); lblMaCauHoi.Text = "Mã câu hỏi:";
            lblMaCauHoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold); lblMaCauHoi.ForeColor = Color.FromArgb(52, 73, 94);
            txtMaCauHoi.BorderColor = Color.LightGray; txtMaCauHoi.BorderRadius = 5; txtMaCauHoi.Font = new Font("Segoe UI", 10F);
            txtMaCauHoi.Location = new Point(20, 30); txtMaCauHoi.Size = new Size(200, 36); txtMaCauHoi.TabIndex = 1;
            txtMaCauHoi.PlaceholderText = "VD: CH001";

            // Loại câu hỏi
            pnlLoaiCauHoi.Location = new Point(16, 72); pnlLoaiCauHoi.Size = new Size(444, 40); pnlLoaiCauHoi.TabIndex = 2;
            pnlLoaiCauHoi.Controls.AddRange(new Control[] { lblLoaiCauHoi, rdTracNghiem, rdTuLuan });
            lblLoaiCauHoi.AutoSize = true; lblLoaiCauHoi.Location = new Point(0, 10); lblLoaiCauHoi.Text = "Loại câu hỏi:";
            lblLoaiCauHoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold); lblLoaiCauHoi.ForeColor = Color.FromArgb(52, 73, 94);
            rdTracNghiem.AutoSize = true; rdTracNghiem.Checked = true; rdTracNghiem.Location = new Point(130, 9);
            rdTracNghiem.Font = new Font("Segoe UI", 10F); rdTracNghiem.TabIndex = 0; rdTracNghiem.Text = "Trắc nghiệm";
            rdTuLuan.AutoSize = true; rdTuLuan.Location = new Point(280, 9);
            rdTuLuan.Font = new Font("Segoe UI", 10F); rdTuLuan.TabIndex = 1; rdTuLuan.Text = "Tự luận";

            lblNoiDung.AutoSize = true; lblNoiDung.Location = new Point(16, 120); lblNoiDung.Text = "Nội dung:";
            lblNoiDung.Font = new Font("Segoe UI", 10F, FontStyle.Bold); lblNoiDung.ForeColor = Color.FromArgb(52, 73, 94);
            txtNoiDung.BorderColor = Color.LightGray; txtNoiDung.BorderRadius = 5; txtNoiDung.Font = new Font("Segoe UI", 10F);
            txtNoiDung.Location = new Point(20, 150); txtNoiDung.Size = new Size(440, 80); txtNoiDung.TabIndex = 3;
            txtNoiDung.Multiline = true; txtNoiDung.PlaceholderText = "Nhập nội dung câu hỏi...";

            lblDoKho.AutoSize = true; lblDoKho.Location = new Point(16, 240); lblDoKho.Text = "Độ khó:";
            lblDoKho.Font = new Font("Segoe UI", 10F, FontStyle.Bold); lblDoKho.ForeColor = Color.FromArgb(52, 73, 94);
            cboDoKho.BorderRadius = 5; cboDoKho.DropDownStyle = ComboBoxStyle.DropDownList; cboDoKho.Font = new Font("Segoe UI", 10F);
            cboDoKho.ItemHeight = 30; cboDoKho.Location = new Point(20, 270); cboDoKho.Size = new Size(210, 36); cboDoKho.TabIndex = 5;
            lblMonHoc.AutoSize = true; lblMonHoc.Location = new Point(246, 240); lblMonHoc.Text = "Môn học:";
            lblMonHoc.Font = new Font("Segoe UI", 10F, FontStyle.Bold); lblMonHoc.ForeColor = Color.FromArgb(52, 73, 94);
            cboMonHoc.BorderRadius = 5; cboMonHoc.DropDownStyle = ComboBoxStyle.DropDownList; cboMonHoc.Font = new Font("Segoe UI", 10F);
            cboMonHoc.ItemHeight = 30; cboMonHoc.Location = new Point(250, 270); cboMonHoc.Size = new Size(210, 36); cboMonHoc.TabIndex = 6;

            // Đáp án
            lblDapAn.AutoSize = true; lblDapAn.Location = new Point(16, 310); lblDapAn.Text = "Đáp án (Tích chọn đáp án đúng):";
            lblDapAn.Font = new Font("Segoe UI", 10F, FontStyle.Bold); lblDapAn.ForeColor = Color.FromArgb(52, 73, 94);
            pnlDapAn.Location = new Point(20, 330); pnlDapAn.Size = new Size(440, 200); pnlDapAn.TabIndex = 7;
            pnlDapAn.Controls.AddRange(new Control[] { rdA, txtDapAnA, rdB, txtDapAnB, rdC, txtDapAnC, rdD, txtDapAnD });

            rdA.AutoSize = true; rdA.Location = new Point(10, 16); rdA.Font = new Font("Segoe UI", 10F, FontStyle.Bold); rdA.Text = "A";
            rdB.AutoSize = true; rdB.Location = new Point(10, 66); rdB.Font = new Font("Segoe UI", 10F, FontStyle.Bold); rdB.Text = "B";
            rdC.AutoSize = true; rdC.Location = new Point(10, 116); rdC.Font = new Font("Segoe UI", 10F, FontStyle.Bold); rdC.Text = "C";
            rdD.AutoSize = true; rdD.Location = new Point(10, 166); rdD.Font = new Font("Segoe UI", 10F, FontStyle.Bold); rdD.Text = "D";

            txtDapAnA.BorderColor = Color.LightGray; txtDapAnA.BorderRadius = 5; txtDapAnA.Font = new Font("Segoe UI", 10F);
            txtDapAnA.Location = new Point(50, 10); txtDapAnA.Size = new Size(380, 36); txtDapAnA.PlaceholderText = "Nhập đáp án A...";
            txtDapAnB.BorderColor = Color.LightGray; txtDapAnB.BorderRadius = 5; txtDapAnB.Font = new Font("Segoe UI", 10F);
            txtDapAnB.Location = new Point(50, 60); txtDapAnB.Size = new Size(380, 36); txtDapAnB.PlaceholderText = "Nhập đáp án B...";
            txtDapAnC.BorderColor = Color.LightGray; txtDapAnC.BorderRadius = 5; txtDapAnC.Font = new Font("Segoe UI", 10F);
            txtDapAnC.Location = new Point(50, 110); txtDapAnC.Size = new Size(380, 36); txtDapAnC.PlaceholderText = "Nhập đáp án C...";
            txtDapAnD.BorderColor = Color.LightGray; txtDapAnD.BorderRadius = 5; txtDapAnD.Font = new Font("Segoe UI", 10F);
            txtDapAnD.Location = new Point(50, 160); txtDapAnD.Size = new Size(380, 36); txtDapAnD.PlaceholderText = "Nhập đáp án D...";

            // Các nút
            btnThem.BorderRadius = 5; btnThem.FillColor = Color.FromArgb(46, 204, 113); btnThem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThem.Location = new Point(20, 530); btnThem.Size = new Size(210, 40); btnThem.TabIndex = 8; btnThem.Text = "Thêm";
            btnThem.Click += new System.EventHandler(btnThem_Click);
            btnSua.BorderRadius = 5; btnSua.FillColor = Color.FromArgb(241, 196, 15); btnSua.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSua.Location = new Point(250, 530); btnSua.Size = new Size(210, 40); btnSua.TabIndex = 9; btnSua.Text = "Sửa";
            btnSua.Click += new System.EventHandler(btnSua_Click);
            btnXoa.BorderRadius = 5; btnXoa.FillColor = Color.FromArgb(231, 76, 60); btnXoa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnXoa.Location = new Point(20, 580); btnXoa.Size = new Size(440, 40); btnXoa.TabIndex = 10; btnXoa.Text = "Xóa";
            btnXoa.Click += new System.EventHandler(btnXoa_Click);
            btnLamMoi.BorderRadius = 5; btnLamMoi.FillColor = Color.FromArgb(127, 140, 141); btnLamMoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLamMoi.Location = new Point(20, 630); btnLamMoi.Size = new Size(440, 40); btnLamMoi.TabIndex = 11; btnLamMoi.Text = "Làm mới";
            btnLamMoi.Click += new System.EventHandler(btnLamMoi_Click);

            // Bảng câu hỏi
            pnlRight.BackColor = Color.White; pnlRight.Dock = DockStyle.Fill; pnlRight.Controls.Add(dgvCauHoi);
            dgvCauHoi.AllowUserToAddRows = false; dgvCauHoi.AllowUserToDeleteRows = false; dgvCauHoi.AllowUserToResizeRows = false;
            dgvCauHoi.BackgroundColor = Color.White; dgvCauHoi.BorderStyle = BorderStyle.None;
            dgvCauHoi.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvCauHoi.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dgvCauHoi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCauHoi.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvCauHoi.ColumnHeadersHeight = 40; dgvCauHoi.Dock = DockStyle.Fill; dgvCauHoi.EnableHeadersVisualStyles = false;
            dgvCauHoi.GridColor = Color.FromArgb(231, 229, 255); dgvCauHoi.ReadOnly = true;
            dgvCauHoi.RowHeadersVisible = false; dgvCauHoi.RowTemplate.Height = 35;
            dgvCauHoi.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvCauHoi.ThemeStyle.AlternatingRowsStyle.Font = new Font("Segoe UI", 10F);
            dgvCauHoi.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgvCauHoi.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvCauHoi.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvCauHoi.ThemeStyle.HeaderStyle.Height = 40;
            dgvCauHoi.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 10F);
            dgvCauHoi.ThemeStyle.RowsStyle.Height = 35;
            dgvCauHoi.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvCauHoi.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dgvCauHoi.CellClick += new DataGridViewCellEventHandler(dgvCauHoi_CellClick);

            // Form
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 750);
            Controls.Add(pnlRight); Controls.Add(pnlSearch); Controls.Add(pnlLeft); Controls.Add(pnlTop);
            FormBorderStyle = FormBorderStyle.None;
            Name = "QLCauHoi";
            Text = "Quản lý Câu hỏi";
            Load += new System.EventHandler(QLCauHoi_Load);
            ((System.ComponentModel.ISupportInitialize)(dgvCauHoi)).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Guna2Panel pnlTop, pnlSearch, pnlLeft, pnlRight, pnlDapAn, pnlLoaiCauHoi;
        private Label lblTitle, lblMaCauHoi, lblLoaiCauHoi, lblNoiDung, lblDoKho, lblMonHoc, lblDapAn;
        private Guna2TextBox txtTimKiem, txtMaCauHoi, txtNoiDung, txtDapAnA, txtDapAnB, txtDapAnC, txtDapAnD;
        private Guna2ComboBox cboLocMon, cboDoKho, cboMonHoc;
        private Guna2Button btnTimKiem, btnThem, btnSua, btnXoa, btnLamMoi;
        private Guna2RadioButton rdA, rdB, rdC, rdD, rdTracNghiem, rdTuLuan;
        private Guna2DataGridView dgvCauHoi;
    }
}