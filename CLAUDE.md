# ExamBank — Hướng dẫn cho Claude

## Tổng quan & Tech Stack
- **Đề tài:** Quản lý đề thi trắc nghiệm (WinForms C# / .NET Framework 4.8).
- **Lưu trữ:** XML (`Data/`) + XSD (`Schemas/`) + XSLT (`Styles/`). Không dùng SQL.
- **Công nghệ chính:** LINQ to XML (`XDocument`), XPath (`System.Xml.XPath`), SHA-256.
- **Tài liệu gốc:** `Docs/ProjectBackground.md` (v2.2) và `Docs/TaskAssignment.md` (cá nhân). Chỉ đọc khi cần tra cứu chi tiết.

## Cấu trúc thư mục
- `Data/`: `CauHoi.xml`, `DeThi.xml`, `MonHoc.xml`, `NguoiDung.xml`
- `Schemas/`: `CauHoi.xsd`, `DeThi.xsd`, `MonHoc.xsd`, `NguoiDung.xsd`
- `Styles/`: `DeThi.xsl`, `DeThi_Print.xsl`
- `Models/`, `DAL/`, `Helpers/`, `Forms/`

## Quy tắc bắt buộc (Không được vi phạm)
1. **Không có `ChiTietDeThi.xml/.xsd`:** Chi tiết đề lưu nested trong `DeThi.xml` qua `<CacCauHoi><MaCauHoi>...</MaCauHoi></CacCauHoi>`. Thứ tự xuất hiện = `ThuTu` (1..n).
2. **Đường dẫn:** Luôn dùng `Application.StartupPath + "\\Data\\..."` (qua `XmlHelper`). Cấm hard-code đường dẫn ổ đĩa.
3. **Bảo mật & Phân quyền:**
   - Mật khẩu lưu SHA-256 hex thường 64 ký tự (`[0-9a-f]{64}`).
   - `DeThi.NguoiTao` tự động lấy từ `Session.CurrentUser.TenDangNhap`.
   - Chỉ `Admin` mới được xóa Môn học, Câu hỏi, Đề thi và quản lý User (`GiaoVien` không có quyền xóa).
4. **Truy vấn XML:**
   - Lọc theo môn/độ khó dùng XPath (`XPathSelectElements`).
   - Tìm từ khóa dùng LINQ `Contains(..., StringComparison.OrdinalIgnoreCase)` (cấm nối chuỗi tìm kiếm trực tiếp vào XPath).
5. **An toàn dữ liệu:** Mọi thao tác đọc/ghi phải có `try-catch`, validate XSD + kiểm tra khóa ngoại (`ForeignKeyChecker`) trước khi lưu.

## Quy trình làm việc
- Trước khi bắt đầu task mới, đọc `PROGRESS.md` để biết đang ở đâu.
- Khi làm xong task nào, cập nhật trạng thái vào `PROGRESS.md` và commit với message `[Mã-Task] Mô tả ngắn`.