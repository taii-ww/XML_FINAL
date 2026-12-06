using System;
using System.Linq;
using System.Windows.Forms;
using Final_XML.DAL;

namespace Final_XML
{
    public partial class ThongKe : Form
    {
        public ThongKe()
        {
            InitializeComponent();
        }

        private void ThongKe_Load(object sender, EventArgs e)
        {
            try
            {
                var listMon = MonHocDAL.GetAll();
                var listCauHoi = CauHoiDAL.GetAll();
                var listDeThi = DeThiDAL.GetAll();
                var listUser = NguoiDungDAL.GetAll();

                // 1. Label tổng hợp
                lblTongHop.Text = $"TỔNG QUAN: {listCauHoi.Count} câu hỏi | {listDeThi.Count} đề thi | {listUser.Count} người dùng | {listMon.Count} môn học";

                // 2. Grid 1: Tổng số câu theo môn
                var thongKeCauHoi = listMon.Select(m => new
                {
                    MaMon = m.MaMonHoc,
                    TenMon = m.TenMonHoc,
                    SoCau = listCauHoi.Count(c => c.MaMonHoc == m.MaMonHoc)
                }).ToList();
                dgvCauHoi.DataSource = thongKeCauHoi;
                dgvCauHoi.Columns["MaMon"].HeaderText = "Mã Môn";
                dgvCauHoi.Columns["TenMon"].HeaderText = "Tên Môn Học";
                dgvCauHoi.Columns["SoCau"].HeaderText = "Số Câu";

                // 3. Grid 2: Số câu theo độ khó từng môn (Dùng GroupBy theo yêu cầu)
                var thongKeDoKho = listCauHoi
                    .GroupBy(c => new { c.MaMonHoc, c.DoKho })
                    .Select(g => new
                    {
                        MaMon = g.Key.MaMonHoc,
                        DoKho = g.Key.DoKho == 1 ? "Dễ" : (g.Key.DoKho == 2 ? "Trung bình" : "Khó"),
                        SoCau = g.Count()
                    })
                    .OrderBy(x => x.MaMon).ThenBy(x => x.DoKho)
                    .ToList();
                dgvDoKho.DataSource = thongKeDoKho;
                dgvDoKho.Columns["MaMon"].HeaderText = "Mã Môn";
                dgvDoKho.Columns["DoKho"].HeaderText = "Độ Khó";
                dgvDoKho.Columns["SoCau"].HeaderText = "Số Câu";

                // 4. Grid 3: Số đề theo môn
                var thongKeDeThi = listMon.Select(m => new
                {
                    MaMon = m.MaMonHoc,
                    TenMon = m.TenMonHoc,
                    SoDe = listDeThi.Count(d => d.MaMonHoc == m.MaMonHoc)
                }).ToList();
                dgvDeThi.DataSource = thongKeDeThi;
                dgvDeThi.Columns["MaMon"].HeaderText = "Mã Môn";
                dgvDeThi.Columns["TenMon"].HeaderText = "Tên Môn Học";
                dgvDeThi.Columns["SoDe"].HeaderText = "Số Đề";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}