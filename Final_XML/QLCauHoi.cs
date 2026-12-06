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
        public QLCauHoi()
        {
            InitializeComponent();
        }

        private void QLCauHoi_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadData();

            // Phân quyền UI
            if (!NguoiDungDAL.CanDelete(Session.CurrentUser))
            {
                btnXoa.Visible = false;
                btnLamMoi.Location = new Point(20, 530); // Dời nút làm mới lên
            }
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

            cboDoKho.SelectedIndex = 0;
            if (cboMonHoc.Items.Count > 0) cboMonHoc.SelectedIndex = 0;

            txtMaCauHoi.ReadOnly = false;
            dgvCauHoi.ClearSelection();
        }

        private void dgvCauHoi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvCauHoi.Rows[e.RowIndex];
                txtMaCauHoi.Text = row.Cells["MaCauHoi"].Value?.ToString();
                txtNoiDung.Text = row.Cells["NoiDung"].Value?.ToString();

                // Lấy lại đầy đủ thông tin từ DAL (vì Grid đã ẩn đáp án)
                var ch = CauHoiDAL.GetAll().FirstOrDefault(x => x.MaCauHoi == txtMaCauHoi.Text);
                if (ch != null)
                {
                    txtDapAnA.Text = ch.DapAnA;
                    txtDapAnB.Text = ch.DapAnB;
                    txtDapAnC.Text = ch.DapAnC;
                    txtDapAnD.Text = ch.DapAnD;

                    rdA.Checked = ch.DapAnDung == "A";
                    rdB.Checked = ch.DapAnDung == "B";
                    rdC.Checked = ch.DapAnDung == "C";
                    rdD.Checked = ch.DapAnDung == "D";

                    cboDoKho.SelectedIndex = ch.DoKho - 1;
                    cboMonHoc.SelectedValue = ch.MaMonHoc;
                }
                txtMaCauHoi.ReadOnly = true;
            }
        }

        private bool ValidateInput(bool isInsert)
        {
            if (string.IsNullOrWhiteSpace(txtMaCauHoi.Text) || string.IsNullOrWhiteSpace(txtNoiDung.Text) ||
                string.IsNullOrWhiteSpace(txtDapAnA.Text) || string.IsNullOrWhiteSpace(txtDapAnB.Text) ||
                string.IsNullOrWhiteSpace(txtDapAnC.Text) || string.IsNullOrWhiteSpace(txtDapAnD.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã, Nội dung và 4 đáp án!", "Thông báo");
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

            if (txtDapAnA.Text.Length > 255 || txtDapAnB.Text.Length > 255 || txtDapAnC.Text.Length > 255 || txtDapAnD.Text.Length > 255)
            {
                MessageBox.Show("Đáp án không vượt quá 255 ký tự!", "Thông báo");
                return false;
            }

            if (!rdA.Checked && !rdB.Checked && !rdC.Checked && !rdD.Checked)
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

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(true)) return;

            try
            {
                var ch = new CauHoi
                {
                    MaCauHoi = txtMaCauHoi.Text.Trim(),
                    NoiDung = txtNoiDung.Text.Trim(),
                    DapAnA = txtDapAnA.Text.Trim(),
                    DapAnB = txtDapAnB.Text.Trim(),
                    DapAnC = txtDapAnC.Text.Trim(),
                    DapAnD = txtDapAnD.Text.Trim(),
                    DapAnDung = GetDapAnDung(),
                    DoKho = cboDoKho.SelectedIndex + 1,
                    MaMonHoc = cboMonHoc.SelectedValue?.ToString()
                };

                CauHoiDAL.Insert(ch);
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
                var ch = new CauHoi
                {
                    MaCauHoi = txtMaCauHoi.Text.Trim(),
                    NoiDung = txtNoiDung.Text.Trim(),
                    DapAnA = txtDapAnA.Text.Trim(),
                    DapAnB = txtDapAnB.Text.Trim(),
                    DapAnC = txtDapAnC.Text.Trim(),
                    DapAnD = txtDapAnD.Text.Trim(),
                    DapAnDung = GetDapAnDung(),
                    DoKho = cboDoKho.SelectedIndex + 1,
                    MaMonHoc = cboMonHoc.SelectedValue?.ToString()
                };

                CauHoiDAL.Update(ch);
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