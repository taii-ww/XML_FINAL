# BÁO CÁO ĐỒ ÁN MÔN HỌC

## TRANG BÌA

**TRƯỜNG ĐẠI HỌC**  
**KHOA CÔNG NGHỆ THÔNG TIN**

---

**MÔN HỌC:** Công nghệ XML

**ĐỀ TÀI:**  
# QUẢN LÝ ĐỀ THI TRẮC NGHIỆM  
**(EXAM BANK)**

*Ứng dụng WinForms C# lưu trữ dữ liệu bằng XML – XSD – XSLT*

---

Sinh viên thực hiện: *(để trống)*  
Mã số sinh viên: *(để trống)*  
Lớp: *(để trống)*  
Giảng viên hướng dẫn: *(để trống)*

---

# LỜI MỞ ĐẦU

Trong bối cảnh chuyển đổi số giáo dục, việc tổ chức, lưu trữ và tái sử dụng ngân hàng câu hỏi – đề thi không còn phù hợp nếu chỉ dựa trên tệp Word, Excel rời rạc. Dữ liệu đề thi vốn có cấu trúc phân cấp rõ ràng: một đề gồm nhiều câu, mỗi câu thuộc một môn, có độ khó và loại hình (trắc nghiệm hoặc tự luận). Đây chính là thế mạnh của **XML** — ngôn ngữ đánh dấu cho phép mô tả dữ liệu có cấu trúc, độc lập nền tảng, dễ trao đổi và dễ kiểm tra tính hợp lệ.

Môn học **Công nghệ XML** yêu cầu sinh viên không chỉ hiểu cú pháp XML mà còn vận dụng được **XSD** (ràng buộc lược đồ), **XSLT** (biến đổi trình bày), **XPath / LINQ to XML** (truy vấn) và tích hợp chúng vào một ứng dụng hoàn chỉnh. Đề tài **Quản lý đề thi trắc nghiệm (Exam Bank)** được lựa chọn vì vừa sát nghiệp vụ nhà trường, vừa khai thác tối đa đặc trưng lồng nhau của XML: chi tiết đề thi được lưu *nested* trong `DeThi.xml` thay vì tách bảng quan hệ như CSDL truyền thống.

Báo cáo trình bày quá trình khảo sát, phân tích, thiết kế và cài đặt hệ thống Exam Bank trên nền **WinForms C# / .NET Framework 4.8**, với kho dữ liệu gồm bốn file XML (`MonHoc`, `CauHoi`, `DeThi`, `NguoiDung`), bốn lược đồ XSD tương ứng, hai stylesheet XSLT (bản xem và bản in) và các module LINQ to XML, kiểm tra khóa ngoại, xuất HTML/PDF.

---

# MỤC LỤC

*(Để trống — sinh viên cập nhật số trang sau khi chèn ảnh và xuất Word/PDF.)*

---

# CHƯƠNG 1: GIỚI THIỆU

## I. Ích lợi khi sử dụng XML

XML (eXtensible Markup Language) mang lại nhiều lợi ích trực tiếp cho bài toán quản lý đề thi:

1. **Cấu trúc phân cấp tự nhiên.** Một đề thi chứa danh sách mã câu hỏi; một câu hỏi chứa nội dung, đáp án và thuộc tính độ khó. XML lồng thẻ (`<DeThi>` → `<CacCauHoi>` → `<MaCauHoi>`) phản ánh đúng quan hệ 1–n mà không cần bảng trung gian vật lý.
2. **Tách dữ liệu khỏi trình bày.** Cùng một `DeThi.xml`, stylesheet `DeThi.xsl` tạo bản xem có đáp án, `DeThi_Print.xsl` tạo bản in cho thí sinh (dòng kẻ chấm cho tự luận, ẩn đáp án đúng).
3. **Kiểm tra hợp lệ bằng lược đồ.** XSD quy định kiểu, độ dài, mẫu mã (`CH\d{3}`, `DT\d{3}`, `MH\d{3}`), khóa chính `xs:key` và ràng buộc không trùng câu trong một đề (`xs:unique`). Mọi lần đọc/ghi đều validate trước khi chấp nhận.
4. **Độc lập hệ quản trị CSDL.** Toàn bộ kho nằm trong thư mục `Data/`, dễ sao lưu, dễ mang theo, phù hợp đồ án môn học và môi trường triển khai nhỏ.
5. **Truy vấn linh hoạt.** LINQ to XML lọc theo từ khóa (không nhúng chuỗi người dùng vào XPath); XPath dùng cho lọc theo môn và độ khó — đúng cấu trúc cây.
6. **Trao đổi và hiển thị.** Xuất HTML UTF-8 mở bằng trình duyệt; xuất PDF (iTextSharp, font Arial `IDENTITY_H`) giữ tiếng Việt.

Những đặc điểm trên khiến XML phù hợp hơn SQL thuần cho phạm vi đề tài: dữ liệu vừa phải, cấu trúc sâu, yêu cầu môn học nhấn mạnh XSD/XSLT.

## II. Mục tiêu đề tài

Xây dựng ứng dụng **Exam Bank** cho phép giáo viên và quản trị viên:

- Quản lý môn học, ngân hàng câu hỏi (trắc nghiệm bốn lựa chọn và tự luận có đáp án gợi ý).
- Tạo đề thi **tự động** (bốc ngẫu nhiên theo số câu dễ / trung bình / khó) và **thủ công** (tích chọn trên lưới).
- Xem đề trên WebBrowser nội bộ nhờ XSLT (`document()` + `xsl:key` đọc chéo `CauHoi.xml`, `MonHoc.xml`).
- Xuất HTML và PDF (bản có đáp án hoặc bản in).
- Kiểm tra hợp lệ XSD và toàn vẹn tham chiếu (khóa ngoại chéo giữa bốn file XML).
- Phân quyền **Admin** / **Giáo viên**; mật khẩu lưu SHA-256.
- Thống kê số câu, số đề theo môn và theo độ khó.

## III. Phạm vi và yêu cầu

### 1. Phạm vi

- Ứng dụng desktop WinForms, chạy trên Windows, .NET Framework 4.8.
- Dữ liệu: XML + XSD + XSLT; **không dùng SQL Server / Access**.
- Người dùng: Admin và Giáo viên (không có module thí sinh làm bài trực tuyến trong phiên bản này).

### 2. Yêu cầu bắt buộc của môn học (đã hiện thực)

| Yêu cầu | Cách đáp ứng trong Exam Bank |
| :--- | :--- |
| CSDL dạng XML | `Data/MonHoc.xml`, `CauHoi.xml`, `DeThi.xml`, `NguoiDung.xml` |
| Lược đồ XSD | `Schemas/*.xsd` — pattern mã, kiểu độ khó 1–3, `LoaiCauHoi`, khóa `xs:key` / `xs:unique` |
| Biến đổi XSLT | `Styles/DeThi.xsl`, `DeThi_Print.xsl`; `XslHelper` bật `document()` |
| CRUD trên XML | DAL: Insert / Update / Delete / Search qua `XDocument` |
| Hiển thị trình duyệt | `WebBrowser` + HTML từ XSLT; xuất file `.html` UTF-8 BOM |
| Kiểm tra hợp lệ | `XmlHelper.LoadXml` / `SaveXml` luôn validate XSD; ghi file tạm rồi `File.Replace` |

### 3. Yêu cầu nghiệp vụ bổ sung

- Hai loại câu hỏi: `TracNghiem` và `TuLuan`.
- Tạo đề tự động và thủ công; mã đề `DTxxx`, tối đa DT999.
- Chỉ Admin được xóa môn / câu / đề và quản lý người dùng.
- Không xóa câu đang nằm trong đề; không xóa môn đang có câu hoặc đề; không xóa user đã tạo đề.
- Giao diện Guna UI2; xuất PDF iTextSharp.

---

# CHƯƠNG 2: NỘI DUNG

## I. Khảo sát nghiệp vụ

### 1. Khảo sát và đánh giá hiện trạng

Trước khi có phần mềm, quy trình ra đề tại nhiều đơn vị đào tạo diễn ra thủ công:

- Ngân hàng câu hỏi nằm rải rác trong các file Word theo từng giảng viên.
- Tạo đề 40 câu thường mất 45–90 phút: copy–paste, đánh số lại, dễ trùng câu giữa các đề.
- Không có chuẩn mã câu, mã môn; tìm theo độ khó phải đọc lần lượt.
- Không có cơ chế chặn đề thiếu đáp án hoặc sai định dạng.
- Thống kê “môn X còn bao nhiêu câu khó” phải đếm tay.
- Phân quyền chỉ dựa trên chia sẻ thư mục mạng, không gắn người tạo đề.

Hệ thống Exam Bank tập trung dữ liệu vào XML có lược đồ, tự động bốc đề, kiểm tra hợp lệ và xuất bản in thống nhất.

**[Chèn ảnh: Sơ đồ hiện trạng quản lý đề thi thủ công bằng Word/Excel]**

### 2. Mô hình hoạt động nghiệp vụ của hệ thống quản lý đề thi

Quy trình sau khi triển khai:

1. **Admin** đăng nhập → tạo môn học, tạo tài khoản giáo viên.
2. **Giáo viên** đăng nhập → nhập câu hỏi (chọn môn, độ khó, loại TN/TL).
3. **Ra đề:** chọn môn, nhập tên đề, thời gian; *Tạo tự động* (số câu từng độ khó) hoặc *Tạo thủ công* (tích chọn lưới). Hệ thống sinh `MaDeThi`, ghi `NguoiTao` từ phiên đăng nhập, lưu danh sách `<MaCauHoi>` theo thứ tự (chính là thứ tự câu trong đề).
4. **Xem / in / xuất:** form Xem đề thi render XSLT; xuất HTML hoặc PDF.
5. **Thống kê:** tổng câu hỏi, đề, người dùng, môn; phân bố theo môn và độ khó.
6. **Toàn vẹn:** xóa bị chặn nếu còn tham chiếu; mọi ghi file đều backup và validate XSD.

**[Chèn ảnh: Sơ đồ quy trình nghiệp vụ Exam Bank]**

---

## II. Phân tích thiết kế hệ thống

### 1. Mô tả vấn đề

Cần một ứng dụng desktop giúp nhà trường quản lý ngân hàng câu hỏi nhiều môn, nhiều độ khó, hai dạng câu; tạo đề nhanh; xuất đề chuẩn; đảm bảo dữ liệu XML luôn đúng lược đồ và khóa ngoại; phân tách quyền Admin và Giáo viên.

### 2. Đặc tả yêu cầu chức năng

#### 2.1. Đăng nhập và phiên làm việc

- Xác thực `TenDangNhap` + mật khẩu băm SHA-256 so với `NguoiDung.xml`.
- Lưu `Session.CurrentUser` (họ tên, quyền) cho toàn bộ form.
- Đổi mật khẩu: kiểm tra mật khẩu cũ, ghi hash mới.

#### 2.2. Quản lý môn học

- CRUD mã `MHxxx`, tên (tối đa 100 ký tự), mô tả tùy chọn (255).
- Xóa: chỉ Admin; chặn nếu còn câu hỏi hoặc đề thi thuộc môn.

#### 2.3. Quản lý câu hỏi

- CRUD mã `CHxxx`; loại `TracNghiem` / `TuLuan`; nội dung tối đa 500 ký tự; độ khó 1–3; thuộc một môn.
- Trắc nghiệm: bắt buộc bốn đáp án (mỗi đáp án 1–255) và một đáp án đúng A/B/C/D.
- Tự luận: không lưu A–D; đáp án gợi ý tùy chọn (tối đa 500).
- Tìm kiếm theo từ khóa (LINQ, không phân biệt hoa thường) và lọc môn.
- Không đổi môn nếu câu đang nằm trong đề; không xóa câu đang được dùng.

#### 2.4. Tạo đề thi

- **Tự động:** chọn môn, số câu dễ/TB/khó; kiểm tra đủ ngân hàng; `Guid` xáo trộn; sinh mã `SinhMaDeThiMoi` (chặn vượt DT999).
- **Thủ công:** lưới checkbox; ít nhất một câu; cùng môn với đề.
- `NguoiTao` luôn lấy từ Session, không nhận từ form.

#### 2.5. Xem đề, xuất HTML/PDF

- Danh sách đề; bản thường (tô đáp án đúng, gợi ý tự luận) / bản in (dòng chấm, không đáp án).
- XSLT `document()` nạp `CauHoi.xml`, `MonHoc.xml`.
- PDF: font Unicode; nhánh tự luận kẻ dòng, nhánh trắc nghiệm A–D.

#### 2.6. Thống kê

- Tổng quan: số câu, số đề, số user, số môn.
- Lưới: số câu theo môn; số câu theo môn–độ khó (`GroupBy`); số đề theo môn.

#### 2.7. Quản lý người dùng (chỉ Admin)

- Form `QLNguoiDung`: danh sách tài khoản (ẩn cột hash mật khẩu) + nhập tên đăng nhập, mật khẩu, họ tên, quyền (`Admin` / `GiaoVien`).
- **Thêm:** mật khẩu lưu SHA-256; không trùng `TenDangNhap`.
- **Sửa:** họ tên và quyền; không đổi mật khẩu trên form này (dùng Đổi mật khẩu).
- **Xóa:** chặn tự xóa tài khoản đang đăng nhập; chặn xóa user đã tạo đề thi.
- Menu Main chỉ hiện nút **Quản lý Người dùng** khi `Session.CurrentUser.Quyen == "Admin"`. Giáo viên không thấy nút; DAL `CanManageUsers` từ chối Insert/Update/Delete nếu không phải Admin.

#### 2.8. Phân quyền

| Thao tác | Admin | Giáo viên |
| :--- | :---: | :---: |
| Đăng nhập, đổi mật khẩu | Có | Có |
| Xem / tìm môn, câu, đề, thống kê | Có | Có |
| Thêm / sửa môn, câu; tạo đề; xuất file | Có | Có |
| Xóa môn / câu / đề | Có | Không |
| Xem form / menu Quản lý người dùng | Có | Không |
| Thêm / sửa / xóa tài khoản | Có | Không |

Kiểm tra quyền thực hiện **tại DAL** (`CanDelete`, `CanManageUsers`), đồng thời ẩn nút Xóa và ẩn menu Quản lý Người dùng với Giáo viên.

---

## III. Thiết kế cơ sở dữ liệu

Hệ thống dùng bốn tài liệu XML tương đương bốn thực thể logic. Chi tiết đề **không** tách file: lồng trong `DeThi.xml`.

### 1. Mô hình phân cấp chức năng

```mermaid
flowchart TB
  A[Hệ thống Exam Bank]
  A --> B[Quản trị hệ thống]
  A --> C[Quản lý dữ liệu]
  A --> D[Ra đề và xuất bản]
  A --> E[Báo cáo]

  B --> B1[Đăng nhập]
  B --> B2[Đổi mật khẩu]
  B --> B3[Quản lý người dùng - Admin]

  C --> C1[Quản lý môn học]
  C --> C2[Quản lý câu hỏi TN/TL]
  C --> C3[Tìm kiếm / lọc]

  D --> D1[Tạo đề tự động]
  D --> D2[Tạo đề thủ công]
  D --> D3[Xem đề XSLT]
  D --> D4[Xuất HTML]
  D --> D5[Xuất PDF]

  E --> E1[Thống kê theo môn]
  E --> E2[Thống kê theo độ khó]
```

**[Chèn ảnh: Sơ đồ phân cấp chức năng đã render]**

### 2. Mô hình luồng dữ liệu mức khung cảnh (Context Diagram)

```mermaid
flowchart LR
  GV[Giáo viên]
  AD[Quản trị viên]
  SYS((Exam Bank\nXML / XSD / XSLT))
  FILE[(Kho file XML\nData / Schemas / Styles)]

  GV -->|Đăng nhập, CRUD môn/câu, tạo đề, xem/xuất| SYS
  AD -->|Toàn quyền + xóa + quản lý user| SYS
  SYS -->|Đề HTML/PDF, thống kê, thông báo hợp lệ| GV
  SYS -->|Báo cáo hệ thống| AD
  SYS <-->|Đọc/ghi, validate, transform| FILE
```

**[Chèn ảnh: Context Diagram đã render]**

### 3. Mô hình dữ liệu mức đỉnh — DFD Level 0

```mermaid
flowchart TB
  GV[Giáo viên / Admin]
  P1[1.0 Xác thực]
  P2[2.0 QL môn học]
  P3[3.0 QL câu hỏi]
  P4[4.0 Tạo đề thi]
  P5[5.0 Biến đổi XSLT / PDF]
  P6[6.0 Thống kê]
  D1[(NguoiDung.xml)]
  D2[(MonHoc.xml)]
  D3[(CauHoi.xml)]
  D4[(DeThi.xml)]

  GV --> P1
  P1 --> D1
  GV --> P2
  P2 --> D2
  GV --> P3
  P3 --> D2
  P3 --> D3
  P3 --> D4
  GV --> P4
  P4 --> D3
  P4 --> D4
  P4 --> D1
  GV --> P5
  P5 --> D4
  P5 --> D3
  P5 --> D2
  GV --> P6
  P6 --> D2
  P6 --> D3
  P6 --> D4
  P6 --> D1
```

**[Chèn ảnh: DFD mức 0 đã render]**

### 4. Xác định các thực thể

| Thực thể | Mô tả | File XML | Khóa |
| :--- | :--- | :--- | :--- |
| **MonHoc** | Môn học trong ngân hàng | `MonHoc.xml` | `MaMonHoc` |
| **CauHoi** | Câu trắc nghiệm hoặc tự luận | `CauHoi.xml` | `MaCauHoi` |
| **DeThi** | Đề thi và danh sách câu lồng nhau | `DeThi.xml` | `MaDeThi` |
| **NguoiDung** | Tài khoản Admin / Giáo viên | `NguoiDung.xml` | `TenDangNhap` |
| **ChiTietDeThi** *(logic)* | Thứ tự câu trong đề | Nested `<CacCauHoi>` | `(MaDeThi, ThuTu)` — thứ tự xuất hiện thẻ |

#### Thu tính chi tiết

**MonHoc**

| Thuộc tính | Kiểu / ràng buộc |
| :--- | :--- |
| MaMonHoc | `MH` + 3 chữ số |
| TenMonHoc | 1–100 ký tự |
| MoTa | 0–255, tùy chọn |

**CauHoi**

| Thuộc tính | Kiểu / ràng buộc |
| :--- | :--- |
| MaCauHoi | `CH` + 3 chữ số |
| LoaiCauHoi | `TracNghiem` \| `TuLuan` |
| NoiDung | 1–500 |
| DapAnA..D | 1–255; chỉ bắt buộc với trắc nghiệm (`minOccurs=0`) |
| DapAnDung | TN: A/B/C/D; TL: chuỗi gợi ý tối đa 500, có thể bỏ |
| DoKho | 1 (dễ), 2 (TB), 3 (khó) |
| MaMonHoc | FK → MonHoc |

**DeThi**

| Thuộc tính | Kiểu / ràng buộc |
| :--- | :--- |
| MaDeThi | `DT` + 3 chữ số |
| TenDeThi | 1–200 |
| MaMonHoc | FK → MonHoc |
| NguoiTao | FK → NguoiDung.TenDangNhap |
| ThoiGianLamBai | 1–600 phút |
| NgayTao | `xs:date` |
| CacCauHoi/MaCauHoi | lặp, unique trong một đề; FK → CauHoi; cùng môn với đề |

**NguoiDung**

| Thuộc tính | Kiểu / ràng buộc |
| :--- | :--- |
| TenDangNhap | 3–50, `[A-Za-z0-9_]` |
| MatKhau | SHA-256 hex 64 ký tự |
| HoTen | chuỗi |
| Quyen | `Admin` \| `GiaoVien` |

### 5. Mô hình dữ liệu mức quan hệ — ERD (DBML cho dbdiagram.io)

Dán vào [https://dbdiagram.io](https://dbdiagram.io):

```dbml
Table MonHoc {
  MaMonHoc varchar [pk]
  TenMonHoc varchar
  MoTa varchar
}

Table CauHoi {
  MaCauHoi varchar [pk]
  LoaiCauHoi varchar
  NoiDung varchar
  DapAnA varchar
  DapAnB varchar
  DapAnC varchar
  DapAnD varchar
  DapAnDung varchar
  DoKho int
  MaMonHoc varchar [ref: > MonHoc.MaMonHoc]
}

Table NguoiDung {
  TenDangNhap varchar [pk]
  MatKhau varchar
  HoTen varchar
  Quyen varchar
}

Table DeThi {
  MaDeThi varchar [pk]
  TenDeThi varchar
  MaMonHoc varchar [ref: > MonHoc.MaMonHoc]
  NguoiTao varchar [ref: > NguoiDung.TenDangNhap]
  ThoiGianLamBai int
  NgayTao date
}

Table ChiTietDeThi {
  MaDeThi varchar [ref: > DeThi.MaDeThi]
  MaCauHoi varchar [ref: > CauHoi.MaCauHoi]
  ThuTu int
  indexes {
    (MaDeThi, ThuTu) [pk]
  }
}
```

**[Chèn ảnh: ERD xuất từ dbdiagram.io]**

*Ghi chú thiết kế:* bảng logic `ChiTietDeThi` được hiện thực bằng dãy thẻ `<MaCauHoi>` trong `<CacCauHoi>`; `ThuTu` = vị trí thẻ (1..n). Không tồn tại `ChiTietDeThi.xml`.

### 6. Các bảng dữ liệu (cấu trúc XML)

**MonHoc.xml**

```xml
<DanhSachMonHoc>
  <MonHoc>
    <MaMonHoc>MH001</MaMonHoc>
    <TenMonHoc>...</TenMonHoc>
    <MoTa>...</MoTa>
  </MonHoc>
</DanhSachMonHoc>
```

**CauHoi.xml** — trắc nghiệm đủ A–D; tự luận không có A–D:

```xml
<CauHoi>
  <MaCauHoi>CH001</MaCauHoi>
  <LoaiCauHoi>TracNghiem</LoaiCauHoi>
  <NoiDung>...</NoiDung>
  <DapAnA>...</DapAnA>
  <DapAnB>...</DapAnB>
  <DapAnC>...</DapAnC>
  <DapAnD>...</DapAnD>
  <DapAnDung>A</DapAnDung>
  <DoKho>1</DoKho>
  <MaMonHoc>MH001</MaMonHoc>
</CauHoi>
<CauHoi>
  <MaCauHoi>CH052</MaCauHoi>
  <LoaiCauHoi>TuLuan</LoaiCauHoi>
  <NoiDung>...</NoiDung>
  <DapAnDung>Gợi ý...</DapAnDung>
  <DoKho>2</DoKho>
  <MaMonHoc>MH001</MaMonHoc>
</CauHoi>
```

**DeThi.xml**

```xml
<DeThi>
  <MaDeThi>DT001</MaDeThi>
  <TenDeThi>...</TenDeThi>
  <MaMonHoc>MH006</MaMonHoc>
  <NguoiTao>gv01</NguoiTao>
  <ThoiGianLamBai>45</ThoiGianLamBai>
  <NgayTao>2026-12-09</NgayTao>
  <CacCauHoi>
    <MaCauHoi>CH052</MaCauHoi>
    <MaCauHoi>CH054</MaCauHoi>
  </CacCauHoi>
</DeThi>
```

**NguoiDung.xml:** `TenDangNhap`, `MatKhau` (64 hex), `HoTen`, `Quyen`.

Ràng buộc chéo (`ForeignKeyChecker`): câu hỏi phải trỏ môn tồn tại; đề trỏ môn và người tạo tồn tại; mọi `MaCauHoi` trong đề tồn tại và **cùng môn** với đề.

---

## IV. Thiết kế và cài đặt chương trình

### 1. Các module chính

Kiến trúc 3 lớp: `Models` (thực thể), `DAL` (LINQ to XML / XPath), `Helpers` (XSD, XSLT, PDF, khóa ngoại), `Forms` (Guna UI2). Đường dẫn dữ liệu luôn lấy từ `Application.StartupPath`. Dưới đây là mã nguồn các lớp cốt lõi.

#### 1.1. Class XmlHelper

Lớp tiện ích đọc/ghi XML: mọi lần Load đều validate XSD; Save ghi file tạm, kiểm lược đồ, sao lưu rồi thay thế an toàn bằng `File.Replace`.

```csharp
public static class XmlHelper
{
    public static string DataPath(string fileName)
        => Path.Combine(Application.StartupPath, "Data", fileName);
    public static string SchemaPath(string fileName)
        => Path.Combine(Application.StartupPath, "Schemas", fileName);

    public static XDocument LoadXml(string fileName)
    {
        string path = DataPath(fileName);
        if (!File.Exists(path))
            throw new FileNotFoundException($"Không tìm thấy file dữ liệu tại: {path}");

        string xsdFile = Path.GetFileNameWithoutExtension(fileName) + ".xsd";
        if (ValidateXml(fileName, xsdFile, out List<string> errors))
            return XDocument.Load(path);

        throw new Exception($"File {fileName} không hợp lệ theo chuẩn XSD:\n"
            + string.Join("\n", errors));
    }

    public static void SaveXml(XDocument doc, string fileName)
    {
        string path = DataPath(fileName);
        string tempPath = path + ".tmp";
        try
        {
            doc.Save(tempPath);

            string xsdFile = Path.GetFileNameWithoutExtension(fileName) + ".xsd";
            XmlSchemaSet schemas = new XmlSchemaSet();
            schemas.Add("", SchemaPath(xsdFile));

            List<string> errors = new List<string>();
            bool isValid = true;
            using (XmlReader reader = XmlReader.Create(tempPath))
            {
                XDocument tempDoc = XDocument.Load(reader);
                tempDoc.Validate(schemas, (o, e) =>
                {
                    isValid = false;
                    errors.Add($"Dòng {e.Exception.LineNumber}, Cột {e.Exception.LinePosition}: {e.Message}");
                });
            }

            if (!isValid)
            {
                File.Delete(tempPath);
                throw new Exception("Dữ liệu không hợp lệ:\n" + string.Join("\n", errors));
            }

            BackupFile(fileName);
            if (File.Exists(path))
                File.Replace(tempPath, path, null);
            else
                File.Move(tempPath, path);
        }
        catch (Exception ex)
        {
            if (File.Exists(tempPath)) { try { File.Delete(tempPath); } catch { } }
            throw new Exception($"Lỗi khi lưu file {fileName}:\n{ex.Message}");
        }
    }

    public static void BackupFile(string fileName)
    {
        string sourcePath = DataPath(fileName);
        if (!File.Exists(sourcePath)) return;

        string backupDir = Path.Combine(Application.StartupPath, "Data", "Backup");
        if (!Directory.Exists(backupDir)) Directory.CreateDirectory(backupDir);

        string backupFileName =
            $"{Path.GetFileNameWithoutExtension(fileName)}_{DateTime.Now:yyyyMMdd_HHmmss_fff}{Path.GetExtension(fileName)}";
        File.Copy(sourcePath, Path.Combine(backupDir, backupFileName), true);

        var files = new DirectoryInfo(backupDir)
            .GetFiles($"{Path.GetFileNameWithoutExtension(fileName)}_*{Path.GetExtension(fileName)}")
            .OrderByDescending(f => f.CreationTime).ToList();
        if (files.Count > 20)
            for (int i = 20; i < files.Count; i++) files[i].Delete();
    }
}
```

#### 1.2. Class CauHoiDAL — Insert / Update

Thêm và sửa câu hỏi bằng LINQ to XML: trắc nghiệm ghi đủ A–D; tự luận không ghi A–D; `DapAnDung` chỉ ghi khi có nội dung; đổi loại câu hỏi vẫn đúng thứ tự thẻ XSD.

```csharp
public static void Insert(CauHoi ch)
{
    if (!Regex.IsMatch(ch.MaCauHoi, @"^CH\d{3}$"))
        throw new Exception("Mã câu hỏi phải có định dạng CHxxx.");
    var doc = XmlHelper.LoadXml("CauHoi.xml");
    if (doc.Descendants("CauHoi").Any(x => x.Element("MaCauHoi")?.Value == ch.MaCauHoi))
        throw new Exception("Mã câu hỏi đã tồn tại!");

    XElement newCauHoi = new XElement("CauHoi",
        new XElement("MaCauHoi", ch.MaCauHoi),
        new XElement("LoaiCauHoi",
            string.IsNullOrWhiteSpace(ch.LoaiCauHoi) ? "TracNghiem" : ch.LoaiCauHoi),
        new XElement("NoiDung", ch.NoiDung)
    );

    if (ch.LoaiCauHoi != "TuLuan")
    {
        newCauHoi.Add(
            new XElement("DapAnA", ch.DapAnA), new XElement("DapAnB", ch.DapAnB),
            new XElement("DapAnC", ch.DapAnC), new XElement("DapAnD", ch.DapAnD));
    }
    if (!string.IsNullOrWhiteSpace(ch.DapAnDung))
        newCauHoi.Add(new XElement("DapAnDung", ch.DapAnDung));
    newCauHoi.Add(new XElement("DoKho", ch.DoKho), new XElement("MaMonHoc", ch.MaMonHoc));

    doc.Root.Add(newCauHoi);
    var fkErrors = ForeignKeyChecker.CheckAll(newCauHoi: doc);
    if (fkErrors.Count > 0)
        throw new Exception("Dữ liệu vi phạm khóa ngoại:\n" + string.Join("\n", fkErrors));
    XmlHelper.SaveXml(doc, "CauHoi.xml");
}

public static void Update(CauHoi ch)
{
    var doc = XmlHelper.LoadXml("CauHoi.xml");
    var el = doc.Descendants("CauHoi")
        .FirstOrDefault(x => x.Element("MaCauHoi")?.Value == ch.MaCauHoi);
    if (el == null) throw new Exception("Không tìm thấy câu hỏi.");

    if (el.Element("MaMonHoc")?.Value != ch.MaMonHoc)
    {
        var deThiDoc = XmlHelper.LoadXml("DeThi.xml");
        if (deThiDoc.Descendants("DeThi").Any(d =>
            d.Element("CacCauHoi")?.Elements("MaCauHoi")
             .Any(c => c.Value == ch.MaCauHoi) == true))
            throw new Exception("Không thể đổi môn học! Câu hỏi này đang nằm trong một đề thi.");
    }

    EnsureChildAfter(el, "LoaiCauHoi",
        string.IsNullOrWhiteSpace(ch.LoaiCauHoi) ? "TracNghiem" : ch.LoaiCauHoi, "MaCauHoi");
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
    if (fkErrors.Count > 0)
        throw new Exception("Dữ liệu vi phạm khóa ngoại:\n" + string.Join("\n", fkErrors));
    XmlHelper.SaveXml(doc, "CauHoi.xml");
}
```

#### 1.3. Class DeThiDAL — TaoDeThi và SinhMaDeThiMoi

Tạo đề tự động: kiểm tra đủ ngân hàng theo độ khó, xáo `Guid.NewGuid()`, ghép danh sách mã câu; sinh mã `DTxxx` tăng dần, chặn vượt DT999. `NguoiTao` lấy từ `Session`.

```csharp
public static DeThi TaoDeThi(string maMonHoc, string tenDeThi, int thoiGianLamBai,
    int soCauDe, int soCauTrungBinh, int soCauKho)
{
    if (Session.CurrentUser == null)
        throw new Exception("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại!");
    string nguoiTao = Session.CurrentUser.TenDangNhap;

    var monHoc = MonHocDAL.GetById(maMonHoc);
    if (monHoc == null) throw new Exception("Môn học không tồn tại.");
    if (soCauDe + soCauTrungBinh + soCauKho <= 0)
        throw new Exception("Tổng số câu hỏi phải lớn hơn 0.");

    int countDe = CauHoiDAL.CountByMonHoc(maMonHoc, 1);
    int countTB = CauHoiDAL.CountByMonHoc(maMonHoc, 2);
    int countKho = CauHoiDAL.CountByMonHoc(maMonHoc, 3);
    if (countDe < soCauDe)
        throw new Exception($"Môn {monHoc.TenMonHoc} chỉ có {countDe} câu dễ, cần {soCauDe} câu.");
    if (countTB < soCauTrungBinh)
        throw new Exception($"Môn {monHoc.TenMonHoc} chỉ có {countTB} câu trung bình, cần {soCauTrungBinh} câu.");
    if (countKho < soCauKho)
        throw new Exception($"Môn {monHoc.TenMonHoc} chỉ có {countKho} câu khó, cần {soCauKho} câu.");

    var cauDe = CauHoiDAL.GetByDoKho(maMonHoc, 1).OrderBy(x => Guid.NewGuid())
        .Take(soCauDe).Select(x => x.MaCauHoi).ToList();
    var cauTB = CauHoiDAL.GetByDoKho(maMonHoc, 2).OrderBy(x => Guid.NewGuid())
        .Take(soCauTrungBinh).Select(x => x.MaCauHoi).ToList();
    var cauKho = CauHoiDAL.GetByDoKho(maMonHoc, 3).OrderBy(x => Guid.NewGuid())
        .Take(soCauKho).Select(x => x.MaCauHoi).ToList();

    var danhSachMaCauHoi = new List<string>();
    danhSachMaCauHoi.AddRange(cauDe);
    danhSachMaCauHoi.AddRange(cauTB);
    danhSachMaCauHoi.AddRange(cauKho);

    var deThiMoi = new DeThi
    {
        MaDeThi = SinhMaDeThiMoi(),
        TenDeThi = tenDeThi,
        MaMonHoc = maMonHoc,
        NguoiTao = nguoiTao,
        ThoiGianLamBai = thoiGianLamBai,
        NgayTao = DateTime.Now.ToString("yyyy-MM-dd"),
        CacCauHoi = danhSachMaCauHoi
    };
    Insert(deThiMoi);
    return deThiMoi;
}

public static string SinhMaDeThiMoi()
{
    var doc = XmlHelper.LoadXml("DeThi.xml");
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
```

#### 1.4. Class XslHelper — TransformToHtml

Biến đổi `DeThi.xml` + XSLT thành HTML: bật `document()` để stylesheet đọc `CauHoi.xml` và `MonHoc.xml` qua URI tuyệt đối.

```csharp
public static string TransformToHtml(string xslFile, string maDeThi)
{
    try
    {
        string xslPath = Path.Combine(Application.StartupPath, "Styles", xslFile);
        string xmlPath = XmlHelper.DataPath("DeThi.xml");
        if (!File.Exists(xslPath)) throw new Exception($"Không tìm thấy file XSLT: {xslPath}");
        if (!File.Exists(xmlPath)) throw new Exception("Không tìm thấy file DeThi.xml");

        XsltSettings settings = new XsltSettings(enableDocumentFunction: true, enableScript: false);
        XslCompiledTransform xslt = new XslCompiledTransform();
        xslt.Load(xslPath, settings, new XmlUrlResolver());

        XsltArgumentList args = new XsltArgumentList();
        args.AddParam("maDeThi", "", maDeThi);
        args.AddParam("cauHoiPath", "", new Uri(XmlHelper.DataPath("CauHoi.xml")).AbsoluteUri);
        args.AddParam("monHocPath", "", new Uri(XmlHelper.DataPath("MonHoc.xml")).AbsoluteUri);

        using (StringWriter sw = new StringWriter())
        using (XmlReader xr = XmlReader.Create(xmlPath))
        {
            xslt.Transform(xr, args, sw);
            return sw.ToString();
        }
    }
    catch (Exception ex)
    {
        return $"<html><body style='color:red'><h3>Lỗi hiển thị:</h3><p>{ex.Message}</p></body></html>";
    }
}
```

#### 1.5. Class PdfExporter — Export

Xuất PDF bằng iTextSharp, font Arial `IDENTITY_H` (tiếng Việt). Tự luận in dòng kẻ; trắc nghiệm in A–D; `showAnswer` bật đáp án đúng / gợi ý.

```csharp
public static void Export(DeThi dt, string outputPath, bool showAnswer)
{
    string fontPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "Arial.ttf");
    BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
    Font fontTieuDe = new Font(bf, 16, Font.BOLD);
    Font fontThuong = new Font(bf, 12, Font.NORMAL);
    Font fontDam = new Font(bf, 12, Font.BOLD);
    Font fontNghieng = new Font(bf, 11, Font.ITALIC);

    using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
    {
        Document document = new Document(PageSize.A4, 50, 50, 50, 50);
        PdfWriter.GetInstance(document, fs);
        document.Open();

        Paragraph title = new Paragraph(dt.TenDeThi.ToUpper(), fontTieuDe);
        title.Alignment = Element.ALIGN_CENTER;
        document.Add(title);

        var monHoc = MonHocDAL.GetById(dt.MaMonHoc);
        Paragraph info = new Paragraph(
            $"Môn: {monHoc?.TenMonHoc} | Thời gian: {dt.ThoiGianLamBai} phút | Ngày tạo: {dt.NgayTao}",
            fontNghieng);
        info.Alignment = Element.ALIGN_CENTER;
        document.Add(info);
        document.Add(new Paragraph("--------------------------------------------------------------------------------", fontThuong));

        int stt = 1;
        foreach (var maCH in dt.CacCauHoi)
        {
            var ch = CauHoiDAL.GetAll().FirstOrDefault(x => x.MaCauHoi == maCH);
            if (ch == null) continue;

            Paragraph pCauHoi = new Paragraph($"Câu {stt}. {ch.NoiDung}", fontDam);
            pCauHoi.SpacingBefore = 10f;
            document.Add(pCauHoi);

            if (ch.LoaiCauHoi == "TuLuan")
            {
                for (int i = 0; i < 5; i++)
                    document.Add(new Paragraph("................................................................", fontThuong));
                if (showAnswer && !string.IsNullOrWhiteSpace(ch.DapAnDung))
                {
                    Paragraph pGoiY = new Paragraph($"Đáp án gợi ý: {ch.DapAnDung}", fontNghieng);
                    pGoiY.Font.Color = new BaseColor(0, 128, 0);
                    document.Add(pGoiY);
                }
            }
            else
            {
                document.Add(new Paragraph($"A. {ch.DapAnA}", fontThuong));
                document.Add(new Paragraph($"B. {ch.DapAnB}", fontThuong));
                document.Add(new Paragraph($"C. {ch.DapAnC}", fontThuong));
                document.Add(new Paragraph($"D. {ch.DapAnD}", fontThuong));
                if (showAnswer)
                {
                    Paragraph pDung = new Paragraph($"=> Đáp án đúng: {ch.DapAnDung}", fontNghieng);
                    pDung.Font.Color = new BaseColor(0, 128, 0);
                    document.Add(pDung);
                }
            }
            stt++;
        }
        document.Close();
    }
}
```

#### 1.6. Class ForeignKeyChecker — CheckAll

Kiểm tra tham chiếu chéo bốn file XML trước khi lưu: môn của câu, môn/người tạo của đề, câu trong đề phải tồn tại và cùng môn với đề.

```csharp
public static List<string> CheckAll(
    XDocument newMonHoc = null, XDocument newCauHoi = null,
    XDocument newDeThi = null, XDocument newNguoiDung = null)
{
    List<string> errors = new List<string>();
    var docMonHoc = newMonHoc ?? XmlHelper.LoadXml("MonHoc.xml");
    var docCauHoi = newCauHoi ?? XmlHelper.LoadXml("CauHoi.xml");
    var docDeThi = newDeThi ?? XmlHelper.LoadXml("DeThi.xml");
    var docNguoiDung = newNguoiDung ?? XmlHelper.LoadXml("NguoiDung.xml");

    var dsMaMon = docMonHoc.Descendants("MonHoc").Select(x => x.Element("MaMonHoc")?.Value).ToList();
    var dsMaCauHoi = docCauHoi.Descendants("CauHoi").Select(x => x.Element("MaCauHoi")?.Value).ToList();
    var dsTenDangNhap = docNguoiDung.Descendants("NguoiDung").Select(x => x.Element("TenDangNhap")?.Value).ToList();

    var dictCauHoi_MonHoc = docCauHoi.Descendants("CauHoi")
        .GroupBy(x => x.Element("MaCauHoi")?.Value)
        .Where(g => g.Key != null)
        .ToDictionary(g => g.Key, g => g.First().Element("MaMonHoc")?.Value);

    foreach (var ch in docCauHoi.Descendants("CauHoi"))
    {
        string maCH = ch.Element("MaCauHoi")?.Value;
        string maMH = ch.Element("MaMonHoc")?.Value;
        if (!dsMaMon.Contains(maMH))
            errors.Add($"Câu hỏi {maCH} tham chiếu môn {maMH} không tồn tại trong MonHoc.xml.");
    }

    foreach (var dt in docDeThi.Descendants("DeThi"))
    {
        string maDT = dt.Element("MaDeThi")?.Value;
        string maMH_De = dt.Element("MaMonHoc")?.Value;
        string nguoiTao = dt.Element("NguoiTao")?.Value;

        if (!dsMaMon.Contains(maMH_De))
            errors.Add($"Đề thi {maDT} tham chiếu môn {maMH_De} không tồn tại trong MonHoc.xml.");
        if (!dsTenDangNhap.Contains(nguoiTao))
            errors.Add($"Đề thi {maDT} có người tạo '{nguoiTao}' không tồn tại trong NguoiDung.xml.");

        var cacCauHoiTrongDe = dt.Element("CacCauHoi")?.Elements("MaCauHoi")
            .Select(x => x.Value).ToList() ?? new List<string>();
        foreach (var maCH in cacCauHoiTrongDe)
        {
            if (!dsMaCauHoi.Contains(maCH)
                || !dictCauHoi_MonHoc.TryGetValue(maCH, out string maMH_CauHoi))
            {
                errors.Add($"Đề thi {maDT} chứa câu hỏi {maCH} không tồn tại trong CauHoi.xml.");
                continue;
            }
            if (maMH_CauHoi != maMH_De)
                errors.Add($"Đề thi {maDT} (môn {maMH_De}) chứa câu hỏi {maCH} thuộc môn {maMH_CauHoi} (không cùng môn).");
        }
    }
    return errors;
}
```

### 2. Giao diện chương trình

Form chính `Main` nhúng form con `Dock = Fill` trong panel nội dung (Guna2).

| Form | Chức năng |
| :--- | :--- |
| **DangNhap** | Tài khoản, mật khẩu; vào `Main` nếu đúng |
| **Main** | Menu: Môn học, Câu hỏi, Tạo đề, Xem đề, Thống kê, Quản lý Người dùng (Admin), Đổi MK, Đăng xuất |
| **QLMonHoc** | Lưới + form nhập; ẩn Xóa với Giáo viên |
| **QLNguoiDung** | CRUD tài khoản; chỉ Admin; ẩn hash mật khẩu trên lưới |
| **QLCauHoi** | Radio TN/TL; ẩn A–C khi tự luận; lọc môn + tìm kiếm |
| **TaoDeThi** | Numeric số câu từng độ khó; lưới tích chọn; hai nút tạo |
| **XemDeThi** | List đề + WebBrowser; xem thường / bản in; HTML; PDF; Xóa (Admin) |
| **ThongKe** | Ba lưới tổng hợp |
| **DoiMatKhau** | Mật khẩu cũ / mới |

**[Chèn ảnh: Giao diện form Đăng nhập]**  
**[Chèn ảnh: Giao diện form Main (menu)]**  
**[Chèn ảnh: Giao diện form Quản lý môn học]**  
**[Chèn ảnh: Giao diện form Quản lý câu hỏi — trắc nghiệm]**  
**[Chèn ảnh: Giao diện form Quản lý câu hỏi — tự luận]**  
**[Chèn ảnh: Giao diện form Tạo đề thi (tự động và thủ công)]**  
**[Chèn ảnh: Giao diện form Xem đề thi (HTML XSLT)]**  
**[Chèn ảnh: Giao diện bản in đề tự luận (dòng kẻ chấm)]**  
**[Chèn ảnh: Giao diện form Thống kê]**  
**[Chèn ảnh: Giao diện form Quản lý Người dùng]**  
**[Chèn ảnh: File PDF xuất ra]**

---

# CHƯƠNG 3: KẾT LUẬN

## I. Tóm tắt kết quả đạt được

Đồ án đã hoàn thành một ứng dụng **Quản lý đề thi trắc nghiệm (Exam Bank)** chạy ổn định trên WinForms .NET Framework 4.8, đáp ứng đầy đủ yêu cầu môn Công nghệ XML:

- Bốn file XML đóng vai trò CSDL, đồng bộ với XSD (gồm loại câu hỏi tự luận, đáp án tùy chọn, khóa `xs:key` / `xs:unique`).
- CRUD, tìm kiếm LINQ, lọc XPath, kiểm tra khóa ngoại trước khi ghi.
- Tạo đề tự động theo độ khó và tạo đề thủ công trên DataGridView; mã đề không trùng, không vượt DT999.
- XSLT hai stylesheet, `document()` đọc chéo ngân hàng câu hỏi và môn học; xuất HTML UTF-8 và PDF Unicode.
- Phân quyền Admin / Giáo viên được kiểm soát ở tầng DAL và phản ánh trên UI.
- Ghi file an toàn (temp + backup + replace); mọi lỗi validate được đưa ra thông báo cho người dùng.
- Dữ liệu mẫu phong phú (nhiều môn, trắc nghiệm và tự luận, đề mẫu) phục vụ kiểm thử và minh họa báo cáo.

Hệ thống sẵn sàng demo và minh họa cho các kỹ thuật XML – XSD – XSLT – LINQ to XML đúng trọng tâm môn học.

## II. Hướng phát triển

- Module **thí sinh**: làm bài trên máy, chấm trắc nghiệm tự động, lưu bài làm XML.
- Ngân hàng câu hỏi theo **chương / bài**; nhập hàng loạt từ tệp.
- Nhiều dạng đề (đề hoán vị đáp án, đề thi cuối kỳ theo ma trận kiến thức).
- Đồng bộ thư mục `Data` lên dịch vụ chia sẻ cho nhóm giáo viên.
- Bổ sung báo cáo thống kê xuất Excel/PDF theo học kỳ.

---

# TÀI LIỆU THAM KHẢO

*(Để trống — sinh viên bổ sung giáo trình Công nghệ XML, MSDN LINQ to XML, đặc tả XSLT 1.0, tài liệu iTextSharp, v.v.)*
