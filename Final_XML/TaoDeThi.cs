using System;
using System.Windows.Forms;
using Final_XML.DAL;
using Final_XML.Helpers;

namespace Final_XML
{
    public partial class TaoDeThi : Form
    {
        public TaoDeThi()
        {
            InitializeComponent();
        }

        private void TaoDeThi_Load(object sender, EventArgs e)
        {
            var listMon = MonHocDAL.GetAll();
            cboMonHoc.DataSource = listMon;
            cboMonHoc.DisplayMember = "TenMonHoc";
            cboMonHoc.ValueMember = "MaMonHoc";
        }

        private void cboMonHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMonHoc.SelectedValue is string maMonHoc)
            {
                int countDe = CauHoiDAL.CountByMonHoc(maMonHoc, 1);
                int countTB = CauHoiDAL.CountByMonHoc(maMonHoc, 2);
                int countKho = CauHoiDAL.CountByMonHoc(maMonHoc, 3);
                lblSoCauHienCo.Text = $"Số câu hiện có trong ngân hàng:\n- Dễ: {countDe} câu\n- Trung bình: {countTB} câu\n- Khó: {countKho} câu";
            }
        }

        private void btnTaoDe_Click(object sender, EventArgs e)
        {
            if (cboMonHoc.SelectedValue == null) { MessageBox.Show("Vui lòng chọn môn học!", "Thông báo"); return; }
            if (string.IsNullOrWhiteSpace(txtTenDe.Text)) { MessageBox.Show("Vui lòng nhập tên đề thi!", "Thông báo"); return; }

            try
            {
                string maMon = cboMonHoc.SelectedValue.ToString();
                string tenDe = txtTenDe.Text.Trim();
                int thoiGian = (int)numThoiGian.Value;
                int soCauDe = (int)numDe.Value;
                int soCauTB = (int)numTrungBinh.Value;
                int soCauKho = (int)numKho.Value;

                // Sửa: Bỏ tham số nguoiTao
                var deThiMoi = DeThiDAL.TaoDeThi(maMon, tenDe, thoiGian, soCauDe, soCauTB, soCauKho);

                MessageBox.Show($"Tạo đề thi thành công!\nMã đề: {deThiMoi.MaDeThi}\nTổng số câu: {deThiMoi.CacCauHoi.Count}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtTenDe.Text = "";
                numDe.Value = 0; numTrungBinh.Value = 0; numKho.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi Tạo Đề", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}