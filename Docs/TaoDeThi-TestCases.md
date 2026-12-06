# Test Cases - Tạo Đề Thi Tự Động (DeThiDAL)

1. **TC01 - Tạo thành công:** Tạo đề 5 dễ, 3 TB, 2 khó -> Sinh ra mã DTxxx, tổng 10 câu, không trùng lặp, đúng môn.
2. **TC02 - Thiếu câu Dễ:** Môn chỉ có 2 câu dễ, yêu cầu 5 -> Báo lỗi "Môn X chỉ có 2 câu dễ, cần 5 câu".
3. **TC03 - Yêu cầu 0 câu:** Nhập tổng số câu = 0 -> Báo lỗi "Tổng số câu hỏi phải lớn hơn 0".
4. **TC04 - Vượt giới hạn mã đề:** Giả lập file có DT999, gọi hàm tạo đề -> Báo lỗi "Đã đạt giới hạn tối đa 999 đề thi".
5. **TC05 - Lưu file rollback khi lỗi XSD:** Cố tình sửa file XML sai cấu trúc, gọi hàm tạo -> Báo lỗi Validate, file không bị thay đổi.