---
name: xml-crud
description: Khuôn mẫu chuẩn để viết DAL, Validate XSD, ForeignKeyChecker và XSLT cho dự án ExamBank. Dùng khi tạo hoặc sửa code trong DAL/, Helpers/, Schemas/, Styles/.
---

# Quy chuẩn Code XML & DAL — ExamBank

## 1. Cấu trúc thẻ XML chuẩn
- `MonHoc.xml`: `<DanhSachMonHoc><MonHoc><MaMonHoc>MH001</MaMonHoc><TenMonHoc/><MoTa/></MonHoc></DanhSachMonHoc>`
- `CauHoi.xml`: `<DanhSachCauHoi><CauHoi><MaCauHoi>CH001</MaCauHoi><NoiDung/><DapAnA/><DapAnB/><DapAnC/><DapAnD/><DapAnDung>A|B|C|D</DapAnDung><DoKho>1|2|3</DoKho><MaMonHoc>MH001</MaMonHoc></CauHoi></DanhSachCauHoi>`
- `DeThi.xml`: `<DanhSachDeThi><DeThi><MaDeThi>DT001</MaDeThi><TenDeThi/><MaMonHoc>MH001</MaMonHoc><NguoiTao/><ThoiGianLamBai>45</ThoiGianLamBai><NgayTao>yyyy-MM-dd</NgayTao><CacCauHoi><MaCauHoi>CH001</MaCauHoi></CacCauHoi></DeThi></DanhSachDeThi>`
- `NguoiDung.xml`: `<DanhSachNguoiDung><NguoiDung><TenDangNhap/><MatKhau>sha256_64_hex</MatKhau><HoTen/><Quyen>Admin|GiaoVien</Quyen></NguoiDung></DanhSachNguoiDung>`

## 2. Ràng buộc khóa ngoại & Toàn vẹn (Bắt buộc check bằng C#)
XSD 1.0 không check được khóa ngoại chéo file, phải kiểm tra trong `ForeignKeyChecker` và trước khi `Delete`/`Update` ở DAL:
1. `CauHoi.MaMonHoc` -> tồn tại trong `MonHoc.xml`.
2. `DeThi.MaMonHoc` -> tồn tại trong `MonHoc.xml`.
3. `DeThi.NguoiTao` -> tồn tại trong `NguoiDung.xml`.
4. Mọi `DeThi/CacCauHoi/MaCauHoi` -> tồn tại trong `CauHoi.xml`.
5. **Cùng môn:** Mọi câu hỏi trong `DeThi` phải có `CauHoi.MaMonHoc == DeThi.MaMonHoc`.
6. **Chặn xóa/sửa:**
   - Không xóa `MonHoc` nếu còn `CauHoi` hoặc `DeThi` thuộc môn đó.
   - Không xóa `CauHoi` hoặc đổi `CauHoi.MaMonHoc` nếu câu đang nằm trong `DeThi`.
   - Không xóa `NguoiDung` nếu đã tạo `DeThi` hoặc đang là `Session.CurrentUser`.
7. **Giới hạn mã tự tăng:** Định dạng `MH\d{3}`, `CH\d{3}`, `DT\d{3}`. Nếu vượt `999` phải ném `Exception` rõ ràng.

## 3. Quy tắc viết DAL & XSLT
- **Ghi file an toàn:** Sửa `XDocument` trong bộ nhớ -> Validate với XSD tương ứng -> Nếu hợp lệ mới gọi `XmlHelper.SaveXml()` (ghi file tạm rồi replace), nếu lỗi ném `Exception` để rollback.
- **XSLT (`DeThi.xsl` / `DeThi_Print.xsl`):**
  - Load trong C# phải bật: `new XsltSettings(enableDocumentFunction: true, enableScript: false)` kèm `new XmlUrlResolver()`.
  - Truyền 3 tham số qua `XsltArgumentList`: `maDeThi`, `cauHoiPath`, `monHocPath` (dùng `new Uri(path).AbsoluteUri`).