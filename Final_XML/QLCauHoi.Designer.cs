namespace Final_XML
{
    partial class QLCauHoi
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
            this.pnlTop = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlSearch = new Guna.UI2.WinForms.Guna2Panel();
            this.btnTimKiem = new Guna.UI2.WinForms.Guna2Button();
            this.cboLocMon = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtTimKiem = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlLeft = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlDapAn = new Guna.UI2.WinForms.Guna2Panel();
            this.rdD = new Guna.UI2.WinForms.Guna2RadioButton();
            this.rdC = new Guna.UI2.WinForms.Guna2RadioButton();
            this.rdB = new Guna.UI2.WinForms.Guna2RadioButton();
            this.rdA = new Guna.UI2.WinForms.Guna2RadioButton();
            this.txtDapAnD = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtDapAnC = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtDapAnB = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtDapAnA = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblDapAn = new System.Windows.Forms.Label();
            this.btnLamMoi = new Guna.UI2.WinForms.Guna2Button();
            this.btnXoa = new Guna.UI2.WinForms.Guna2Button();
            this.btnSua = new Guna.UI2.WinForms.Guna2Button();
            this.btnThem = new Guna.UI2.WinForms.Guna2Button();
            this.cboMonHoc = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblMonHoc = new System.Windows.Forms.Label();
            this.cboDoKho = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblDoKho = new System.Windows.Forms.Label();
            this.txtNoiDung = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblNoiDung = new System.Windows.Forms.Label();
            this.txtMaCauHoi = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblMaCauHoi = new System.Windows.Forms.Label();
            this.pnlRight = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvCauHoi = new Guna.UI2.WinForms.Guna2DataGridView();
            this.pnlTop.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlDapAn.SuspendLayout();
            this.pnlRight.SuspendLayout();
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
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(246, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ CÂU HỎI";
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.pnlSearch.Controls.Add(this.btnTimKiem);
            this.pnlSearch.Controls.Add(this.cboLocMon);
            this.pnlSearch.Controls.Add(this.txtTimKiem);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Location = new System.Drawing.Point(480, 60);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(720, 60);
            this.pnlSearch.TabIndex = 1;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BorderRadius = 5;
            this.btnTimKiem.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(580, 12);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(120, 36);
            this.btnTimKiem.TabIndex = 2;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // cboLocMon
            // 
            this.cboLocMon.BackColor = System.Drawing.Color.Transparent;
            this.cboLocMon.BorderColor = System.Drawing.Color.LightGray;
            this.cboLocMon.BorderRadius = 5;
            this.cboLocMon.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboLocMon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocMon.FillColor = System.Drawing.Color.White;
            this.cboLocMon.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.cboLocMon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboLocMon.ItemHeight = 30;
            this.cboLocMon.Location = new System.Drawing.Point(390, 12);
            this.cboLocMon.Name = "cboLocMon";
            this.cboLocMon.Size = new System.Drawing.Size(180, 36);
            this.cboLocMon.TabIndex = 1;
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.BorderColor = System.Drawing.Color.LightGray;
            this.txtTimKiem.BorderRadius = 5;
            this.txtTimKiem.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTimKiem.DefaultText = "";
            this.txtTimKiem.FillColor = System.Drawing.Color.White;
            this.txtTimKiem.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimKiem.Location = new System.Drawing.Point(20, 12);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.PlaceholderText = "Nhập nội dung cần tìm...";
            this.txtTimKiem.Size = new System.Drawing.Size(350, 36);
            this.txtTimKiem.TabIndex = 0;
            // 
            // pnlLeft
            // 
            this.pnlLeft.AutoScroll = true;
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.pnlLeft.Controls.Add(this.pnlDapAn);
            this.pnlLeft.Controls.Add(this.btnLamMoi);
            this.pnlLeft.Controls.Add(this.btnXoa);
            this.pnlLeft.Controls.Add(this.btnSua);
            this.pnlLeft.Controls.Add(this.btnThem);
            this.pnlLeft.Controls.Add(this.cboMonHoc);
            this.pnlLeft.Controls.Add(this.lblMonHoc);
            this.pnlLeft.Controls.Add(this.cboDoKho);
            this.pnlLeft.Controls.Add(this.lblDoKho);
            this.pnlLeft.Controls.Add(this.txtNoiDung);
            this.pnlLeft.Controls.Add(this.lblNoiDung);
            this.pnlLeft.Controls.Add(this.txtMaCauHoi);
            this.pnlLeft.Controls.Add(this.lblMaCauHoi);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 60);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(480, 660);
            this.pnlLeft.TabIndex = 2;
            // 
            // pnlDapAn
            // 
            this.pnlDapAn.Controls.Add(this.rdD);
            this.pnlDapAn.Controls.Add(this.rdC);
            this.pnlDapAn.Controls.Add(this.rdB);
            this.pnlDapAn.Controls.Add(this.rdA);
            this.pnlDapAn.Controls.Add(this.txtDapAnD);
            this.pnlDapAn.Controls.Add(this.txtDapAnC);
            this.pnlDapAn.Controls.Add(this.txtDapAnB);
            this.pnlDapAn.Controls.Add(this.txtDapAnA);
            this.pnlDapAn.Controls.Add(this.lblDapAn);
            this.pnlDapAn.Location = new System.Drawing.Point(20, 280);
            this.pnlDapAn.Name = "pnlDapAn";
            this.pnlDapAn.Size = new System.Drawing.Size(440, 200);
            this.pnlDapAn.TabIndex = 12;
            // 
            // rdD
            // 
            this.rdD.AutoSize = true;
            this.rdD.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.rdD.CheckedState.BorderThickness = 0;
            this.rdD.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.rdD.CheckedState.InnerColor = System.Drawing.Color.White;
            this.rdD.CheckedState.InnerOffset = -4;
            this.rdD.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rdD.Location = new System.Drawing.Point(10, 166);
            this.rdD.Name = "rdD";
            this.rdD.Size = new System.Drawing.Size(38, 23);
            this.rdD.TabIndex = 8;
            this.rdD.Text = "D";
            this.rdD.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.rdD.UncheckedState.BorderThickness = 2;
            this.rdD.UncheckedState.FillColor = System.Drawing.Color.Transparent;
            this.rdD.UncheckedState.InnerColor = System.Drawing.Color.Transparent;
            // 
            // rdC
            // 
            this.rdC.AutoSize = true;
            this.rdC.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.rdC.CheckedState.BorderThickness = 0;
            this.rdC.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.rdC.CheckedState.InnerColor = System.Drawing.Color.White;
            this.rdC.CheckedState.InnerOffset = -4;
            this.rdC.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rdC.Location = new System.Drawing.Point(10, 116);
            this.rdC.Name = "rdC";
            this.rdC.Size = new System.Drawing.Size(37, 23);
            this.rdC.TabIndex = 7;
            this.rdC.Text = "C";
            this.rdC.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.rdC.UncheckedState.BorderThickness = 2;
            this.rdC.UncheckedState.FillColor = System.Drawing.Color.Transparent;
            this.rdC.UncheckedState.InnerColor = System.Drawing.Color.Transparent;
            // 
            // rdB
            // 
            this.rdB.AutoSize = true;
            this.rdB.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.rdB.CheckedState.BorderThickness = 0;
            this.rdB.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.rdB.CheckedState.InnerColor = System.Drawing.Color.White;
            this.rdB.CheckedState.InnerOffset = -4;
            this.rdB.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rdB.Location = new System.Drawing.Point(10, 66);
            this.rdB.Name = "rdB";
            this.rdB.Size = new System.Drawing.Size(37, 23);
            this.rdB.TabIndex = 6;
            this.rdB.Text = "B";
            this.rdB.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.rdB.UncheckedState.BorderThickness = 2;
            this.rdB.UncheckedState.FillColor = System.Drawing.Color.Transparent;
            this.rdB.UncheckedState.InnerColor = System.Drawing.Color.Transparent;
            // 
            // rdA
            // 
            this.rdA.AutoSize = true;
            this.rdA.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.rdA.CheckedState.BorderThickness = 0;
            this.rdA.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.rdA.CheckedState.InnerColor = System.Drawing.Color.White;
            this.rdA.CheckedState.InnerOffset = -4;
            this.rdA.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rdA.Location = new System.Drawing.Point(10, 16);
            this.rdA.Name = "rdA";
            this.rdA.Size = new System.Drawing.Size(38, 23);
            this.rdA.TabIndex = 5;
            this.rdA.Text = "A";
            this.rdA.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.rdA.UncheckedState.BorderThickness = 2;
            this.rdA.UncheckedState.FillColor = System.Drawing.Color.Transparent;
            this.rdA.UncheckedState.InnerColor = System.Drawing.Color.Transparent;
            // 
            // txtDapAnD
            // 
            this.txtDapAnD.BorderColor = System.Drawing.Color.LightGray;
            this.txtDapAnD.BorderRadius = 5;
            this.txtDapAnD.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDapAnD.DefaultText = "";
            this.txtDapAnD.FillColor = System.Drawing.Color.White;
            this.txtDapAnD.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.txtDapAnD.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDapAnD.Location = new System.Drawing.Point(50, 160);
            this.txtDapAnD.Name = "txtDapAnD";
            this.txtDapAnD.PlaceholderText = "Nhập đáp án D...";
            this.txtDapAnD.Size = new System.Drawing.Size(380, 36);
            this.txtDapAnD.TabIndex = 4;
            // 
            // txtDapAnC
            // 
            this.txtDapAnC.BorderColor = System.Drawing.Color.LightGray;
            this.txtDapAnC.BorderRadius = 5;
            this.txtDapAnC.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDapAnC.DefaultText = "";
            this.txtDapAnC.FillColor = System.Drawing.Color.White;
            this.txtDapAnC.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.txtDapAnC.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDapAnC.Location = new System.Drawing.Point(50, 110);
            this.txtDapAnC.Name = "txtDapAnC";
            this.txtDapAnC.PlaceholderText = "Nhập đáp án C...";
            this.txtDapAnC.Size = new System.Drawing.Size(380, 36);
            this.txtDapAnC.TabIndex = 3;
            // 
            // txtDapAnB
            // 
            this.txtDapAnB.BorderColor = System.Drawing.Color.LightGray;
            this.txtDapAnB.BorderRadius = 5;
            this.txtDapAnB.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDapAnB.DefaultText = "";
            this.txtDapAnB.FillColor = System.Drawing.Color.White;
            this.txtDapAnB.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.txtDapAnB.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDapAnB.Location = new System.Drawing.Point(50, 60);
            this.txtDapAnB.Name = "txtDapAnB";
            this.txtDapAnB.PlaceholderText = "Nhập đáp án B...";
            this.txtDapAnB.Size = new System.Drawing.Size(380, 36);
            this.txtDapAnB.TabIndex = 2;
            // 
            // txtDapAnA
            // 
            this.txtDapAnA.BorderColor = System.Drawing.Color.LightGray;
            this.txtDapAnA.BorderRadius = 5;
            this.txtDapAnA.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDapAnA.DefaultText = "";
            this.txtDapAnA.FillColor = System.Drawing.Color.White;
            this.txtDapAnA.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.txtDapAnA.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDapAnA.Location = new System.Drawing.Point(50, 10);
            this.txtDapAnA.Name = "txtDapAnA";
            this.txtDapAnA.PlaceholderText = "Nhập đáp án A...";
            this.txtDapAnA.Size = new System.Drawing.Size(380, 36);
            this.txtDapAnA.TabIndex = 1;
            // 
            // lblDapAn
            // 
            this.lblDapAn.AutoSize = true;
            this.lblDapAn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDapAn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblDapAn.Location = new System.Drawing.Point(0, -20);
            this.lblDapAn.Name = "lblDapAn";
            this.lblDapAn.Size = new System.Drawing.Size(200, 19);
            this.lblDapAn.TabIndex = 0;
            this.lblDapAn.Text = "Đáp án (Tích chọn đáp án đúng):";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BorderRadius = 5;
            this.btnLamMoi.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(20, 580);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(440, 40);
            this.btnLamMoi.TabIndex = 11;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BorderRadius = 5;
            this.btnXoa.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(20, 530);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(440, 40);
            this.btnXoa.TabIndex = 10;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.BorderRadius = 5;
            this.btnSua.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(250, 480);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(210, 40);
            this.btnSua.TabIndex = 9;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThem
            // 
            this.btnThem.BorderRadius = 5;
            this.btnThem.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(20, 480);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(210, 40);
            this.btnThem.TabIndex = 8;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // cboMonHoc
            // 
            this.cboMonHoc.BackColor = System.Drawing.Color.Transparent;
            this.cboMonHoc.BorderColor = System.Drawing.Color.LightGray;
            this.cboMonHoc.BorderRadius = 5;
            this.cboMonHoc.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboMonHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMonHoc.FillColor = System.Drawing.Color.White;
            this.cboMonHoc.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.cboMonHoc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboMonHoc.ItemHeight = 30;
            this.cboMonHoc.Location = new System.Drawing.Point(250, 220);
            this.cboMonHoc.Name = "cboMonHoc";
            this.cboMonHoc.Size = new System.Drawing.Size(210, 36);
            this.cboMonHoc.TabIndex = 7;
            // 
            // lblMonHoc
            // 
            this.lblMonHoc.AutoSize = true;
            this.lblMonHoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMonHoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblMonHoc.Location = new System.Drawing.Point(246, 190);
            this.lblMonHoc.Name = "lblMonHoc";
            this.lblMonHoc.Size = new System.Drawing.Size(71, 19);
            this.lblMonHoc.TabIndex = 6;
            this.lblMonHoc.Text = "Môn học:";
            // 
            // cboDoKho
            // 
            this.cboDoKho.BackColor = System.Drawing.Color.Transparent;
            this.cboDoKho.BorderColor = System.Drawing.Color.LightGray;
            this.cboDoKho.BorderRadius = 5;
            this.cboDoKho.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboDoKho.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDoKho.FillColor = System.Drawing.Color.White;
            this.cboDoKho.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.cboDoKho.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboDoKho.ItemHeight = 30;
            this.cboDoKho.Location = new System.Drawing.Point(20, 220);
            this.cboDoKho.Name = "cboDoKho";
            this.cboDoKho.Size = new System.Drawing.Size(210, 36);
            this.cboDoKho.TabIndex = 5;
            // 
            // lblDoKho
            // 
            this.lblDoKho.AutoSize = true;
            this.lblDoKho.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDoKho.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblDoKho.Location = new System.Drawing.Point(16, 190);
            this.lblDoKho.Name = "lblDoKho";
            this.lblDoKho.Size = new System.Drawing.Size(59, 19);
            this.lblDoKho.TabIndex = 4;
            this.lblDoKho.Text = "Độ khó:";
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.BorderColor = System.Drawing.Color.LightGray;
            this.txtNoiDung.BorderRadius = 5;
            this.txtNoiDung.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNoiDung.DefaultText = "";
            this.txtNoiDung.FillColor = System.Drawing.Color.White;
            this.txtNoiDung.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.txtNoiDung.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNoiDung.Location = new System.Drawing.Point(20, 100);
            this.txtNoiDung.Multiline = true;
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.PlaceholderText = "Nhập nội dung câu hỏi...";
            this.txtNoiDung.Size = new System.Drawing.Size(440, 80);
            this.txtNoiDung.TabIndex = 3;
            // 
            // lblNoiDung
            // 
            this.lblNoiDung.AutoSize = true;
            this.lblNoiDung.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNoiDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblNoiDung.Location = new System.Drawing.Point(16, 70);
            this.lblNoiDung.Name = "lblNoiDung";
            this.lblNoiDung.Size = new System.Drawing.Size(74, 19);
            this.lblNoiDung.TabIndex = 2;
            this.lblNoiDung.Text = "Nội dung:";
            // 
            // txtMaCauHoi
            // 
            this.txtMaCauHoi.BorderColor = System.Drawing.Color.LightGray;
            this.txtMaCauHoi.BorderRadius = 5;
            this.txtMaCauHoi.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMaCauHoi.DefaultText = "";
            this.txtMaCauHoi.FillColor = System.Drawing.Color.White;
            this.txtMaCauHoi.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.txtMaCauHoi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMaCauHoi.Location = new System.Drawing.Point(20, 30);
            this.txtMaCauHoi.Name = "txtMaCauHoi";
            this.txtMaCauHoi.PlaceholderText = "VD: CH001";
            this.txtMaCauHoi.Size = new System.Drawing.Size(200, 36);
            this.txtMaCauHoi.TabIndex = 1;
            // 
            // lblMaCauHoi
            // 
            this.lblMaCauHoi.AutoSize = true;
            this.lblMaCauHoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMaCauHoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblMaCauHoi.Location = new System.Drawing.Point(16, 0);
            this.lblMaCauHoi.Name = "lblMaCauHoi";
            this.lblMaCauHoi.Size = new System.Drawing.Size(85, 19);
            this.lblMaCauHoi.TabIndex = 0;
            this.lblMaCauHoi.Text = "Mã câu hỏi:";
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.dgvCauHoi);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(480, 120);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(720, 600);
            this.pnlRight.TabIndex = 3;
            // 
            // dgvCauHoi
            // 
            this.dgvCauHoi.AllowUserToAddRows = false;
            this.dgvCauHoi.AllowUserToDeleteRows = false;
            this.dgvCauHoi.AllowUserToResizeRows = false;
            this.dgvCauHoi.BackgroundColor = System.Drawing.Color.White;
            this.dgvCauHoi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCauHoi.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvCauHoi.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.dgvCauHoi.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvCauHoi.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvCauHoi.ColumnHeadersHeight = 40;
            this.dgvCauHoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCauHoi.EnableHeadersVisualStyles = false;
            this.dgvCauHoi.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvCauHoi.Location = new System.Drawing.Point(0, 0);
            this.dgvCauHoi.Name = "dgvCauHoi";
            this.dgvCauHoi.ReadOnly = true;
            this.dgvCauHoi.RowHeadersVisible = false;
            this.dgvCauHoi.RowTemplate.Height = 35;
            this.dgvCauHoi.Size = new System.Drawing.Size(720, 600);
            this.dgvCauHoi.TabIndex = 0;
            this.dgvCauHoi.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvCauHoi.ThemeStyle.AlternatingRowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvCauHoi.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvCauHoi.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvCauHoi.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvCauHoi.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvCauHoi.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvCauHoi.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvCauHoi.ThemeStyle.RowsStyle.Height = 35;
            this.dgvCauHoi.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvCauHoi.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvCauHoi.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCauHoi_CellClick);
            // 
            // QLCauHoi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "QLCauHoi";
            this.Text = "Quản lý Câu hỏi";
            this.Load += new System.EventHandler(this.QLCauHoi_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.pnlDapAn.ResumeLayout(false);
            this.pnlDapAn.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCauHoi)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlSearch;
        private Guna.UI2.WinForms.Guna2Button btnTimKiem;
        private Guna.UI2.WinForms.Guna2ComboBox cboLocMon;
        private Guna.UI2.WinForms.Guna2TextBox txtTimKiem;
        private Guna.UI2.WinForms.Guna2Panel pnlLeft;
        private Guna.UI2.WinForms.Guna2Button btnLamMoi;
        private Guna.UI2.WinForms.Guna2Button btnXoa;
        private Guna.UI2.WinForms.Guna2Button btnSua;
        private Guna.UI2.WinForms.Guna2Button btnThem;
        private Guna.UI2.WinForms.Guna2ComboBox cboMonHoc;
        private System.Windows.Forms.Label lblMonHoc;
        private Guna.UI2.WinForms.Guna2ComboBox cboDoKho;
        private System.Windows.Forms.Label lblDoKho;
        private Guna.UI2.WinForms.Guna2TextBox txtNoiDung;
        private System.Windows.Forms.Label lblNoiDung;
        private Guna.UI2.WinForms.Guna2TextBox txtMaCauHoi;
        private System.Windows.Forms.Label lblMaCauHoi;
        private Guna.UI2.WinForms.Guna2Panel pnlRight;
        private Guna.UI2.WinForms.Guna2DataGridView dgvCauHoi;
        private Guna.UI2.WinForms.Guna2Panel pnlDapAn;
        private Guna.UI2.WinForms.Guna2RadioButton rdD;
        private Guna.UI2.WinForms.Guna2RadioButton rdC;
        private Guna.UI2.WinForms.Guna2RadioButton rdB;
        private Guna.UI2.WinForms.Guna2RadioButton rdA;
        private Guna.UI2.WinForms.Guna2TextBox txtDapAnD;
        private Guna.UI2.WinForms.Guna2TextBox txtDapAnC;
        private Guna.UI2.WinForms.Guna2TextBox txtDapAnB;
        private Guna.UI2.WinForms.Guna2TextBox txtDapAnA;
        private System.Windows.Forms.Label lblDapAn;
    }
}