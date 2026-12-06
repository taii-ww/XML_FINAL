using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Final_XML.Helpers;
using Final_XML.Models;

namespace Final_XML.DAL
{
    public static class NguoiDungDAL
    {
        private const string FileName = "NguoiDung.xml";

        // 1. Đăng nhập
        public static NguoiDung Login(string username, string password)
        {
            var doc = XmlHelper.LoadXml(FileName);
            if (doc == null) return null;

            string hashedPassword = SecurityHelper.Sha256Hex(password);

            var userElement = doc.Descendants("NguoiDung")
                .FirstOrDefault(x => x.Element("TenDangNhap")?.Value == username
                                  && x.Element("MatKhau")?.Value == hashedPassword);

            if (userElement != null)
            {
                return new NguoiDung
                {
                    TenDangNhap = userElement.Element("TenDangNhap")?.Value,
                    MatKhau = userElement.Element("MatKhau")?.Value,
                    HoTen = userElement.Element("HoTen")?.Value,
                    Quyen = userElement.Element("Quyen")?.Value
                };
            }
            return null;
        }

        // 2. Lấy tất cả người dùng
        public static List<NguoiDung> GetAll()
        {
            var list = new List<NguoiDung>();
            var doc = XmlHelper.LoadXml(FileName);
            if (doc == null) return list;

            foreach (var el in doc.Descendants("NguoiDung"))
            {
                list.Add(new NguoiDung
                {
                    TenDangNhap = el.Element("TenDangNhap")?.Value,
                    MatKhau = el.Element("MatKhau")?.Value,
                    HoTen = el.Element("HoTen")?.Value,
                    Quyen = el.Element("Quyen")?.Value
                });
            }
            return list;
        }

        // 3. Thêm người dùng mới
        public static void Insert(NguoiDung nd, string plainPassword)
        {
            if (!CanManageUsers(Session.CurrentUser)) throw new Exception("Bạn không có quyền quản lý người dùng!");
            var doc = XmlHelper.LoadXml(FileName);
            if (doc == null) return;

            if (doc.Descendants("NguoiDung").Any(x => x.Element("TenDangNhap")?.Value == nd.TenDangNhap))
                throw new Exception("Tên đăng nhập đã tồn tại!");

            XElement newUser = new XElement("NguoiDung",
                new XElement("TenDangNhap", nd.TenDangNhap),
                new XElement("MatKhau", SecurityHelper.Sha256Hex(plainPassword)), // Lưu mật khẩu đã băm
                new XElement("HoTen", nd.HoTen),
                new XElement("Quyen", nd.Quyen)
            );

            doc.Root.Add(newUser);
            XmlHelper.SaveXml(doc, FileName);
        }

        // 4. Cập nhật thông tin (không đổi mật khẩu)
        public static void Update(NguoiDung nd)
        {
            if (!CanManageUsers(Session.CurrentUser)) throw new Exception("Bạn không có quyền quản lý người dùng!");
            var doc = XmlHelper.LoadXml(FileName);
            if (doc == null) return;

            var userElement = doc.Descendants("NguoiDung")
                .FirstOrDefault(x => x.Element("TenDangNhap")?.Value == nd.TenDangNhap);

            if (userElement != null)
            {
                userElement.Element("HoTen").Value = nd.HoTen;
                userElement.Element("Quyen").Value = nd.Quyen;
                XmlHelper.SaveXml(doc, FileName);
            }
        }

        // 5. Xóa người dùng (có kiểm tra ràng buộc)
        public static void Delete(string username)
        {
            if (!CanManageUsers(Session.CurrentUser)) throw new Exception("Bạn không có quyền quản lý người dùng!");
            // Quy tắc toàn vẹn: Không tự xóa chính mình
            if (Session.CurrentUser != null && Session.CurrentUser.TenDangNhap == username)
                throw new Exception("Không thể tự xóa tài khoản đang đăng nhập!");

            // Quy tắc toàn vẹn: Không xóa người đã tạo đề thi
            var deThiDoc = XmlHelper.LoadXml("DeThi.xml");
            if (deThiDoc != null && deThiDoc.Descendants("DeThi").Any(x => x.Element("NguoiTao")?.Value == username))
                throw new Exception("Người dùng này đã tạo đề thi, không thể xóa!");

            var doc = XmlHelper.LoadXml(FileName);
            if (doc == null) return;

            var userElement = doc.Descendants("NguoiDung")
                .FirstOrDefault(x => x.Element("TenDangNhap")?.Value == username);

            if (userElement != null)
            {
                userElement.Remove();
                XmlHelper.SaveXml(doc, FileName);
            }
        }

        // 6. Đổi mật khẩu
        public static void ChangePassword(string username, string oldPw, string newPw)
        {
            var doc = XmlHelper.LoadXml(FileName);
            if (doc == null) return;

            var userElement = doc.Descendants("NguoiDung")
                .FirstOrDefault(x => x.Element("TenDangNhap")?.Value == username);

            if (userElement == null) throw new Exception("Không tìm thấy người dùng.");

            string hashedOldPw = SecurityHelper.Sha256Hex(oldPw);
            if (userElement.Element("MatKhau")?.Value != hashedOldPw)
                throw new Exception("Mật khẩu cũ không chính xác!");

            userElement.Element("MatKhau").Value = SecurityHelper.Sha256Hex(newPw);
            XmlHelper.SaveXml(doc, FileName);
        }

        // --- PHÂN QUYỀN ---
        public static bool CanDelete(NguoiDung user) => user != null && user.Quyen == "Admin";
        public static bool CanManageUsers(NguoiDung user) => user != null && user.Quyen == "Admin";
        public static bool CanDeleteMonHoc(NguoiDung user) => user != null && user.Quyen == "Admin";
    }
}