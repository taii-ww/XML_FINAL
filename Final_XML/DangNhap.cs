using System;
using System.Windows.Forms;
using Final_XML.DAL;
using Final_XML.Helpers;

namespace Final_XML
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
            this.AcceptButton = btnDangNhap; // Nhấn Enter để đăng nhập
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var user = NguoiDungDAL.Login(username, password);

                if (user != null)
                {
                    Session.CurrentUser = user;
                    MessageBox.Show($"Đăng nhập thành công!\nXin chào: {user.HoTen} ({user.Quyen})", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Ẩn form đăng nhập
                    this.Hide();

                    // Mở form Main bằng ShowDialog để giữ luồng chương trình
                    Main frmMain = new Main();
                    frmMain.ShowDialog();

                    // Khi form Main đóng (đăng xuất), hiện lại form Đăng nhập
                    this.Show();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Focus();
                    txtPassword.SelectAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pnlLeft_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}