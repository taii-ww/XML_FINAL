using System;
using System.Linq;
using System.Windows.Forms;
using Final_XML.DAL;
using Final_XML.Helpers;

namespace Final_XML
{
    public partial class XemDeThi : Form
    {
        private bool isPrintMode = false; // Trạng thái xem bản in hay bản thường

        public XemDeThi()
        {
            InitializeComponent();
            // Cho phép WebBrowser hiển thị nội dung HTML hiện đại
            wbXemDe.ScriptErrorsSuppressed = true;
        }

        private void XemDeThi_Load(object sender, EventArgs e)
        {
            LoadDanhSachDeThi();

            // Phân quyền UI: Chỉ Admin mới thấy nút Xóa đề
            if (!NguoiDungDAL.CanDelete(Session.CurrentUser))
            {
                btnXoaDe.Visible = false;
            }

            // Tự động kích hoạt nút Xuất PDF nếu đã cài iTextSharp (T-A15)
            btnXuatPdf.Enabled = true;
        }

        private void LoadDanhSachDeThi()
        {
            var list = DeThiDAL.GetAll();
            lstDeThi.DataSource = list;
            lstDeThi.DisplayMember = "TenDeThi";
            lstDeThi.ValueMember = "MaDeThi";
        }

        private void lstDeThi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstDeThi.SelectedValue is string maDeThi)
            {
                HienThiDeThi(maDeThi);
            }
        }

        private void HienThiDeThi(string maDeThi)
        {
            try
            {
                // Chọn file XSLT tương ứng với chế độ xem
                string xslFile = isPrintMode ? "DeThi_Print.xsl" : "DeThi.xsl";

                // Gọi XslHelper để render HTML
                string html = XslHelper.TransformToHtml(xslFile, maDeThi);
                wbXemDe.DocumentText = html;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị đề thi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXemThuong_Click(object sender, EventArgs e)
        {
            isPrintMode = false;
            if (lstDeThi.SelectedValue != null)
                HienThiDeThi(lstDeThi.SelectedValue.ToString());
        }

        private void btnXemBanIn_Click(object sender, EventArgs e)
        {
            isPrintMode = true;
            if (lstDeThi.SelectedValue != null)
                HienThiDeThi(lstDeThi.SelectedValue.ToString());
        }

        private void btnXuatHtml_Click(object sender, EventArgs e)
        {
            if (lstDeThi.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn một đề thi để xuất!", "Thông báo");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "HTML Files|*.html",
                FileName = $"DeThi_{lstDeThi.SelectedValue}.html"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string xslFile = isPrintMode ? "DeThi_Print.xsl" : "DeThi.xsl";
                    XslHelper.TransformToFile(xslFile, lstDeThi.SelectedValue.ToString(), sfd.FileName);
                    MessageBox.Show("Xuất file HTML thành công!", "Thành công");

                    if (MessageBox.Show("Bạn có muốn mở file không?", "Mở file", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(sfd.FileName);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXoaDe_Click(object sender, EventArgs e)
        {
            if (lstDeThi.SelectedValue == null) return;

            string maDe = lstDeThi.SelectedValue.ToString();
            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa đề {maDe}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    // Kiểm tra quyền một lần nữa ở DAL (dù UI đã ẩn nút)
                    if (!NguoiDungDAL.CanDelete(Session.CurrentUser))
                        throw new Exception("Bạn không có quyền xóa đề thi!");

                    DeThiDAL.Delete(maDe);
                    MessageBox.Show("Xóa đề thi thành công!", "Thành công");
                    LoadDanhSachDeThi();
                    wbXemDe.DocumentText = ""; // Xóa trắng trình xem
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXuatPdf_Click(object sender, EventArgs e)
        {
            if (lstDeThi.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn một đề thi để xuất!", "Thông báo");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "PDF Files|*.pdf",
                FileName = $"DeThi_{lstDeThi.SelectedValue}.pdf"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Lấy thông tin đề thi từ DAL
                    var deThi = DeThiDAL.GetById(lstDeThi.SelectedValue.ToString());

                    // Gọi hàm xuất PDF (đã viết ở T-A15)
                    // Tham số thứ 3: true = có hiện đáp án, false = không hiện
                    PdfExporter.Export(deThi, sfd.FileName, !isPrintMode);

                    MessageBox.Show("Xuất PDF thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (MessageBox.Show("Bạn có muốn mở file không?", "Mở file", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(sfd.FileName);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}