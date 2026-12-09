# Mô hình hoạt động nghiệp vụ — Hệ thống quản lý đề thi (ExamBank)

Tài liệu dùng mã [Mermaid](https://mermaid.js.org/) để vẽ quy trình sau triển khai. Dán vào trình xem Mermaid (VS Code, GitHub, mermaid.live) hoặc chèn vào báo cáo Word qua ảnh export.

---

## 1. Bối cảnh hệ thống (Context)

```mermaid
flowchart LR
  subgraph NguoiDung["Người dùng"]
    AD[Admin]
    GV[Giáo viên]
  end

  subgraph HeThong["ExamBank — WinForms + XML"]
    APP[Ứng dụng ExamBank]
    XML[(MonHoc / CauHoi / DeThi / NguoiDung.xml)]
    XSD[XSD + FK]
    XSLT[XSLT / PDF]
  end

  AD -->|đăng nhập, môn học, tài khoản| APP
  GV -->|đăng nhập, câu hỏi, ra đề, xem/in| APP
  APP --> XML
  APP --> XSD
  APP --> XSLT
```

---

## 2. Phân quyền

```mermaid
flowchart TB
  LOGIN[Đăng nhập SHA-256] --> ROLE{Quyen?}
  ROLE -->|Admin| A[Toàn quyền CRUD môn / câu / đề<br/>xóa khi không còn tham chiếu<br/>quản lý user theo DAL]
  ROLE -->|GiaoVien| G[Thêm/sửa môn, câu hỏi, tạo đề<br/>xem / in / xuất<br/>đổi mật khẩu<br/>không xóa]
  A --> CHUNG[Xem đề, thống kê, backup + validate XSD khi ghi]
  G --> CHUNG
```

---

## 3. Quy trình tổng thể sau triển khai

```mermaid
flowchart TD
  START([Khởi động ứng dụng]) --> DN[Đăng nhập]
  DN -->|sai| DN
  DN -->|đúng, ghi Session| MAIN[Form Main theo Quyen]

  MAIN --> P1[1. Admin: môn học + tài khoản GV]
  MAIN --> P2[2. Giáo viên: nhập câu hỏi]
  MAIN --> P3[3. Ra đề tự động hoặc thủ công]
  MAIN --> P4[4. Xem / in / xuất HTML hoặc PDF]
  MAIN --> P5[5. Thống kê]
  MAIN --> P6[6. Toàn vẹn: chặn xóa + backup + XSD]
  MAIN --> DX[Đăng xuất / thoát]

  P1 --> P2
  P2 --> P3
  P3 --> P4
  P3 --> P5
```

---

## 4. Chi tiết từng bước

### 4.1. Admin đăng nhập → môn học, tài khoản

```mermaid
sequenceDiagram
  actor Admin
  participant UI as Form Đăng nhập / Main / QLMonHoc
  participant DAL as DAL + XmlHelper
  participant XML as NguoiDung.xml / MonHoc.xml

  Admin->>UI: TenDangNhap + MatKhau
  UI->>DAL: NguoiDungDAL.Login (SHA-256)
  DAL->>XML: LoadXml + validate XSD
  DAL-->>UI: NguoiDung + Session.CurrentUser
  Admin->>UI: Tạo / sửa môn (MHxxx)
  UI->>DAL: MonHocDAL.Insert/Update
  DAL->>XML: Backup → validate XSD → File.Replace
  Note over Admin,XML: Tạo tài khoản giáo viên: DAL NguoiDungDAL.Insert (Admin).<br/>Hiện chưa có form UI quản lý user trên Main.
```

### 4.2. Giáo viên nhập câu hỏi

```mermaid
flowchart LR
  A[Chọn môn] --> B[Nhập nội dung]
  B --> C{Loại?}
  C -->|TracNghiem| D[A/B/C/D + đáp án đúng A–D]
  C -->|TuLuan| E[Không A–D; đáp án gợi ý tùy chọn]
  D --> F[Độ khó 1/2/3]
  E --> F
  F --> G[Insert/Update CauHoi.xml]
  G --> H{FK môn tồn tại + XSD?}
  H -->|không| I[Báo lỗi, không ghi]
  H -->|có| J[Backup + lưu]
```

### 4.3. Ra đề

```mermaid
flowchart TD
  A[Chọn môn, tên đề, thời gian] --> B{Cách tạo?}
  B -->|Tự động| C[Nhập số câu Dễ / TB / Khó]
  C --> D{Ngân hàng đủ?}
  D -->|không| E[Báo thiếu câu]
  D -->|có| F[Random theo độ khó]
  B -->|Thủ công| G[Tích chọn trên lưới]
  G --> H{≥ 1 câu?}
  H -->|không| I[Báo lỗi]
  H -->|có| J[Danh sách MaCauHoi theo thứ tự lưới]

  F --> K[Sinh MaDeThi DTxxx]
  J --> K
  K --> L[NguoiTao = Session.CurrentUser.TenDangNhap]
  L --> M["Lưu DeThi.xml<br/>CacCauHoi / MaCauHoi thứ tự = thứ tự câu trong đề"]
  M --> N[FK: môn, người tạo, câu tồn tại, cùng môn]
  N --> O[Backup + XSD]
```

### 4.4. Xem / in / xuất

```mermaid
flowchart LR
  A[Chọn đề] --> B{Chế độ?}
  B -->|Xem thường| C[DeThi.xsl + đáp án]
  B -->|Bản in| D[DeThi_Print.xsl]
  C --> E[WebBrowser]
  D --> E
  E --> F{Xuất?}
  F -->|HTML| G[XslHelper.TransformToFile]
  F -->|PDF| H[PdfExporter + font Arial Unicode]
```

### 4.5. Thống kê

```mermaid
flowchart TB
  A[Form ThongKe] --> B[Tổng: câu hỏi, đề, người dùng, môn]
  A --> C[Phân bố theo môn]
  A --> D[Phân bố theo độ khó 1/2/3]
```

### 4.6. Toàn vẹn dữ liệu

```mermaid
flowchart TD
  XOA{Thao tác xóa?} -->|Môn| M1{Còn câu hoặc đề?}
  M1 -->|có| CHAN[Chặn]
  M1 -->|không| OK[Admin mới được xóa]
  XOA -->|Câu hỏi| C1{Còn trong đề?}
  C1 -->|có| CHAN
  C1 -->|không| OK
  XOA -->|Đề| OK
  XOA -->|User| U1{Đang đăng nhập hoặc đã tạo đề?}
  U1 -->|có| CHAN
  U1 -->|không| OK

  GHI[Mọi SaveXml] --> BK[Backup Data/Backup tối đa 20 bản/file]
  BK --> XSD[Validate XSD trên file tạm]
  XSD -->|lỗi| HUY[Xóa .tmp, giữ file gốc]
  XSD -->|ok| REP[File.Replace]
```

---

## 5. Luồng dữ liệu (DFD mức 0)

```mermaid
flowchart TB
  AD((Admin))
  GV((Giáo viên))

  subgraph P["Tiến trình"]
    P1[1.0 Xác thực]
    P2[2.0 QL môn học]
    P3[3.0 QL câu hỏi]
    P4[4.0 Tạo đề]
    P5[5.0 Xem xuất đề]
    P6[6.0 Thống kê]
    P7[7.0 Kiểm tra toàn vẹn]
  end

  D1[(NguoiDung.xml)]
  D2[(MonHoc.xml)]
  D3[(CauHoi.xml)]
  D4[(DeThi.xml)]
  D5[(Backup)]

  AD --> P1
  GV --> P1
  P1 --> D1
  AD --> P2
  P2 --> D2
  GV --> P3
  P3 --> D3
  P3 --> D2
  GV --> P4
  AD --> P4
  P4 --> D4
  P4 --> D3
  P4 --> D1
  AD --> P5
  GV --> P5
  P5 --> D4
  P5 --> D3
  AD --> P6
  GV --> P6
  P6 --> D2
  P6 --> D3
  P6 --> D4
  P6 --> D1
  P2 --> P7
  P3 --> P7
  P4 --> P7
  P7 --> D5
```

---

## 6. Mô hình thực thể (khái niệm)

Không có file `ChiTietDeThi`: chi tiết đề nằm nested trong `DeThi.xml`.

```mermaid
erDiagram
  NGUOIDUNG ||--o{ DETHI : tao
  MONHOC ||--o{ CAUHOI : chua
  MONHOC ||--o{ DETHI : thuoc
  DETHI ||--|{ CAUHOI_TRONG_DE : "CacCauHoi thu tu 1..n"

  NGUOIDUNG {
    string TenDangNhap PK
    string MatKhau "SHA-256 hex 64"
    string HoTen
    string Quyen "Admin | GiaoVien"
  }
  MONHOC {
    string MaMonHoc PK
    string TenMonHoc
    string MoTa
  }
  CAUHOI {
    string MaCauHoi PK
    string LoaiCauHoi "TracNghiem | TuLuan"
    string NoiDung
    string DapAnA
    string DapAnB
    string DapAnC
    string DapAnD
    string DapAnDung
    int DoKho "1 2 3"
    string MaMonHoc FK
  }
  DETHI {
    string MaDeThi PK
    string TenDeThi
    string MaMonHoc FK
    string NguoiTao FK
    int ThoiGianLamBai
    date NgayTao
  }
  CAUHOI_TRONG_DE {
    string MaCauHoi FK
    int ThuTu "vi tri trong XML"
  }
```

---

## 7. Máy trạng thái phiên làm việc

```mermaid
stateDiagram-v2
  [*] --> ChuaDangNhap
  ChuaDangNhap --> DaDangNhap: Login OK, Session
  ChuaDangNhap --> ChuaDangNhap: Sai mật khẩu
  DaDangNhap --> DangThaoTac: Mở form con
  DangThaoTac --> DaDangNhap: Đóng form con
  DaDangNhap --> ChuaDangNhap: Đăng xuất, xóa Session
  DaDangNhap --> [*]: Thoát Application.Exit
```
