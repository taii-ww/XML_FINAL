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
    public partial class QLMonHoc : Form
    {
        public QLMonHoc()
        {
            InitializeComponent();
        }

        private void QLMonHoc_Load(object sender, EventArgs e)
        {
            LoadData();
            // Phân quyền UI: Chỉ Admin mới thấy nút Xóa
            if (!NguoiDungDAL.CanDeleteMonHoc(Session.CurrentUser))
            {
                btnXoa.Visible = false;
                // Điều chỉnh lại vị trí nút Làm mới cho đẹp
                btnLamMoi.Location = new Point(20, 420);
            }
        }

        private void LoadData()
        {
            try
            {
                dgvMonHoc.DataSource = MonHocDAL.GetAll();
                // Ẩn các cột không cần thiết, chỉnh tên cột cho đẹp
                if (dgvMonHoc.Columns.Count > 0)
                {
                    dgvMonHoc.Columns["MaMonHoc"].HeaderText = "Mã Môn";
                    dgvMonHoc.Columns["TenMonHoc"].HeaderText = "Tên Môn Học";
                    dgvMonHoc.Columns["MoTa"].HeaderText = "Mô Tả";
                    dgvMonHoc.Columns["MaMonHoc"].Width = 100;
                    dgvMonHoc.Columns["TenMonHoc"].Width = 200;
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
            txtMaMon.Text = "";
            txtTenMon.Text = "";
            txtMoTa.Text = "";
            txtMaMon.ReadOnly = false;
            dgvMonHoc.ClearSelection();
        }

        // Click vào dòng trên DataGridView -> Đưa dữ liệu lên TextBox
        private void dgvMonHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMonHoc.Rows[e.RowIndex];
                txtMaMon.Text = row.Cells["MaMonHoc"].Value?.ToString();
                txtTenMon.Text = row.Cells["TenMonHoc"].Value?.ToString();
                txtMoTa.Text = row.Cells["MoTa"].Value?.ToString();
                txtMaMon.ReadOnly = true; // Không cho sửa mã khi đã chọn
            }
        }

        // Hàm kiểm tra dữ liệu nhập vào
        private bool ValidateInput(bool isInsert)
        {
            if (string.IsNullOrWhiteSpace(txtMaMon.Text) || string.IsNullOrWhiteSpace(txtTenMon.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã và Tên môn học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (isInsert && !Regex.IsMatch(txtMaMon.Text.Trim(), @"^MH\d{3}$"))
            {
                MessageBox.Show("Mã môn học phải có định dạng MHxxx (VD: MH001)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtTenMon.Text.Length > 100)
            {
                MessageBox.Show("Tên môn học không được vượt quá 100 ký tự!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtMoTa.Text.Length > 255)
            {
                MessageBox.Show("Mô tả không được vượt quá 255 ký tự!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(true)) return;

            try
            {
                var mh = new MonHoc(txtMaMon.Text.Trim(), txtTenMon.Text.Trim(), txtMoTa.Text.Trim());
                MonHocDAL.Insert(mh);
                MessageBox.Show("Thêm môn học thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                var mh = new MonHoc(txtMaMon.Text.Trim(), txtTenMon.Text.Trim(), txtMoTa.Text.Trim());
                MonHocDAL.Update(mh);
                MessageBox.Show("Cập nhật môn học thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaMon.Text))
            {
                MessageBox.Show("Vui lòng chọn môn học cần xóa từ danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa môn '{txtTenMon.Text}'?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    MonHocDAL.Delete(txtMaMon.Text.Trim());
                    MessageBox.Show("Xóa môn học thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        }
    }
}