using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.Xml.XPath;
using Final_XML.Helpers;
using Final_XML.Models;

namespace Final_XML.DAL
{
    public static class CauHoiDAL
    {
        private const string FileName = "CauHoi.xml";

        private static CauHoi Parse(XElement el) => el == null ? null : new CauHoi
        {
            MaCauHoi = el.Element("MaCauHoi")?.Value,
            LoaiCauHoi = el.Element("LoaiCauHoi")?.Value ?? "TracNghiem",
            NoiDung = el.Element("NoiDung")?.Value,
            DapAnA = el.Element("DapAnA")?.Value,
            DapAnB = el.Element("DapAnB")?.Value,
            DapAnC = el.Element("DapAnC")?.Value,
            DapAnD = el.Element("DapAnD")?.Value,
            DapAnDung = el.Element("DapAnDung")?.Value,
            DoKho = int.TryParse(el.Element("DoKho")?.Value, out int dk) ? dk : 1,
            MaMonHoc = el.Element("MaMonHoc")?.Value
        };

        public static List<CauHoi> GetAll() => XmlHelper.LoadXml(FileName).Descendants("CauHoi").Select(Parse).ToList();

        public static List<CauHoi> GetByMonHoc(string maMonHoc) => XmlHelper.LoadXml(FileName)
            .XPathSelectElements($"/DanhSachCauHoi/CauHoi[MaMonHoc='{maMonHoc}']").Select(Parse).ToList();

        public static List<CauHoi> GetByDoKho(string maMonHoc, int doKho) => XmlHelper.LoadXml(FileName)
            .XPathSelectElements($"/DanhSachCauHoi/CauHoi[MaMonHoc='{maMonHoc}' and DoKho='{doKho}']").Select(Parse).ToList();

        public static int CountByMonHoc(string maMonHoc, int doKho) => XmlHelper.LoadXml(FileName)
            .XPathSelectElements($"/DanhSachCauHoi/CauHoi[MaMonHoc='{maMonHoc}' and DoKho='{doKho}']").Count();

        public static List<CauHoi> Search(string keyword, string maMonHoc = null)
        {
            var query = XmlHelper.LoadXml(FileName).Descendants("CauHoi").AsEnumerable();
            if (!string.IsNullOrWhiteSpace(maMonHoc)) query = query.Where(x => x.Element("MaMonHoc")?.Value == maMonHoc);
            if (!string.IsNullOrWhiteSpace(keyword)) query = query.Where(x => (x.Element("NoiDung")?.Value ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
            return query.Select(Parse).ToList();
        }

        public static void Insert(CauHoi ch)
        {
            if (!Regex.IsMatch(ch.MaCauHoi, @"^CH\d{3}$")) throw new Exception("Mã câu hỏi phải có định dạng CHxxx.");
            var doc = XmlHelper.LoadXml(FileName);
            if (doc.Descendants("CauHoi").Any(x => x.Element("MaCauHoi")?.Value == ch.MaCauHoi)) throw new Exception("Mã câu hỏi đã tồn tại!");

            XElement newCauHoi = new XElement("CauHoi",
                new XElement("MaCauHoi", ch.MaCauHoi),
                new XElement("LoaiCauHoi", string.IsNullOrWhiteSpace(ch.LoaiCauHoi) ? "TracNghiem" : ch.LoaiCauHoi),
                new XElement("NoiDung", ch.NoiDung)
            );

            if (ch.LoaiCauHoi != "TuLuan")
            {
                newCauHoi.Add(
                    new XElement("DapAnA", ch.DapAnA), new XElement("DapAnB", ch.DapAnB),
                    new XElement("DapAnC", ch.DapAnC), new XElement("DapAnD", ch.DapAnD)
                );
            }

            if (!string.IsNullOrWhiteSpace(ch.DapAnDung))
                newCauHoi.Add(new XElement("DapAnDung", ch.DapAnDung));

            newCauHoi.Add(new XElement("DoKho", ch.DoKho), new XElement("MaMonHoc", ch.MaMonHoc));

            doc.Root.Add(newCauHoi);

            var fkErrors = ForeignKeyChecker.CheckAll(newCauHoi: doc);
            if (fkErrors.Count > 0) throw new Exception("Dữ liệu vi phạm khóa ngoại:\n" + string.Join("\n", fkErrors));

            XmlHelper.SaveXml(doc, FileName);
        }

        public static void Update(CauHoi ch)
        {
            var doc = XmlHelper.LoadXml(FileName);
            var el = doc.Descendants("CauHoi").FirstOrDefault(x => x.Element("MaCauHoi")?.Value == ch.MaCauHoi);
            if (el == null) throw new Exception("Không tìm thấy câu hỏi.");

            string currentMaMon = el.Element("MaMonHoc")?.Value;
            if (currentMaMon != ch.MaMonHoc)
            {
                var deThiDoc = XmlHelper.LoadXml("DeThi.xml");
                if (deThiDoc.Descendants("DeThi").Any(d => d.Element("CacCauHoi")?.Elements("MaCauHoi").Any(c => c.Value == ch.MaCauHoi) == true))
                    throw new Exception("Không thể đổi môn học! Câu hỏi này đang nằm trong một đề thi.");
            }

            EnsureChildAfter(el, "LoaiCauHoi", string.IsNullOrWhiteSpace(ch.LoaiCauHoi) ? "TracNghiem" : ch.LoaiCauHoi, "MaCauHoi");
            el.Element("NoiDung").Value = ch.NoiDung;
            el.Element("DoKho").Value = ch.DoKho.ToString();
            el.Element("MaMonHoc").Value = ch.MaMonHoc;

            if (ch.LoaiCauHoi == "TuLuan")
            {
                el.Element("DapAnA")?.Remove();
                el.Element("DapAnB")?.Remove();
                el.Element("DapAnC")?.Remove();
                el.Element("DapAnD")?.Remove();
                SetDapAnDung(el, ch.DapAnDung);
            }
            else
            {
                EnsureChildAfter(el, "DapAnA", ch.DapAnA, "NoiDung");
                EnsureChildAfter(el, "DapAnB", ch.DapAnB, "DapAnA");
                EnsureChildAfter(el, "DapAnC", ch.DapAnC, "DapAnB");
                EnsureChildAfter(el, "DapAnD", ch.DapAnD, "DapAnC");
                SetDapAnDung(el, ch.DapAnDung);
            }

            var fkErrors = ForeignKeyChecker.CheckAll(newCauHoi: doc);
            if (fkErrors.Count > 0) throw new Exception("Dữ liệu vi phạm khóa ngoại:\n" + string.Join("\n", fkErrors));

            XmlHelper.SaveXml(doc, FileName);
        }

        public static void Delete(string maCauHoi)
        {
            if (!NguoiDungDAL.CanDelete(Session.CurrentUser))
                throw new Exception("Bạn không có quyền xóa câu hỏi!");

            var deThiDoc = XmlHelper.LoadXml("DeThi.xml");
            if (deThiDoc.Descendants("DeThi").Any(d => d.Element("CacCauHoi")?.Elements("MaCauHoi").Any(c => c.Value == maCauHoi) == true))
                throw new Exception("Không thể xóa! Câu hỏi này đang được sử dụng trong một đề thi.");

            var doc = XmlHelper.LoadXml(FileName);
            var el = doc.Descendants("CauHoi").FirstOrDefault(x => x.Element("MaCauHoi")?.Value == maCauHoi);
            if (el != null) { el.Remove(); XmlHelper.SaveXml(doc, FileName); }
        }

        private static void EnsureChildAfter(XElement parent, string name, string value, string afterName)
        {
            var node = parent.Element(name);
            if (node != null)
            {
                node.Value = value ?? "";
                return;
            }
            var neu = new XElement(name, value ?? "");
            var after = parent.Element(afterName);
            if (after != null) after.AddAfterSelf(neu);
            else parent.AddFirst(neu);
        }

        private static void SetDapAnDung(XElement el, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                el.Element("DapAnDung")?.Remove();
                return;
            }
            var node = el.Element("DapAnDung");
            if (node != null)
            {
                node.Value = value;
                return;
            }
            var before = el.Element("DoKho");
            if (before != null) before.AddBeforeSelf(new XElement("DapAnDung", value));
            else el.Add(new XElement("DapAnDung", value));
        }
    }
}
