# Test Cases - XmlHelper

1. **TC01 - Load file thành công:** Gọi `LoadXml("CauHoi.xml")` -> Trả về XDocument, không lỗi.
2. **TC02 - Load file không tồn tại:** Gọi `LoadXml("KhongCo.xml")` -> Hiện MessageBox báo lỗi, trả về null.
3. **TC03 - Validate file đúng:** `ValidateXml("CauHoi.xml", "CauHoi.xsd")` -> Trả về `true`, list `errors` rỗng.
4. **TC04 - Validate file sai (DoKho = 4):** `ValidateXml("CauHoi_sai_DoKho4.xml", "CauHoi.xsd")` -> Trả về `false`, list `errors` có chứa thông báo dòng/cột lỗi.
5. **TC05 - Backup file:** Gọi `SaveXml()` -> Thư mục `Data/Backup/` xuất hiện file copy mới.