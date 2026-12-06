using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Final_XML.DAL;
using Final_XML.Models;

namespace Final_XML.Helpers
{
    public static class DataSeeder
    {
        public static string SeedData()
        {
            try
            {
                var docMon = XmlHelper.LoadXml("MonHoc.xml");
                var docCH = XmlHelper.LoadXml("CauHoi.xml");

                // ==========================================
                // 1. DỌN DẸP RÁC (Xóa từ CH052 trở đi)
                // ==========================================
                var cacCauRac = docCH.Descendants("CauHoi").Where(x => {
                    string ma = x.Element("MaCauHoi")?.Value;
                    if (ma != null && ma.StartsWith("CH") && int.TryParse(ma.Substring(2), out int id)) return id >= 52;
                    return false;
                }).ToList();
                foreach (var rac in cacCauRac) rac.Remove();

                // ==========================================
                // 2. THÊM MÔN HỌC MỚI
                // ==========================================
                Action<string, string, string> AddMon = (ma, ten, moTa) =>
                {
                    if (!docMon.Descendants("MonHoc").Any(x => x.Element("MaMonHoc")?.Value == ma))
                    {
                        docMon.Root.Add(new XElement("MonHoc",
                            new XElement("MaMonHoc", ma),
                            new XElement("TenMonHoc", ten),
                            new XElement("MoTa", moTa)
                        ));
                    }
                };

                AddMon("MH006", "Vật lý đại cương", "Cơ học, Nhiệt học, Điện từ học");
                AddMon("MH007", "Hóa học đại cương", "Cấu tạo chất, Phản ứng hóa học");
                AddMon("MH008", "Giải tích", "Hàm số, Đạo hàm, Tích phân, Chuỗi");
                AddMon("MH009", "Xác suất thống kê", "Biến cố, Phân phối, Ước lượng");
                AddMon("MH010", "Đại số tuyến tính", "Ma trận, Định thức, Không gian vector");

                XmlHelper.SaveXml(docMon, "MonHoc.xml");

                // ==========================================
                // 3. CHUẨN BỊ MÃ CÂU HỎI VÀ HÀM TẠO
                // ==========================================
                int maxId = 51; // Vì đã xóa từ 52, nên bắt đầu sinh lại từ 52
                Action<string, string, string, string, string, string, string, int> AddCH = (mon, noiDung, a, b, c, d, dung, kho) =>
                {
                    maxId++;
                    string maMoi = $"CH{maxId:D3}";
                    docCH.Root.Add(new XElement("CauHoi",
                        new XElement("MaCauHoi", maMoi),
                        new XElement("NoiDung", noiDung),
                        new XElement("DapAnA", a), new XElement("DapAnB", b),
                        new XElement("DapAnC", c), new XElement("DapAnD", d),
                        new XElement("DapAnDung", dung),
                        new XElement("DoKho", kho),
                        new XElement("MaMonHoc", mon)
                    ));
                };

                // ==========================================
                // 4. BƠM 70 CÂU HỎI (Mỗi môn 14 câu: 6 Dễ, 5 TB, 3 Khó)
                // ==========================================

                // --- GIẢI TÍCH (MH008) ---
                AddCH("MH008", "Đạo hàm của sin(x) là gì?", "cos(x)", "-cos(x)", "-sin(x)", "tan(x)", "A", 1);
                AddCH("MH008", "Tích phân bất định của 2x là gì?", "x^2 + C", "2x^2 + C", "x + C", "2 + C", "A", 1);
                AddCH("MH008", "Giới hạn của 1/x khi x tiến tới vô cùng là?", "0", "1", "Vô cùng", "Không tồn tại", "A", 1);
                AddCH("MH008", "Đạo hàm của một hằng số bằng?", "0", "1", "Hằng số đó", "Không xác định", "A", 1);
                AddCH("MH008", "Nguyên hàm của e^x là?", "e^x + C", "x.e^x + C", "e^x / x + C", "ln(x) + C", "A", 1);
                AddCH("MH008", "Hàm số y = x^2 đồng biến trên khoảng nào?", "(0, +vô cực)", "(-vô cực, 0)", "(-1, 1)", "Toàn trục số", "A", 1);
                AddCH("MH008", "Đạo hàm của ln(x) là?", "1/x", "ln(x)/x", "x", "e^x", "A", 2);
                AddCH("MH008", "Quy tắc L'Hopital dùng để tính gì?", "Giới hạn dạng vô định", "Đạo hàm cấp cao", "Tích phân từng phần", "Chuỗi Taylor", "A", 2);
                AddCH("MH008", "Tích phân xác định của x từ 0 đến 1 là?", "1/2", "1", "1/3", "2", "A", 2);
                AddCH("MH008", "Đạo hàm riêng của f(x,y) = x^2.y theo biến x là?", "2xy", "x^2", "2x", "y", "A", 2);
                AddCH("MH008", "Chuỗi Maclaurin của e^x có số hạng tổng quát là?", "x^n / n!", "x^n", "(-1)^n * x^n / n!", "n! / x^n", "A", 2);
                AddCH("MH008", "Điều kiện cần để hàm số có cực trị tại x0 là?", "f'(x0) = 0", "f''(x0) > 0", "f''(x0) < 0", "f(x0) = 0", "A", 3);
                AddCH("MH008", "Tích phân suy rộng của 1/x^2 từ 1 đến vô cùng là?", "1", "Vô cùng", "0", "1/2", "A", 3);
                AddCH("MH008", "Vi phân toàn phần của z = x^2 + y^2 là?", "dz = 2x.dx + 2y.dy", "dz = 2x.dx", "dz = 2x.dy + 2y.dx", "dz = dx + dy", "A", 3);

                // --- XÁC SUẤT THỐNG KÊ (MH009) ---
                AddCH("MH009", "Xác suất để tung một đồng xu ra mặt sấp là?", "1/2", "1/3", "1/4", "1", "A", 1);
                AddCH("MH009", "Không gian mẫu khi gieo 1 con xúc xắc có bao nhiêu phần tử?", "6", "12", "36", "3", "A", 1);
                AddCH("MH009", "Xác suất của biến cố chắc chắn là?", "1", "0", "0.5", "Vô cùng", "A", 1);
                AddCH("MH009", "Biến ngẫu nhiên rời rạc nhận giá trị như thế nào?", "Hữu hạn hoặc đếm được", "Mọi giá trị thực", "Chỉ giá trị âm", "Chỉ giá trị dương", "A", 1);
                AddCH("MH009", "Công thức tính kỳ vọng của biến ngẫu nhiên rời rạc X là?", "Tổng (xi * P(X=xi))", "Tổng (xi)", "Tổng (P(X=xi))", "Tích (xi * P(X=xi))", "A", 1);
                AddCH("MH009", "Phương sai đo lường điều gì?", "Mức độ phân tán của dữ liệu", "Giá trị trung bình", "Giá trị lớn nhất", "Giá trị nhỏ nhất", "A", 1);
                AddCH("MH009", "Trong phân phối nhị thức B(n,p), xác suất để có k lần thành công được tính bằng?", "C(n,k) * p^k * (1-p)^(n-k)", "C(n,k) * p^n", "p^k", "n * p", "A", 2);
                AddCH("MH009", "Phân phối Poisson thường được dùng để mô hình hóa điều gì?", "Số lần xuất hiện sự kiện trong một khoảng thời gian", "Thời gian giữa hai sự kiện", "Chiều cao của người", "Điểm thi", "A", 2);
                AddCH("MH009", "Nếu A và B độc lập, P(A giao B) bằng?", "P(A) * P(B)", "P(A) + P(B)", "P(A) + P(B) - P(A)*P(B)", "P(A/B)", "A", 2);
                AddCH("MH009", "Độ lệch chuẩn là gì?", "Căn bậc hai của phương sai", "Bình phương của phương sai", "Nghịch đảo của phương sai", "Trung bình cộng", "A", 2);
                AddCH("MH009", "Hàm mật độ xác suất của phân phối chuẩn có dạng hình gì?", "Hình chuông đối xứng", "Đường thẳng", "Hình chữ nhật", "Đường cong lệch trái", "A", 2);
                AddCH("MH009", "Định lý Bayes liên hệ giữa các xác suất nào?", "Xác suất có điều kiện", "Xác suất biên", "Kỳ vọng và phương sai", "Xác suất đồng thời", "A", 3);
                AddCH("MH009", "Khoảng tin cậy 99% rộng hơn hay hẹp hơn khoảng tin cậy 95%?", "Rộng hơn", "Hẹp hơn", "Bằng nhau", "Không so sánh được", "A", 3);
                AddCH("MH009", "Kiểm định giả thuyết với sai lầm loại I (Type I error) là gì?", "Bác bỏ H0 khi H0 đúng", "Chấp nhận H0 khi H0 sai", "Bác bỏ H0 khi H0 sai", "Chấp nhận H0 khi H0 đúng", "A", 3);

                // --- VẬT LÝ ĐẠI CƯƠNG (MH006) ---
                AddCH("MH006", "Đơn vị đo công trong hệ SI là?", "Joule (J)", "Newton (N)", "Watt (W)", "Pascal (Pa)", "A", 1);
                AddCH("MH006", "Định luật I Newton còn được gọi là gì?", "Định luật quán tính", "Định luật gia tốc", "Định luật tương tác", "Định luật vạn vật hấp dẫn", "A", 1);
                AddCH("MH006", "Công thức tính động năng của vật khối lượng m, vận tốc v là?", "1/2 mv^2", "mv^2", "mgh", "1/2 m^2v", "A", 1);
                AddCH("MH006", "Đại lượng nào được bảo toàn trong hệ kín không có ma sát?", "Cơ năng", "Động năng", "Thế năng", "Vận tốc", "A", 1);
                AddCH("MH006", "Đơn vị của tần số là?", "Hertz (Hz)", "Giây (s)", "Mét (m)", "Vòng (vòng)", "A", 1);
                AddCH("MH006", "Gia tốc trọng trường trên Trái Đất xấp xỉ bằng?", "9.8 m/s^2", "10.8 m/s^2", "8.9 m/s^2", "9.8 m/s", "A", 1);
                AddCH("MH006", "Định luật bảo toàn động lượng áp dụng khi nào?", "Hệ kín, không có ngoại lực", "Hệ có ma sát", "Hệ có ngoại lực tác dụng", "Vật chuyển động chậm", "A", 2);
                AddCH("MH006", "Phương trình trạng thái khí lý tưởng là?", "PV = nRT", "P/V = nRT", "PV = n/R/T", "P = VnRT", "A", 2);
                AddCH("MH006", "Hiện tượng cảm ứng điện từ được phát hiện bởi ai?", "Michael Faraday", "Isaac Newton", "Albert Einstein", "Nikola Tesla", "A", 2);
                AddCH("MH006", "Định luật Coulomb mô tả lực tương tác giữa hai điện tích có độ lớn tỉ lệ nghịch với?", "Bình phương khoảng cách", "Khoảng cách", "Lập phương khoảng cách", "Căn bậc hai khoảng cách", "A", 2);
                AddCH("MH006", "Trong dao động điều hòa, gia tốc luôn hướng về đâu?", "Vị trí cân bằng", "Biên dương", "Biên âm", "Hướng chuyển động", "A", 2);
                AddCH("MH006", "Định luật Stefan-Boltzmann liên quan đến công suất bức xạ tỉ lệ với lũy thừa bậc mấy của nhiệt độ tuyệt đối?", "Bậc 4", "Bậc 2", "Bậc 3", "Bậc 1", "A", 3);
                AddCH("MH006", "Hiệu ứng Doppler xảy ra khi nguồn âm và người nghe có đặc điểm gì?", "Chuyển động tương đối với nhau", "Đứng yên so với nhau", "Cùng chuyển động cùng vận tốc", "Chỉ nguồn âm chuyển động", "A", 3);
                AddCH("MH006", "Theo thuyết tương đối hẹp, khối lượng của vật sẽ thay đổi thế nào khi vận tốc tiến gần tốc độ ánh sáng?", "Tăng lên", "Giảm đi", "Không đổi", "Biến mất", "A", 3);

                // --- HÓA HỌC ĐẠI CƯƠNG (MH007) ---
                AddCH("MH007", "Nguyên tố nào có ký hiệu hóa học là 'O'?", "Oxy", "Vàng", "Bạc", "Sắt", "A", 1);
                AddCH("MH007", "Công thức hóa học của muối ăn là?", "NaCl", "KCl", "CaCl2", "HCl", "A", 1);
                AddCH("MH007", "Số proton trong một nguyên tử Hydro là?", "1", "2", "0", "3", "A", 1);
                AddCH("MH007", "Đơn chất nào sau đây là kim loại ở điều kiện thường?", "Sắt (Fe)", "Oxy (O2)", "Lưu huỳnh (S)", "Clo (Cl2)", "A", 1);
                AddCH("MH007", "Liên kết trong phân tử H2 là liên kết gì?", "Cộng hóa trị", "Ion", "Kim loại", "Hydro", "A", 1);
                AddCH("MH007", "pH của dung dịch trung tính ở 25 độ C là bao nhiêu?", "7", "0", "14", "1", "A", 1);
                AddCH("MH007", "Định luật tuần hoàn các nguyên tố hóa học được phát minh bởi ai?", "Dmitri Mendeleev", "Antoine Lavoisier", "John Dalton", "Marie Curie", "A", 2);
                AddCH("MH007", "Phản ứng giữa axit và bazơ được gọi là phản ứng gì?", "Trung hòa", "Oxi hóa khử", "Phân hủy", "Thế", "A", 2);
                AddCH("MH007", "Đồng vị là các nguyên tử cùng nguyên tố nhưng khác nhau về số hạt nào?", "Nơtron", "Proton", "Electron", "Ion", "A", 2);
                AddCH("MH007", "Trong phản ứng oxi hóa khử, chất bị oxi hóa là chất?", "Nhường electron", "Nhận electron", "Chất xúc tác", "Chất khử", "A", 2);
                AddCH("MH007", "Dung dịch có pH > 7 được gọi là gì?", "Bazơ", "Axit", "Trung tính", "Muối", "A", 2);
                AddCH("MH007", "Cấu hình electron của nguyên tử Oxy (Z=8) là?", "1s2 2s2 2p4", "1s2 2s2 2p6", "1s2 2s2 2p3", "1s2 2s1 2p5", "A", 3);
                AddCH("MH007", "Nhiệt tạo thành tiêu chuẩn của một đơn chất bền ở điều kiện chuẩn bằng bao nhiêu?", "0", "1", "Dương", "Âm", "A", 3);
                AddCH("MH007", "Theo thuyết lai hóa, phân tử CH4 có kiểu lai hóa là gì?", "sp3", "sp2", "sp", "sp3d", "A", 3);

                // --- ĐẠI SỐ TUYẾN TÍNH (MH010) ---
                AddCH("MH010", "Định thức của ma trận đơn vị cấp n bằng?", "1", "0", "n", "-1", "A", 1);
                AddCH("MH010", "Hai vector được gọi là trực giao nếu tích vô hướng của chúng bằng?", "0", "1", "-1", "Vô cùng", "A", 1);
                AddCH("MH010", "Ma trận vuông A được gọi là khả nghịch nếu định thức của nó khác?", "0", "1", "-1", "2", "A", 1);
                AddCH("MH010", "Hạng của ma trận không (ma trận có tất cả phần tử bằng 0) là?", "0", "1", "Vô cùng", "Không xác định", "A", 1);
                AddCH("MH010", "Phép nhân ma trận A (m x n) với B (n x p) cho ra ma trận kích thước bao nhiêu?", "m x p", "p x m", "n x n", "m x n", "A", 1);
                AddCH("MH010", "Vector nào sau đây là vector không?", "(0, 0, 0)", "(1, 0, 0)", "(0, 1, 0)", "(1, 1, 1)", "A", 1);
                AddCH("MH010", "Tập hợp các nghiệm của một hệ phương trình tuyến tính thuần nhất tạo thành một?", "Không gian vector con", "Đường thẳng", "Mặt phẳng", "Tập rỗng", "A", 2);
                AddCH("MH010", "Ma trận chuyển vị của A là ma trận thu được bằng cách?", "Đổi hàng thành cột", "Đổi dấu các phần tử", "Nhân với nghịch đảo", "Lấy định thức", "A", 2);
                AddCH("MH010", "Trị riêng của ma trận đường chéo là gì?", "Các phần tử trên đường chéo", "Tổng các phần tử trên đường chéo", "Tích các phần tử trên đường chéo", "Luôn bằng 0", "A", 2);
                AddCH("MH010", "Một tập hợp các vector được gọi là độc lập tuyến tính nếu tổ hợp tuyến tính của chúng bằng 0 chỉ khi?", "Tất cả các hệ số bằng 0", "Có ít nhất một hệ số khác 0", "Các hệ số bằng 1", "Các hệ số dương", "A", 2);
                AddCH("MH010", "Số chiều của không gian nghiệm của hệ phương trình tuyến tính thuần nhất Ax=0 với A là ma trận 3x4 có hạng bằng 3 là?", "1", "0", "3", "4", "A", 2);
                AddCH("MH010", "Ma trận A được gọi là trực giao nếu?", "A^T * A = I", "A^T = A", "A^2 = A", "A^T = -A", "A", 3);
                AddCH("MH010", "Định lý Cayley-Hamilton phát biểu rằng mọi ma trận vuông đều thỏa mãn?", "Phương trình đặc trưng của chính nó", "Phương trình bậc nhất", "Hệ thức lượng giác", "Bất đẳng thức tam giác", "A", 3);
                AddCH("MH010", "Trong không gian Euclid, bất đẳng thức Cauchy-Schwarz phát biểu rằng |<u,v>| <= ?", "||u|| * ||v||", "||u|| + ||v||", "||u||^2 + ||v||^2", "||u|| / ||v||", "A", 3);

                XmlHelper.SaveXml(docCH, "CauHoi.xml");

                // --- TẠO ĐỀ THI MẪU CHO CÁC MÔN MỚI ---
                if (Session.CurrentUser != null)
                {
                    try
                    {
                        DeThiDAL.TaoDeThi("MH008", "Đề thi Giải tích - Mẫu", 60, 2, 1, 1);
                        DeThiDAL.TaoDeThi("MH006", "Đề thi Vật lý - Mẫu", 45, 2, 1, 1);
                    }
                    catch { }
                }

                return $"Đã dọn rác và thêm thành công! Mã câu hỏi mới nhất: CH{maxId:D3}";
            }
            catch (Exception ex)
            {
                return "Lỗi Seed dữ liệu: " + ex.Message;
            }
        }
    }
}