using System;
using System.Windows.Forms;
using Final_XML.Helpers;

namespace Final_XML
{
    public partial class Main : Form
    {
        // Biến lưu form con hiện tại đang hiển thị để tránh mở trùng
        private Form currentChildForm;

        public Main()
        {
            InitializeComponent();
        }

        private void Main_Load(object sender, EventArgs e)
        {

            if (Session.CurrentUser == null || Session.CurrentUser.Quyen != "Admin")
                btnQLNguoiDung.Visible = false;

            if (Session.CurrentUser != null)
            {
                lblUserInfo.Text = $"Xin chào, {Session.CurrentUser.HoTen} ({Session.CurrentUser.Quyen})";
            }

            // Phân quyền UI: Nếu không phải Admin thì có thể ẩn một số nút nếu cần
            // (Hiện tại các form con sẽ tự check quyền khi thao tác)
        }

        // Hàm dùng chung để mở form con
        private void OpenChildForm(Form childForm)
        {
            if (currentChildForm != null)
            {
                currentChildForm.Close(); // Đóng form cũ nếu đang mở
            }

            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            Guna.UI2.WinForms.Guna2Button btn = (Guna.UI2.WinForms.Guna2Button)sender;

            // Hiệu ứng đổi màu nút đang chọn
            foreach (Control c in pnlMenu.Controls)
            {
                if (c is Guna.UI2.WinForms.Guna2Button && c != btnDangXuat)
                    c.BackColor = System.Drawing.Color.Transparent;
            }
            btn.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);

            // Mở form tương ứng
            if (btn == btnQLMonHoc)
            {
                OpenChildForm(new QLMonHoc());
            }
            else if (btn == btnQLCauHoi)
            {
                OpenChildForm(new QLCauHoi());
            }
            else if (btn == btnTaoDe)
            {
                OpenChildForm(new TaoDeThi());
            }
            else if (btn == btnXemDe)
            {
                OpenChildForm(new XemDeThi()); // Đã đặt đúng vị trí
            }
            else if (btn == btnThongKe)
            {
                OpenChildForm(new ThongKe());
            }
            else if (btn == btnDoiMatKhau)
            {
                OpenChildForm(new DoiMatKhau());
            }
            else if (btn == btnQLNguoiDung)
            {
                OpenChildForm(new QLNguoiDung());
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Session.CurrentUser = null;
                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblLogo_Click(object sender, EventArgs e)
        {

        }
    }
}