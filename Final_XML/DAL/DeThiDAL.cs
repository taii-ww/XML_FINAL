using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Final_XML.Helpers;
using Final_XML.Models;

namespace Final_XML.DAL
{
    public static class DeThiDAL
    {
        private const string FileName = "DeThi.xml";

        private static DeThi Parse(XElement el)
        {
            if (el == null) return null;
            return new DeThi
            {
                MaDeThi = el.Element("MaDeThi")?.Value,
                TenDeThi = el.Element("TenDeThi")?.Value,
                MaMonHoc = el.Element("MaMonHoc")?.Value,
                NguoiTao = el.Element("NguoiTao")?.Value,
                ThoiGianLamBai = int.TryParse(el.Element("ThoiGianLamBai")?.Value, out int tg) ? tg : 45,
                NgayTao = el.Element("NgayTao")?.Value,
                CacCauHoi = el.Element("CacCauHoi")?.Elements("MaCauHoi").Select(x => x.Value).ToList() ?? new List<string>()
            };
        }

        public static List<DeThi> GetAll() => XmlHelper.LoadXml(FileName).Descendants("DeThi").Select(Parse).ToList();

        public static DeThi GetById(string maDeThi) => Parse(XmlHelper.LoadXml(FileName).Descendants("DeThi").FirstOrDefault(x => x.Element("MaDeThi")?.Value == maDeThi));

        public static DeThi TaoDeThi(string maMonHoc, string tenDeThi, int thoiGianLamBai, int soCauDe, int soCauTrungBinh, int soCauKho)
        {
            // Sửa: Bắt buộc lấy từ Session, không nhận tham số từ ngoài
            if (Session.CurrentUser == null) throw new Exception("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại!");
            string nguoiTao = Session.CurrentUser.TenDangNhap;

            var monHoc = MonHocDAL.GetById(maMonHoc);
            if (monHoc == null) throw new Exception("Môn học không tồn tại.");
            int tongSoCau = soCauDe + soCauTrungBinh + soCauKho;
            if (tongSoCau <= 0) throw new Exception("Tổng số câu hỏi phải lớn hơn 0.");

            int countDe = CauHoiDAL.CountByMonHoc(maMonHoc, 1);
            int countTB = CauHoiDAL.CountByMonHoc(maMonHoc, 2);
            int countKho = CauHoiDAL.CountByMonHoc(maMonHoc, 3);

            if (countDe < soCauDe) throw new Exception($"Môn {monHoc.TenMonHoc} chỉ có {countDe} câu dễ, cần {soCauDe} câu.");
            if (countTB < soCauTrungBinh) throw new Exception($"Môn {monHoc.TenMonHoc} chỉ có {countTB} câu trung bình, cần {soCauTrungBinh} câu.");
            if (countKho < soCauKho) throw new Exception($"Môn {monHoc.TenMonHoc} chỉ có {countKho} câu khó, cần {soCauKho} câu.");

            var cauDe = CauHoiDAL.GetByDoKho(maMonHoc, 1).OrderBy(x => Guid.NewGuid()).Take(soCauDe).Select(x => x.MaCauHoi).ToList();
            var cauTB = CauHoiDAL.GetByDoKho(maMonHoc, 2).OrderBy(x => Guid.NewGuid()).Take(soCauTrungBinh).Select(x => x.MaCauHoi).ToList();
            var cauKho = CauHoiDAL.GetByDoKho(maMonHoc, 3).OrderBy(x => Guid.NewGuid()).Take(soCauKho).Select(x => x.MaCauHoi).ToList();

            var danhSachMaCauHoi = new List<string>(); danhSachMaCauHoi.AddRange(cauDe); danhSachMaCauHoi.AddRange(cauTB); danhSachMaCauHoi.AddRange(cauKho);

            var deThiMoi = new DeThi
            {
                MaDeThi = SinhMaDeThiMoi(),
                TenDeThi = tenDeThi,
                MaMonHoc = maMonHoc,
                NguoiTao = nguoiTao, // Đã lấy từ session
                ThoiGianLamBai = thoiGianLamBai,
                NgayTao = DateTime.Now.ToString("yyyy-MM-dd"),
                CacCauHoi = danhSachMaCauHoi
            };

            Insert(deThiMoi);
            return deThiMoi;
        }

        public static string SinhMaDeThiMoi()
        {
            var doc = XmlHelper.LoadXml(FileName);
            int maxId = 0;
            foreach (var ma in doc.Descendants("DeThi").Select(x => x.Element("MaDeThi")?.Value))
            {
                if (ma != null && ma.StartsWith("DT") && int.TryParse(ma.Substring(2), out int id) && id > maxId)
                    maxId = id;
            }
            if (maxId + 1 > 999)
                throw new Exception("Đã đạt giới hạn tối đa 999 đề thi (DT999).");
            return $"DT{maxId + 1:D3}";
        }

        public static void Insert(DeThi dt)
        {
            // Sửa: Bắt buộc ghi đè người tạo bằng session nếu gọi trực tiếp Insert
            if (Session.CurrentUser == null) throw new Exception("Phiên đăng nhập không hợp lệ.");
            dt.NguoiTao = Session.CurrentUser.TenDangNhap;

            var doc = XmlHelper.LoadXml(FileName);
            if (doc.Descendants("DeThi").Any(x => x.Element("MaDeThi")?.Value == dt.MaDeThi)) throw new Exception("Mã đề thi đã tồn tại!");

            XElement cauHoiNode = new XElement("CacCauHoi");
            foreach (var ma in dt.CacCauHoi) cauHoiNode.Add(new XElement("MaCauHoi", ma));

            XElement newDeThi = new XElement("DeThi",
                new XElement("MaDeThi", dt.MaDeThi), new XElement("TenDeThi", dt.TenDeThi),
                new XElement("MaMonHoc", dt.MaMonHoc), new XElement("NguoiTao", dt.NguoiTao),
                new XElement("ThoiGianLamBai", dt.ThoiGianLamBai), new XElement("NgayTao", dt.NgayTao),
                cauHoiNode
            );
            doc.Root.Add(newDeThi);

            // Sửa: Kiểm tra FK trên XDocument mới
            var fkErrors = ForeignKeyChecker.CheckAll(newDeThi: doc);
            if (fkErrors.Count > 0) throw new Exception("Dữ liệu vi phạm khóa ngoại:\n" + string.Join("\n", fkErrors));

            XmlHelper.SaveXml(doc, FileName);
        }

        public static void Update(DeThi dt)
        {
            var doc = XmlHelper.LoadXml(FileName);
            var el = doc.Descendants("DeThi").FirstOrDefault(x => x.Element("MaDeThi")?.Value == dt.MaDeThi);
            if (el == null) throw new Exception("Không tìm thấy đề thi.");

            el.Element("TenDeThi").Value = dt.TenDeThi;
            el.Element("ThoiGianLamBai").Value = dt.ThoiGianLamBai.ToString();

            var cauHoiNode = el.Element("CacCauHoi");
            if (cauHoiNode != null)
            {
                cauHoiNode.RemoveAll();
                foreach (var ma in dt.CacCauHoi) cauHoiNode.Add(new XElement("MaCauHoi", ma));
            }

            // Sửa: Kiểm tra FK trên XDocument mới
            var fkErrors = ForeignKeyChecker.CheckAll(newDeThi: doc);
            if (fkErrors.Count > 0) throw new Exception("Dữ liệu vi phạm khóa ngoại:\n" + string.Join("\n", fkErrors));

            XmlHelper.SaveXml(doc, FileName);
        }

        public static void Delete(string maDeThi)
        {
            // Sửa: Kiểm tra phân quyền
            if (!NguoiDungDAL.CanDelete(Session.CurrentUser))
                throw new Exception("Bạn không có quyền xóa đề thi!");

            var doc = XmlHelper.LoadXml(FileName);
            var el = doc.Descendants("DeThi").FirstOrDefault(x => x.Element("MaDeThi")?.Value == maDeThi);
            if (el != null) { el.Remove(); XmlHelper.SaveXml(doc, FileName); }
        }
    }
}