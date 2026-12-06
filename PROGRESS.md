# Tiến độ dự án ExamBank

**Trạng thái hiện tại:** Đã triển khai phần lớn chức năng; còn lỗi an toàn dữ liệu, phân quyền và kiểm thử tích hợp.
**Blocker:** Cần sửa các lỗi nghiêm trọng bên dưới trước khi coi ứng dụng sẵn sàng sử dụng.

**Đối chiếu nhanh (06/12/2026):**
- Build Debug thành công bằng Visual Studio MSBuild sau các thay đổi. Chưa chạy thử giao diện hoặc kiểm thử end-to-end; dấu `[x]` cho các task code dưới đây xác nhận phần triển khai chính đã có, không phải xác nhận mọi DoD đã đạt.
- Đã sửa `SaveXml` dùng `File.Replace`, truyền lỗi đọc/ghi và backup; kiểm tra tham chiếu khi xóa không còn bỏ qua lỗi đọc. Chưa kiểm thử các nhánh lỗi thực tế; file tạm dùng tên cố định nên ghi đồng thời chưa được bảo đảm.
- `Insert/Update` của DAL môn, câu hỏi, đề đã kiểm tra FK với `XDocument` mới; các nhánh xóa và các thao tác ghi của `NguoiDungDAL` chưa kiểm tra toàn bộ FK trước khi lưu.
- DAL đã kiểm tra Admin đầu các hàm xóa và thêm/sửa/xóa user; `NguoiDungDAL.GetAll` vẫn trả danh sách kèm hash không kiểm tra quyền, `ChangePassword` chưa ràng buộc username với session. Các hàm thêm/sửa môn, câu hỏi, đề chưa bắt buộc đăng nhập.
- Tạo và thêm đề đã lấy người tạo từ session, không dùng fallback; chưa kiểm thử luồng thực tế.
- Validation chưa giữ line info khi đọc XML; chi tiết dòng/cột có thể không chính xác. Cần kiểm tra lại xử lý đăng xuất và lọc môn theo XPath.
- `PdfExporter` đã có, nhưng nút xuất PDF chưa nối exporter. Có backup và `DataSeeder`; cần xác minh xử lý lỗi backup và giới hạn số bản.
- `Docs/TestCases.md` có 20 ca nhưng chưa ghi kết quả thực tế; thiếu một số ca theo phân công. Chưa kiểm thử trên máy sạch. Nhiều file triển khai và `PROGRESS.md` chưa được Git theo dõi.
- `.NET Framework 4.8` không hỗ trợ `string.Contains(string, StringComparison)`; dùng `IndexOf(..., StringComparison.OrdinalIgnoreCase) >= 0`.

---

## Tuần 1: Khảo sát & Thiết kế
- [ ] **T-A01:** Chốt `ProjectBackground.md` v2.2 & `TaskAssignment.md`
- [x] **T-A02:** Tạo repo Git + cấu trúc thư mục + `.gitignore`
- [x] **T-A03:** Tạo 4 file XML mẫu; chưa xác nhận validate lại XSD
- [x] **T-A04:** Viết 4 file XSD + test 4 ca lỗi; chưa chạy lại test
- [ ] **T-B01:** Render sơ đồ phân cấp & ERD
- [ ] **T-B02:** Vẽ DFD Context & Level 0
- [ ] **T-C01:** Vẽ Wireframe 5 form chính
- [x] **T-A05:** Tạo solution WinForms .NET 4.8, cấu hình copy dữ liệu; build thành công
- [ ] **T-D01, T-D02:** Rà soát kế hoạch và sản phẩm tuần 1

## Tuần 2: Hạ tầng & XSLT
- [x] **T-A06:** Đã sửa xử lý lỗi đọc/ghi và thay thế file; còn kiểm thử nhánh lỗi và ghi đồng thời
- [ ] **T-A11:** Đã chặn thêm/sửa/xóa user ngoài Admin; còn rà soát quyền xem danh sách và đổi mật khẩu
- [x] **T-B03:** `Styles/DeThi.xsl`
- [x] **T-B04:** `Styles/DeThi_Print.xsl`; chưa kiểm thử bản in A4
- [x] **T-A07:** `Helpers/XslHelper.cs`
- [x] **T-C02:** Form đăng nhập
- [ ] **T-D03:** Kiểm thử tích hợp đăng nhập, XSLT và validate

## Tuần 3–4: DAL & Form CRUD
- [x] **T-A08:** Model & DAL môn học; còn kiểm tra FK toàn bộ khi xóa
- [x] **T-A09:** Model & DAL câu hỏi; còn kiểm tra FK toàn bộ khi xóa và lọc môn
- [x] **T-A10:** Model & DAL đề thi; đã lấy người tạo từ session, còn kiểm tra FK khi xóa và kiểm thử
- [x] **T-C03:** Form Main; cần sửa luồng đăng xuất
- [x] **T-C04:** Form quản lý môn học
- [x] **T-C05:** Form quản lý câu hỏi
- [x] **T-B05:** Form tạo đề thi
- [x] **T-B06:** Form xem đề thi
- [ ] **T-D04:** Kiểm thử CRUD end-to-end
- [ ] **T-A18 (Mốc 1):** Nháp báo cáo Chương 2

## Tuần 5: Validation, Tìm kiếm & Phân quyền
- [ ] **T-A12:** Đã có `ValidationError`; sửa thông tin dòng/cột
- [x] **T-A13:** `ForeignKeyChecker` với 5 quy tắc
- [ ] **T-A14:** Bổ sung kiểm tra toàn bộ FK trên bản mới trước các nhánh xóa và mọi ghi của DAL người dùng
- [x] **T-C06:** Tìm kiếm & lọc môn trong QL câu hỏi; cần đối chiếu XPath
- [ ] **T-B07:** Nâng cấp CSS XSLT & kiểm tra responsive
- [x] **T-B08:** Xuất HTML qua `TransformToFile`; chưa kiểm thử file độc lập trên máy khác
- [x] **T-C07:** UI ẩn nút xóa và DAL kiểm tra quyền Admin; còn kiểm thử phân quyền thực tế
- [ ] **T-D05:** Kiểm thử validation & phân quyền
- [ ] **T-B11 (Mốc 1) & T-C10 (Mốc 1):** Nháp báo cáo

## Tuần 6–7: Bổ sung, Kiểm thử & Hoàn thiện
- [x] **T-B09:** Form đổi mật khẩu; cần ràng buộc tài khoản đổi mật khẩu với session và kiểm thử
- [x] **T-B10:** Form thống kê; chưa đối chiếu số liệu thực tế
- [ ] **T-A15 (tùy chọn):** Đã có `PdfExporter`; chưa gắn nút xuất PDF hoặc kiểm thử tiếng Việt
- [ ] **T-A16 (tùy chọn):** Audit Log (`Log.xml`)
- [x] **T-A17 (tùy chọn):** Đã có backup tự động và `DataSeeder`; cần kiểm thử backup và xử lý lỗi
- [x] **T-C08:** Polish giao diện với Guna UI; chưa đánh giá trực quan
- [x] **T-C09:** Đã viết 20 test case; còn thiếu một số ca và chưa ghi kết quả chạy
- [ ] **T-D06:** Sửa lỗi, build & test trên máy sạch
- [ ] **T-A18, T-B11, T-C10 (Mốc 2) & T-D07, T-D08:** Hoàn thiện báo cáo & đóng gói
