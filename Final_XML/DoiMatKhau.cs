using System;
using System.Windows.Forms;
using Final_XML.DAL;
using Final_XML.Helpers;

namespace Final_XML
{
    public partial class DoiMatKhau : Form
    {
        public DoiMatKhau()
        {
            InitializeComponent();
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            string oldPw = txtCu.Text;
            string newPw = txtMoi.Text;
            string confirmPw = txtXacNhan.Text;

            if (string.IsNullOrWhiteSpace(oldPw) || string.IsNullOrWhiteSpace(newPw) || string.IsNullOrWhiteSpace(confirmPw))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                return;
            }

            if (newPw.Length < 3)
            {
                MessageBox.Show("Mật khẩu mới phải có ít nhất 3 ký tự!", "Thông báo");
                return;
            }

            if (newPw != confirmPw)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Thông báo");
                return;
            }

            try
            {
                // Lấy username từ Session hiện tại
                string username = Session.CurrentUser.TenDangNhap;

                // Gọi hàm ChangePassword từ DAL (DAL đã tự băm SHA-256)
                NguoiDungDAL.ChangePassword(username, oldPw, newPw);

                MessageBox.Show("Đổi mật khẩu thành công!\nVui lòng ghi nhớ mật khẩu mới.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Xóa trắng các ô
                txtCu.Text = "";
                txtMoi.Text = "";
                txtXacNhan.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}