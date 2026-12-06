# DANH SÁCH TEST CASE - DỰ ÁN EXAM BANK

| ID | Mô tả | Các bước thực hiện | Kết quả mong đợi | Kết quả thực tế | Pass/Fail |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **TC01** | Đăng nhập đúng | 1. Mở app.<br>2. Nhập `admin` / `123`.<br>3. Bấm Đăng nhập. | Đăng nhập thành công, mở form Main, hiển thị đúng tên và quyền Admin. | | |
| **TC02** | Đăng nhập sai mật khẩu | 1. Nhập `admin` / `1234`.<br>2. Bấm Đăng nhập. | Báo lỗi "Tên đăng nhập hoặc mật khẩu không chính xác". | | |
| **TC03** | Thêm môn học mới | 1. Vào QL Môn học.<br>2. Nhập MH006, "Trí tuệ nhân tạo".<br>3. Bấm Thêm. | Báo thành công, lưới hiển thị môn mới, file XML có thêm môn. | | |
| **TC04** | Thêm môn trùng mã | 1. Vào QL Môn học.<br>2. Nhập mã đã tồn tại (VD: MH001).<br>3. Bấm Thêm. | Báo lỗi "Mã môn học đã tồn tại!". | | |
| **TC05** | Thêm môn sai định dạng | 1. Vào QL Môn học.<br>2. Nhập mã `MH01`.<br>3. Bấm Thêm. | Báo lỗi "Mã môn học phải có định dạng MHxxx". | | |
| **TC06** | Xóa môn đang có câu hỏi | 1. Đăng nhập Admin.<br>2. Chọn môn MH001.<br>3. Bấm Xóa, xác nhận. | Báo lỗi "Không thể xóa! Môn học này đang chứa câu hỏi...". | | |
| **TC07** | Xóa môn không có dữ liệu | 1. Tạo môn MH009 trống.<br>2. Chọn MH009.<br>3. Bấm Xóa, xác nhận. | Xóa thành công, môn MH009 biến mất khỏi danh sách và file XML. | | |
| **TC08** | Thêm câu hỏi mới | 1. Vào QL Câu hỏi.<br>2. Nhập đầy đủ thông tin (mã CH051...).<br>3. Bấm Thêm. | Báo thành công, câu hỏi mới xuất hiện trong bảng. | | |
| **TC09** | Thêm câu thiếu đáp án | 1. Vào QL Câu hỏi.<br>2. Để trống đáp án C.<br>3. Bấm Thêm. | Báo lỗi "Vui lòng nhập đầy đủ Mã, Nội dung và 4 đáp án!". | | |
| **TC10** | Xóa câu hỏi đang nằm trong đề | 1. Chọn câu CH001 (đang có trong đề DT001).<br>2. Bấm Xóa, xác nhận. | Báo lỗi "Không thể xóa! Câu hỏi này đang được sử dụng trong một đề thi.". | | |
| **TC11** | Tìm kiếm theo từ khóa | 1. Vào QL Câu hỏi.<br>2. Gõ "css" vào ô tìm kiếm.<br>3. Bấm Tìm kiếm. | Lưới chỉ hiển thị các câu hỏi có chứa chữ "CSS" (không phân biệt hoa thường). | | |
| **TC12** | Lọc câu hỏi theo môn | 1. Vào QL Câu hỏi.<br>2. Chọn môn "Lập trình Web" ở ô lọc.<br>3. Bấm Tìm kiếm. | Lưới chỉ hiển thị các câu hỏi thuộc môn Lập trình Web. | | |
| **TC13** | Tạo đề thiếu câu | 1. Vào Tạo đề thi.<br>2. Chọn môn MH001.<br>3. Yêu cầu 10 câu dễ (nhưng chỉ có 5).<br>4. Bấm Tạo. | Báo lỗi "Môn Lập trình Web chỉ có 5 câu dễ, cần 10 câu". | | |
| **TC14** | Tạo đề thành công | 1. Vào Tạo đề thi.<br>2. Chọn môn MH001, nhập tên, chọn 2 dễ - 1 TB - 1 khó.<br>3. Bấm Tạo. | Báo thành công, mã đề mới (VD: DT004), `NguoiTao` đúng user đang đăng nhập. | | |
| **TC15** | Xem đề thi | 1. Vào Xem đề thi.<br>2. Chọn đề DT001 ở danh sách bên trái. | WebBrowser hiển thị đúng nội dung câu hỏi, tên môn, có đáp án đúng (dấu ✔). | | |
| **TC16** | Xem bản in | 1. Vào Xem đề thi, chọn đề.<br>2. Bấm "Xem bản in". | WebBrowser hiển thị bản in (có dòng "Họ tên thí sinh..."), ẩn đáp án đúng. | | |
| **TC17** | Xuất file HTML | 1. Vào Xem đề thi, chọn đề.<br>2. Bấm "Xuất HTML", chọn nơi lưu.<br>3. Mở file vừa lưu. | File HTML mở bằng trình duyệt hiển thị đẹp, đầy đủ nội dung độc lập. | | |
| **TC18** | Phân quyền Giáo viên | 1. Đăng nhập `gv01` / `123`.<br>2. Vào QL Môn học, QL Câu hỏi, Xem đề. | Không thấy nút "Xóa" ở cả 3 form. | | |
| **TC19** | Validate XML hỏng | 1. Mở file `CauHoi.xml` bằng Notepad.<br>2. Sửa `<DoKho>1</DoKho>` thành `4`.<br>3. Mở app, vào QL Câu hỏi. | Báo lỗi "File CauHoi.xml không hợp lệ theo chuẩn XSD: Dòng X, Cột Y...". | | |
| **TC20** | Khóa ngoại hỏng | 1. Mở `DeThi.xml` bằng Notepad.<br>2. Thêm câu `CH011` vào đề `DT001`.<br>3. Chạy hàm `ForeignKeyChecker.CheckAll()`. | Báo lỗi "Đề thi DT001 (môn MH001) chứa câu hỏi CH011 thuộc môn MH002". | | |

*(Ghi chú: Các case TC02, TC04, TC05, TC06, TC09, TC10, TC13, TC18, TC19, TC20 là các case "âm" - mong đợi hệ thống báo lỗi).*