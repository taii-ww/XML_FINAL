using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Final_XML.DAL;
using Final_XML.Helpers;
using Final_XML.Models;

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
            // Gán DisplayMember/ValueMember trước DataSource để sự kiện chọn môn nhận đúng mã
            cboMonHoc.DisplayMember = "TenMonHoc";
            cboMonHoc.ValueMember = "MaMonHoc";
            cboMonHoc.DataSource = MonHocDAL.GetAll();
        }

        private void cboMonHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cboMonHoc.SelectedValue is string maMonHoc)
                {
                    int countDe = CauHoiDAL.CountByMonHoc(maMonHoc, 1);
                    int countTB = CauHoiDAL.CountByMonHoc(maMonHoc, 2);
                    int countKho = CauHoiDAL.CountByMonHoc(maMonHoc, 3);
                    lblSoCauHienCo.Text = $"Số câu hiện có trong ngân hàng:\n- Dễ: {countDe} câu\n- Trung bình: {countTB} câu\n- Khó: {countKho} câu";

                    LoadCauHoi(maMonHoc);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải câu hỏi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCauHoi(string maMonHoc)
        {
            dgvChonCauHoi.Rows.Clear();
            foreach (var ch in CauHoiDAL.GetByMonHoc(maMonHoc))
            {
                string doKho = ch.DoKho == 1 ? "Dễ" : ch.DoKho == 2 ? "Trung bình" : "Khó";
                string loai = ch.LoaiCauHoi == "TuLuan" ? "Tự luận" : "Trắc nghiệm";
                dgvChonCauHoi.Rows.Add(false, ch.MaCauHoi, ch.NoiDung, doKho, loai);
            }
        }

        private void dgvChonCauHoi_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvChonCauHoi.IsCurrentCellDirty)
                dgvChonCauHoi.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private bool KiemTraThongTin()
        {
            if (cboMonHoc.SelectedValue == null) { MessageBox.Show("Vui lòng chọn môn học!", "Thông báo"); return false; }
            if (string.IsNullOrWhiteSpace(txtTenDe.Text)) { MessageBox.Show("Vui lòng nhập tên đề thi!", "Thông báo"); return false; }
            return true;
        }

        private void btnTaoDe_Click(object sender, EventArgs e)
        {
            if (!KiemTraThongTin()) return;

            try
            {
                var deThiMoi = DeThiDAL.TaoDeThi(cboMonHoc.SelectedValue.ToString(), txtTenDe.Text.Trim(),
                    (int)numThoiGian.Value, (int)numDe.Value, (int)numTrungBinh.Value, (int)numKho.Value);

                ThongBaoThanhCong(deThiMoi.MaDeThi, deThiMoi.CacCauHoi.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi Tạo Đề", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTaoDeThuCong_Click(object sender, EventArgs e)
        {
            if (!KiemTraThongTin()) return;

            dgvChonCauHoi.EndEdit();
            List<string> daChon = dgvChonCauHoi.Rows.Cast<DataGridViewRow>()
                .Where(r => true.Equals(r.Cells["colChon"].Value))
                .Select(r => r.Cells["colMaCH"].Value?.ToString())
                .Where(ma => !string.IsNullOrEmpty(ma))
                .ToList();

            if (daChon.Count == 0)
            {
                MessageBox.Show("Vui lòng tích chọn ít nhất 1 câu hỏi!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var dt = new DeThi
                {
                    MaDeThi = DeThiDAL.SinhMaDeThiMoi(),
                    TenDeThi = txtTenDe.Text.Trim(),
                    MaMonHoc = cboMonHoc.SelectedValue.ToString(),
                    ThoiGianLamBai = (int)numThoiGian.Value,
                    NgayTao = DateTime.Now.ToString("yyyy-MM-dd"),
                    CacCauHoi = daChon
                };

                DeThiDAL.Insert(dt);
                ThongBaoThanhCong(dt.MaDeThi, daChon.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi Tạo Đề", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ThongBaoThanhCong(string maDe, int soCau)
        {
            MessageBox.Show($"Tạo đề thi thành công!\nMã đề: {maDe}\nTổng số câu: {soCau}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoi();
        }

        private void LamMoi()
        {
            txtTenDe.Text = "";
            numThoiGian.Value = 45;
            numDe.Value = 0; numTrungBinh.Value = 0; numKho.Value = 0;
            foreach (DataGridViewRow row in dgvChonCauHoi.Rows) row.Cells["colChon"].Value = false;
            dgvChonCauHoi.RefreshEdit();
        }
    }
}
