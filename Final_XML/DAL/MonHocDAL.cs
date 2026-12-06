using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Final_XML.Helpers;
using Final_XML.Models;

namespace Final_XML.DAL
{
    public static class MonHocDAL
    {
        private const string FileName = "MonHoc.xml";

        public static List<MonHoc> GetAll()
        {
            var doc = XmlHelper.LoadXml(FileName);
            var list = new List<MonHoc>();
            foreach (var el in doc.Descendants("MonHoc"))
            {
                list.Add(new MonHoc
                {
                    MaMonHoc = el.Element("MaMonHoc")?.Value,
                    TenMonHoc = el.Element("TenMonHoc")?.Value,
                    MoTa = el.Element("MoTa")?.Value
                });
            }
            return list;
        }

        public static MonHoc GetById(string maMonHoc)
        {
            var doc = XmlHelper.LoadXml(FileName);
            var el = doc.Descendants("MonHoc").FirstOrDefault(x => x.Element("MaMonHoc")?.Value == maMonHoc);
            if (el == null) return null;
            return new MonHoc { MaMonHoc = el.Element("MaMonHoc")?.Value, TenMonHoc = el.Element("TenMonHoc")?.Value, MoTa = el.Element("MoTa")?.Value };
        }

        public static bool Exists(string maMonHoc)
        {
            var doc = XmlHelper.LoadXml(FileName);
            return doc != null && doc.Descendants("MonHoc").Any(x => x.Element("MaMonHoc")?.Value == maMonHoc);
        }

        public static void Insert(MonHoc mh)
        {
            // Sửa: Thêm kiểm tra phân quyền (VD: Admin mới được thêm - tùy logic của bạn, ở đây tôi giữ nguyên cho Giáo viên)
            if (!Regex.IsMatch(mh.MaMonHoc, @"^MH\d{3}$"))
                throw new Exception("Mã môn học phải có định dạng MHxxx (VD: MH001).");
            if (Exists(mh.MaMonHoc))
                throw new Exception("Mã môn học đã tồn tại!");

            var doc = XmlHelper.LoadXml(FileName);
            XElement newMonHoc = new XElement("MonHoc",
                new XElement("MaMonHoc", mh.MaMonHoc),
                new XElement("TenMonHoc", mh.TenMonHoc)
            );
            if (!string.IsNullOrEmpty(mh.MoTa)) newMonHoc.Add(new XElement("MoTa", mh.MoTa));

            doc.Root.Add(newMonHoc);

            // Sửa: Kiểm tra FK với XDocument mới
            var fkErrors = ForeignKeyChecker.CheckAll(newMonHoc: doc);
            if (fkErrors.Count > 0) throw new Exception("Dữ liệu vi phạm khóa ngoại:\n" + string.Join("\n", fkErrors));

            XmlHelper.SaveXml(doc, FileName);
        }

        public static void Update(MonHoc mh)
        {
            var doc = XmlHelper.LoadXml(FileName);
            var el = doc.Descendants("MonHoc").FirstOrDefault(x => x.Element("MaMonHoc")?.Value == mh.MaMonHoc);
            if (el == null) throw new Exception("Không tìm thấy môn học cần sửa.");

            el.Element("TenMonHoc").Value = mh.TenMonHoc;
            if (el.Element("MoTa") != null)
            {
                if (string.IsNullOrEmpty(mh.MoTa)) el.Element("MoTa").Remove();
                else el.Element("MoTa").Value = mh.MoTa;
            }
            else if (!string.IsNullOrEmpty(mh.MoTa)) el.Add(new XElement("MoTa", mh.MoTa));

            // Sửa: Kiểm tra FK với XDocument mới
            var fkErrors = ForeignKeyChecker.CheckAll(newMonHoc: doc);
            if (fkErrors.Count > 0) throw new Exception("Dữ liệu vi phạm khóa ngoại:\n" + string.Join("\n", fkErrors));

            XmlHelper.SaveXml(doc, FileName);
        }

        public static void Delete(string maMonHoc)
        {
            // Sửa: Kiểm tra phân quyền
            if (!NguoiDungDAL.CanDelete(Session.CurrentUser))
                throw new Exception("Bạn không có quyền xóa môn học!");

            // Sửa: Nếu đọc file tham chiếu lỗi, phải báo lỗi, không được tiếp tục
            var cauHoiDoc = XmlHelper.LoadXml("CauHoi.xml");
            if (cauHoiDoc == null) throw new Exception("Không thể đọc CauHoi.xml để kiểm tra ràng buộc.");
            if (cauHoiDoc.Descendants("CauHoi").Any(x => x.Element("MaMonHoc")?.Value == maMonHoc))
                throw new Exception("Không thể xóa! Môn học này đang chứa câu hỏi trong ngân hàng.");

            var deThiDoc = XmlHelper.LoadXml("DeThi.xml");
            if (deThiDoc == null) throw new Exception("Không thể đọc DeThi.xml để kiểm tra ràng buộc.");
            if (deThiDoc.Descendants("DeThi").Any(x => x.Element("MaMonHoc")?.Value == maMonHoc))
                throw new Exception("Không thể xóa! Môn học này đang được sử dụng trong các đề thi.");

            var doc = XmlHelper.LoadXml(FileName);
            var el = doc.Descendants("MonHoc").FirstOrDefault(x => x.Element("MaMonHoc")?.Value == maMonHoc);
            if (el != null)
            {
                el.Remove();
                XmlHelper.SaveXml(doc, FileName);
            }
        }
    }
}