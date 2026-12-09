using System;
using System.Linq;
using System.Windows.Forms;
using Final_XML.DAL;
using Final_XML.Helpers;
using Final_XML.Models;

namespace Final_XML
{
    public partial class QLNguoiDung : Form
    {
        public QLNguoiDung()
        {
            InitializeComponent();
        }

        private void QLNguoiDung_Load(object sender, EventArgs e)
        {
            if (!NguoiDungDAL.CanManageUsers(Session.CurrentUser))
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var list = NguoiDungDAL.GetAll();
                dgvNguoiDung.DataSource = list;
                dgvNguoiDung.Columns["MatKhau"].Visible = false; // Ẩn mật khẩu
                if (dgvNguoiDung.Columns.Count > 0)
                {
                    dgvNguoiDung.Columns["TenDangNhap"].HeaderText = "Tên ĐN";
                    dgvNguoiDung.Columns["HoTen"].HeaderText = "Họ Tên";
                    dgvNguoiDung.Columns["Quyen"].HeaderText = "Quyền";
                }
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void ClearInput()
        {
            txtTenDN.Text = "";
            txtMatKhau.Text = "";
            txtHoTen.Text = "";
            cboQuyen.SelectedIndex = 1; // Mặc định GiaoVien
            txtTenDN.ReadOnly = false;
            txtMatKhau.ReadOnly = false;
            dgvNguoiDung.ClearSelection();
        }

        private void dgvNguoiDung_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvNguoiDung.Rows[e.RowIndex];
                txtTenDN.Text = row.Cells["TenDangNhap"].Value?.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
                cboQuyen.SelectedItem = row.Cells["Quyen"].Value?.ToString();

                txtMatKhau.Text = "********"; // Không hiển thị pass thật
                txtTenDN.ReadOnly = true;
                txtMatKhau.ReadOnly = true;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDN.Text) || string.IsNullOrWhiteSpace(txtMatKhau.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ Tên ĐN, Mật khẩu và Họ tên!");
                return;
            }

            try
            {
                var nd = new NguoiDung(txtTenDN.Text.Trim(), "", txtHoTen.Text.Trim(), cboQuyen.SelectedItem.ToString());
                NguoiDungDAL.Insert(nd, txtMatKhau.Text); // DAL tự băm SHA-256
                MessageBox.Show("Thêm tài khoản thành công!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtTenDN.ReadOnly == false) { MessageBox.Show("Vui lòng chọn tài khoản từ danh sách!"); return; }

            try
            {
                var nd = new NguoiDung(txtTenDN.Text.Trim(), "", txtHoTen.Text.Trim(), cboQuyen.SelectedItem.ToString());
                NguoiDungDAL.Update(nd);
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtTenDN.ReadOnly == false) { MessageBox.Show("Vui lòng chọn tài khoản từ danh sách!"); return; }

            if (MessageBox.Show($"Xóa tài khoản {txtTenDN.Text}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    NguoiDungDAL.Delete(txtTenDN.Text.Trim());
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi");
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}