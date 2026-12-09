using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Final_XML.DAL;
using Final_XML.Models;
using Final_XML.Helpers;

namespace Final_XML
{
    public partial class QLCauHoi : Form
    {
        private const string TracNghiem = "TracNghiem";
        private const string TuLuan = "TuLuan";

        public QLCauHoi()
        {
            InitializeComponent();
            // Chỉ cần bắt 1 nút: chọn rdTuLuan thì rdTracNghiem cũng đổi trạng thái
            rdTracNghiem.CheckedChanged += rdLoaiCauHoi_CheckedChanged;
        }

        private void QLCauHoi_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadData();

            // Phân quyền UI
            if (!NguoiDungDAL.CanDelete(Session.CurrentUser))
            {
                btnXoa.Visible = false;
                btnLamMoi.Location = btnXoa.Location; // Dời nút làm mới lên chỗ nút xóa
            }
        }

        private void rdLoaiCauHoi_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatLoaiCauHoi();
        }

        private void CapNhatLoaiCauHoi()
        {
            bool laTracNghiem = rdTracNghiem.Checked;

            txtDapAnA.Visible = txtDapAnB.Visible = txtDapAnC.Visible = laTracNghiem;
            rdA.Visible = rdB.Visible = rdC.Visible = rdD.Visible = laTracNghiem;

            // txtDapAnD được giữ lại để nhập đáp án gợi ý cho câu tự luận
            txtDapAnD.Top = laTracNghiem ? txtDapAnC.Top + (txtDapAnC.Top - txtDapAnB.Top) : txtDapAnA.Top;
            txtDapAnD.PlaceholderText = laTracNghiem ? "Nhập đáp án D..." : "Nhập đáp án gợi ý...";

            lblDapAn.Text = laTracNghiem ? "Đáp án (Tích chọn đáp án đúng):" : "Đáp án gợi ý (nếu có):";
        }

        private void LoadComboBoxes()
        {
            // Load danh sách Môn học
            var listMon = MonHocDAL.GetAll();
            cboMonHoc.DataSource = listMon;
            cboMonHoc.DisplayMember = "TenMonHoc";
            cboMonHoc.ValueMember = "MaMonHoc";

            // Load ComboBox lọc môn (thêm dòng "Tất cả")
            var listLoc = new List<MonHoc> { new MonHoc { MaMonHoc = "", TenMonHoc = "-- Tất cả môn --" } };
            listLoc.AddRange(listMon);
            cboLocMon.DataSource = listLoc;
            cboLocMon.DisplayMember = "TenMonHoc";
            cboLocMon.ValueMember = "MaMonHoc";

            // Load Độ khó
            cboDoKho.Items.Clear();
            cboDoKho.Items.Add("1 - Dễ");
            cboDoKho.Items.Add("2 - Trung bình");
            cboDoKho.Items.Add("3 - Khó");
            cboDoKho.SelectedIndex = 0;
        }

        private void LoadData(List<CauHoi> listData = null)
        {
            try
            {
                var data = listData ?? CauHoiDAL.GetAll();
                dgvCauHoi.DataSource = data;

                if (dgvCauHoi.Columns.Count > 0)
                {
                    dgvCauHoi.Columns["MaCauHoi"].HeaderText = "Mã CH";
                    dgvCauHoi.Columns["NoiDung"].HeaderText = "Nội Dung";
                    dgvCauHoi.Columns["MaMonHoc"].HeaderText = "Môn";
                    dgvCauHoi.Columns["DoKho"].HeaderText = "Độ Khó";
                    dgvCauHoi.Columns["LoaiCauHoi"].HeaderText = "Loại";

                    dgvCauHoi.Columns["DapAnA"].Visible = false;
                    dgvCauHoi.Columns["DapAnB"].Visible = false;
                    dgvCauHoi.Columns["DapAnC"].Visible = false;
                    dgvCauHoi.Columns["DapAnD"].Visible = false;
                    dgvCauHoi.Columns["DapAnDung"].Visible = false;

                    dgvCauHoi.Columns["MaCauHoi"].Width = 80;
                    dgvCauHoi.Columns["DoKho"].Width = 80;
                }
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInput()
        {
            txtMaCauHoi.Text = "";
            txtNoiDung.Text = "";
            txtDapAnA.Text = "";
            txtDapAnB.Text = "";
            txtDapAnC.Text = "";
            txtDapAnD.Text = "";
            rdA.Checked = false; rdB.Checked = false; rdC.Checked = false; rdD.Checked = false;

            rdTracNghiem.Checked = true;
            CapNhatLoaiCauHoi();

            cboDoKho.SelectedIndex = 0;
            if (cboMonHoc.Items.Count > 0) cboMonHoc.SelectedIndex = 0;

            txtMaCauHoi.ReadOnly = false;
            dgvCauHoi.ClearSelection();
        }

        private void dgvCauHoi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvCauHoi.Rows[e.RowIndex];
            txtMaCauHoi.Text = row.Cells["MaCauHoi"].Value?.ToString();
            txtNoiDung.Text = row.Cells["NoiDung"].Value?.ToString();

            // Lấy lại đầy đủ thông tin từ DAL (vì Grid đã ẩn đáp án)
            var ch = CauHoiDAL.GetAll().FirstOrDefault(x => x.MaCauHoi == txtMaCauHoi.Text);
            if (ch != null)
            {
                // Dữ liệu cũ chưa có LoaiCauHoi được xem là trắc nghiệm
                bool laTuLuan = ch.LoaiCauHoi == TuLuan;
                if (laTuLuan) rdTuLuan.Checked = true;
                else rdTracNghiem.Checked = true;

                txtDapAnA.Text = laTuLuan ? "" : ch.DapAnA;
                txtDapAnB.Text = laTuLuan ? "" : ch.DapAnB;
                txtDapAnC.Text = laTuLuan ? "" : ch.DapAnC;
                txtDapAnD.Text = laTuLuan ? (ch.DapAnDung ?? "") : ch.DapAnD;

                rdA.Checked = !laTuLuan && ch.DapAnDung == "A";
                rdB.Checked = !laTuLuan && ch.DapAnDung == "B";
                rdC.Checked = !laTuLuan && ch.DapAnDung == "C";
                rdD.Checked = !laTuLuan && ch.DapAnDung == "D";

                cboDoKho.SelectedIndex = ch.DoKho - 1;
                cboMonHoc.SelectedValue = ch.MaMonHoc;
            }
            txtMaCauHoi.ReadOnly = true;
        }

        private bool ValidateInput(bool isInsert)
        {
            if (string.IsNullOrWhiteSpace(txtMaCauHoi.Text) || string.IsNullOrWhiteSpace(txtNoiDung.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Nội dung!", "Thông báo");
                return false;
            }

            if (isInsert && !Regex.IsMatch(txtMaCauHoi.Text.Trim(), @"^CH\d{3}$"))
            {
                MessageBox.Show("Mã câu hỏi phải có định dạng CHxxx (VD: CH001)!", "Thông báo");
                return false;
            }

            if (txtNoiDung.Text.Length > 500)
            {
                MessageBox.Show("Nội dung không vượt quá 500 ký tự!", "Thông báo");
                return false;
            }

            if (!rdTracNghiem.Checked)
            {
                if (txtDapAnD.Text.Length > 500)
                {
                    MessageBox.Show("Đáp án gợi ý không vượt quá 500 ký tự!", "Thông báo");
                    return false;
                }
                return true;
            }

            var dapAn = new[] { txtDapAnA.Text, txtDapAnB.Text, txtDapAnC.Text, txtDapAnD.Text };

            if (dapAn.Any(string.IsNullOrWhiteSpace))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ 4 đáp án!", "Thông báo");
                return false;
            }

            if (dapAn.Any(x => x.Length > 255))
            {
                MessageBox.Show("Đáp án không vượt quá 255 ký tự!", "Thông báo");
                return false;
            }

            if (GetDapAnDung() == "")
            {
                MessageBox.Show("Vui lòng chọn 1 đáp án đúng!", "Thông báo");
                return false;
            }

            return true;
        }

        private string GetDapAnDung()
        {
            if (rdA.Checked) return "A";
            if (rdB.Checked) return "B";
            if (rdC.Checked) return "C";
            if (rdD.Checked) return "D";
            return "";
        }

        private CauHoi TaoCauHoiTuForm()
        {
            bool laTracNghiem = rdTracNghiem.Checked;

            return new CauHoi
            {
                MaCauHoi = txtMaCauHoi.Text.Trim(),
                NoiDung = txtNoiDung.Text.Trim(),
                LoaiCauHoi = laTracNghiem ? TracNghiem : TuLuan,
                DapAnA = laTracNghiem ? txtDapAnA.Text.Trim() : "",
                DapAnB = laTracNghiem ? txtDapAnB.Text.Trim() : "",
                DapAnC = laTracNghiem ? txtDapAnC.Text.Trim() : "",
                DapAnD = txtDapAnD.Text.Trim(),
                DapAnDung = laTracNghiem ? GetDapAnDung() : txtDapAnD.Text.Trim(),
                DoKho = cboDoKho.SelectedIndex + 1,
                MaMonHoc = cboMonHoc.SelectedValue?.ToString()
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(true)) return;

            try
            {
                CauHoiDAL.Insert(TaoCauHoiTuForm());
                MessageBox.Show("Thêm câu hỏi thành công!", "Thành công");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(false)) return;

            try
            {
                CauHoiDAL.Update(TaoCauHoiTuForm());
                MessageBox.Show("Cập nhật thành công!", "Thành công");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaCauHoi.Text))
            {
                MessageBox.Show("Vui lòng chọn câu hỏi cần xóa!", "Thông báo");
                return;
            }

            if (MessageBox.Show($"Xóa câu hỏi {txtMaCauHoi.Text}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    CauHoiDAL.Delete(txtMaCauHoi.Text.Trim());
                    MessageBox.Show("Xóa thành công!", "Thành công");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadData();
            txtTimKiem.Text = "";
            cboLocMon.SelectedIndex = 0;
        }

        // --- T-C06: TÌM KIẾM ---
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            string maMon = cboLocMon.SelectedValue?.ToString() ?? "";

            if (string.IsNullOrEmpty(maMon)) maMon = null;

            var result = CauHoiDAL.Search(keyword, maMon);
            LoadData(result);
        }
    }
}