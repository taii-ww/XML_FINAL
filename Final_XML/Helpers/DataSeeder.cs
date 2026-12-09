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
        // Chạy 1 lần sau khi đăng nhập (cần Session):
        // MessageBox.Show(DataSeeder.SeedData());
        public static string SeedData()
        {
            try
            {
                var docMon = XmlHelper.LoadXml("MonHoc.xml");
                var docCH = XmlHelper.LoadXml("CauHoi.xml");
                var docDT = XmlHelper.LoadXml("DeThi.xml");

                var cacCauRac = docCH.Descendants("CauHoi").Where(x =>
                {
                    string ma = x.Element("MaCauHoi")?.Value;
                    if (ma != null && ma.StartsWith("CH") && int.TryParse(ma.Substring(2), out int id)) return id >= 52;
                    return false;
                }).ToList();
                var maXoa = new HashSet<string>(cacCauRac.Select(x => x.Element("MaCauHoi")?.Value));
                foreach (var rac in cacCauRac) rac.Remove();

                string[] monMoi = { "MH006", "MH007", "MH008", "MH009", "MH010" };
                foreach (var dt in docDT.Descendants("DeThi").ToList())
                {
                    string maMon = dt.Element("MaMonHoc")?.Value;
                    bool dungCauMoi = dt.Element("CacCauHoi")?.Elements("MaCauHoi").Any(c => maXoa.Contains(c.Value)) == true;
                    if (monMoi.Contains(maMon) || dungCauMoi)
                        dt.Remove();
                }
                XmlHelper.SaveXml(docDT, "DeThi.xml");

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

                int maxId = 51;
                var maTheoMon = new Dictionary<string, List<string>>();

                void AddCH(string mon, string loaiCauHoi, string noiDung, string a, string b, string c, string d, string dung, int kho)
                {
                    maxId++;
                    string maMoi = $"CH{maxId:D3}";
                    var el = new XElement("CauHoi",
                        new XElement("MaCauHoi", maMoi),
                        new XElement("LoaiCauHoi", loaiCauHoi),
                        new XElement("NoiDung", noiDung)
                    );
                    if (loaiCauHoi == "TracNghiem")
                    {
                        el.Add(
                            new XElement("DapAnA", a), new XElement("DapAnB", b),
                            new XElement("DapAnC", c), new XElement("DapAnD", d)
                        );
                    }
                    if (!string.IsNullOrWhiteSpace(dung))
                        el.Add(new XElement("DapAnDung", dung));
                    el.Add(new XElement("DoKho", kho), new XElement("MaMonHoc", mon));
                    docCH.Root.Add(el);

                    if (!maTheoMon.ContainsKey(mon)) maTheoMon[mon] = new List<string>();
                    maTheoMon[mon].Add(maMoi);
                }

                void AddTN(string mon, string nd, string a, string b, string c, string d, string dung, int kho)
                    => AddCH(mon, "TracNghiem", nd, a, b, c, d, dung, kho);

                void AddTL(string mon, string nd, string goiY, int kho)
                    => AddCH(mon, "TuLuan", nd, null, null, null, null, goiY, kho);

                // --- VẬT LÝ (MH006): 7 TN + 5 TL ---
                AddTN("MH006", "Đơn vị đo công trong hệ SI là?", "Joule (J)", "Newton (N)", "Watt (W)", "Pascal (Pa)", "A", 1);
                AddTN("MH006", "Định luật I Newton còn được gọi là gì?", "Định luật quán tính", "Định luật gia tốc", "Định luật tương tác", "Định luật vạn vật hấp dẫn", "A", 1);
                AddTN("MH006", "Công thức động năng của vật khối lượng m, vận tốc v là?", "1/2 mv^2", "mv^2", "mgh", "1/2 m^2v", "A", 1);
                AddTN("MH006", "Gia tốc trọng trường trên Trái Đất xấp xỉ?", "9.8 m/s^2", "10.8 m/s^2", "8.9 m/s^2", "9.8 m/s", "A", 1);
                AddTN("MH006", "Phương trình trạng thái khí lý tưởng là?", "PV = nRT", "P/V = nRT", "PV = n/R/T", "P = VnRT", "A", 2);
                AddTN("MH006", "Định luật Coulomb: lực tỉ lệ nghịch với?", "Bình phương khoảng cách", "Khoảng cách", "Lập phương khoảng cách", "Căn bậc hai khoảng cách", "A", 2);
                AddTN("MH006", "Hiệu ứng Doppler xảy ra khi nguồn âm và người nghe?", "Chuyển động tương đối với nhau", "Đứng yên so với nhau", "Cùng vận tốc", "Chỉ nguồn chuyển động", "A", 3);
                AddTL("MH006", "Trình bày nội dung định luật II Newton và nêu ý nghĩa của vectơ lực.", "F = ma; lực gây gia tốc cùng phương chiều với lực.", 1);
                AddTL("MH006", "Phân biệt động năng và thế năng. Nêu điều kiện bảo toàn cơ năng.", "Động năng 1/2 mv^2; thế năng phụ thuộc vị trí; hệ kín không ma sát thì cơ năng bảo toàn.", 2);
                AddTL("MH006", "Giải thích hiện tượng cảm ứng điện từ (định luật Faraday).", "Suất điện động cảm ứng tỉ lệ với tốc độ biến thiên từ thông qua mạch.", 2);
                AddTL("MH006", "Mô tả dao động điều hòa: phương trình li độ, vận tốc, gia tốc.", "x = A cos(ωt+φ); v = -Aω sin(...); a = -ω^2 x, gia tốc hướng về vị trí cân bằng.", 3);
                AddTL("MH006", "Nêu nội dung định luật Stefan–Boltzmann về bức xạ nhiệt.", "Công suất bức xạ tỉ lệ T^4 (nhiệt độ tuyệt đối).", 3);

                // --- HÓA (MH007) ---
                AddTN("MH007", "Nguyên tố nào có ký hiệu hóa học là 'O'?", "Oxy", "Vàng", "Bạc", "Sắt", "A", 1);
                AddTN("MH007", "Công thức hóa học của muối ăn là?", "NaCl", "KCl", "CaCl2", "HCl", "A", 1);
                AddTN("MH007", "Số proton trong một nguyên tử Hydro là?", "1", "2", "0", "3", "A", 1);
                AddTN("MH007", "pH của dung dịch trung tính ở 25°C là?", "7", "0", "14", "1", "A", 1);
                AddTN("MH007", "Phản ứng giữa axit và bazơ được gọi là?", "Trung hòa", "Oxi hóa khử", "Phân hủy", "Thế", "A", 2);
                AddTN("MH007", "Đồng vị khác nhau về số hạt nào?", "Nơtron", "Proton", "Electron", "Ion", "A", 2);
                AddTN("MH007", "Phân tử CH4 có kiểu lai hóa?", "sp3", "sp2", "sp", "sp3d", "A", 3);
                AddTL("MH007", "Trình bày khái niệm liên kết cộng hóa trị và lấy ví dụ phân tử H2.", "Dùng chung cặp electron; H–H là cộng hóa trị không cực.", 1);
                AddTL("MH007", "Giải thích thang pH: thế nào là axit, bazơ, trung tính.", "pH<7 axit, =7 trung tính, >7 bazơ (25°C).", 2);
                AddTL("MH007", "Phân biệt chất oxi hóa và chất khử trong phản ứng oxi hóa–khử.", "Chất khử nhường e (bị oxi hóa); chất oxi hóa nhận e (bị khử).", 2);
                AddTL("MH007", "Nêu định luật tuần hoàn của Mendeleev và ý nghĩa bảng tuần hoàn.", "Tính chất nguyên tố biến đổi tuần hoàn theo điện tích hạt nhân / số hiệu nguyên tử.", 3);
                AddTL("MH007", "Viết cấu hình electron nguyên tử Oxy (Z=8) và giải thích vị trí nhóm VIA.", "1s2 2s2 2p4; 6 electron lớp ngoài nên thuộc nhóm VIA (nhóm 16).", 3);

                // --- GIẢI TÍCH (MH008) ---
                AddTN("MH008", "Đạo hàm của sin(x) là gì?", "cos(x)", "-cos(x)", "-sin(x)", "tan(x)", "A", 1);
                AddTN("MH008", "Tích phân bất định của 2x là?", "x^2 + C", "2x^2 + C", "x + C", "2 + C", "A", 1);
                AddTN("MH008", "Giới hạn của 1/x khi x → ∞ là?", "0", "1", "Vô cùng", "Không tồn tại", "A", 1);
                AddTN("MH008", "Đạo hàm của một hằng số bằng?", "0", "1", "Hằng số đó", "Không xác định", "A", 1);
                AddTN("MH008", "Đạo hàm của ln(x) là?", "1/x", "ln(x)/x", "x", "e^x", "A", 2);
                AddTN("MH008", "Tích phân xác định của x từ 0 đến 1 là?", "1/2", "1", "1/3", "2", "A", 2);
                AddTN("MH008", "Điều kiện cần để f có cực trị tại x0 là?", "f'(x0) = 0", "f''(x0) > 0", "f''(x0) < 0", "f(x0) = 0", "A", 3);
                AddTL("MH008", "Nêu định nghĩa đạo hàm tại một điểm và ý nghĩa hình học.", "Giới hạn [f(x0+h)-f(x0)]/h khi h→0; hệ số góc tiếp tuyến.", 1);
                AddTL("MH008", "Phát biểu quy tắc L'Hôpital và nêu dạng vô định áp dụng.", "Dạng 0/0 hoặc ∞/∞: lim f/g = lim f'/g' nếu tồn tại.", 2);
                AddTL("MH008", "Trình bày công thức tích phân từng phần.", "∫u dv = uv − ∫v du.", 2);
                AddTL("MH008", "Nêu điều kiện hội tụ của chuỗi số dương (tiêu chuẩn so sánh).", "0 ≤ an ≤ bn: nếu Σbn hội tụ thì Σan hội tụ; nếu Σan phân kỳ thì Σbn phân kỳ.", 3);
                AddTL("MH008", "Viết khai triển Maclaurin của e^x (số hạng tổng quát).", "e^x = Σ x^n / n! (n = 0 → ∞).", 3);

                // --- XÁC SUẤT (MH009) ---
                AddTN("MH009", "Xác suất tung đồng xu ra mặt sấp là?", "1/2", "1/3", "1/4", "1", "A", 1);
                AddTN("MH009", "Không gian mẫu khi gieo 1 xúc xắc có bao nhiêu phần tử?", "6", "12", "36", "3", "A", 1);
                AddTN("MH009", "Xác suất của biến cố chắc chắn là?", "1", "0", "0.5", "Vô cùng", "A", 1);
                AddTN("MH009", "Phương sai đo lường điều gì?", "Mức độ phân tán", "Giá trị trung bình", "Giá trị lớn nhất", "Giá trị nhỏ nhất", "A", 1);
                AddTN("MH009", "Nếu A, B độc lập thì P(A ∩ B) bằng?", "P(A)·P(B)", "P(A)+P(B)", "P(A)+P(B)−P(A)P(B)", "P(A|B)", "A", 2);
                AddTN("MH009", "Độ lệch chuẩn là?", "Căn bậc hai của phương sai", "Bình phương phương sai", "Nghịch đảo phương sai", "Trung bình cộng", "A", 2);
                AddTN("MH009", "Sai lầm loại I (Type I error) là?", "Bác bỏ H0 khi H0 đúng", "Chấp nhận H0 khi H0 sai", "Bác bỏ H0 khi H0 sai", "Chấp nhận H0 khi H0 đúng", "A", 3);
                AddTL("MH009", "Định nghĩa xác suất cổ điển và nêu điều kiện áp dụng.", "P(A) = |A|/|Ω| khi các kết quả đồng khả năng, Ω hữu hạn.", 1);
                AddTL("MH009", "Nêu công thức xác suất đầy đủ và nêu khi nào dùng.", "P(B) = Σ P(Ai)P(B|Ai) khi {Ai} là hệ đầy đủ.", 2);
                AddTL("MH009", "Trình bày phân phối nhị thức B(n,p): kỳ vọng và phương sai.", "E(X)=np; Var(X)=np(1-p).", 2);
                AddTL("MH009", "Phát biểu định lý Bayes và ý nghĩa trong suy diễn.", "P(Ai|B) = P(Ai)P(B|Ai) / P(B); cập nhật xác suất tiên nghiệm.", 3);
                AddTL("MH009", "Giải thích khoảng tin cậy: vì sao khoảng 99% rộng hơn 95%?", "Mức tin cậy cao hơn đòi hỏi biên độ sai số lớn hơn (z lớn hơn).", 3);

                // --- ĐẠI SỐ TT (MH010) ---
                AddTN("MH010", "Định thức của ma trận đơn vị cấp n bằng?", "1", "0", "n", "-1", "A", 1);
                AddTN("MH010", "Hai vector trực giao nếu tích vô hướng bằng?", "0", "1", "-1", "Vô cùng", "A", 1);
                AddTN("MH010", "Ma trận vuông khả nghịch khi định thức khác?", "0", "1", "-1", "2", "A", 1);
                AddTN("MH010", "Hạng của ma trận không là?", "0", "1", "Vô cùng", "Không xác định", "A", 1);
                AddTN("MH010", "A (m×n) nhân B (n×p) cho ma trận kích thước?", "m × p", "p × m", "n × n", "m × n", "A", 2);
                AddTN("MH010", "Ma trận chuyển vị của A thu được bằng cách?", "Đổi hàng thành cột", "Đổi dấu phần tử", "Nhân nghịch đảo", "Lấy định thức", "A", 2);
                AddTN("MH010", "Ma trận A trực giao nếu?", "A^T A = I", "A^T = A", "A^2 = A", "A^T = -A", "A", 3);
                AddTL("MH010", "Định nghĩa độc lập tuyến tính của một họ vector.", "Σ αi vi = 0 chỉ khi mọi αi = 0.", 1);
                AddTL("MH010", "Nêu cách tính định thức cấp 3 (Sarrus hoặc khai triển).", "Khai triển theo hàng/cột hoặc quy tắc Sarrus.", 2);
                AddTL("MH010", "Trình bày ý nghĩa hạng ma trận và liên hệ với số nghiệm hệ tuyến tính.", "Hạng = số phương trình độc lập; so sánh rank(A) và rank(A|b) để kết luận nghiệm.", 2);
                AddTL("MH010", "Định nghĩa trị riêng, vector riêng của ma trận vuông.", "Av = λv, v ≠ 0; λ là trị riêng.", 3);
                AddTL("MH010", "Phát biểu định lý Cayley–Hamilton.", "Mọi ma trận vuông thỏa phương trình đặc trưng của chính nó.", 3);

                XmlHelper.SaveXml(docCH, "CauHoi.xml");

                int soDe = 0;
                if (Session.CurrentUser == null)
                    return $"Đã thêm câu CH052–CH{maxId:D3}. Chưa tạo đề: cần đăng nhập rồi chạy SeedData() lần nữa (câu hỏi đã có sẽ được dọn và sinh lại).";

                void TaoDeMau(string maMon, string tenDe, int tg)
                {
                    var ds = maTheoMon[maMon];
                    var chon = new List<string> { ds[0], ds[2], ds[4], ds[7], ds[9] };
                    DeThiDAL.Insert(new DeThi
                    {
                        MaDeThi = DeThiDAL.SinhMaDeThiMoi(),
                        TenDeThi = tenDe,
                        MaMonHoc = maMon,
                        ThoiGianLamBai = tg,
                        NgayTao = DateTime.Now.ToString("yyyy-MM-dd"),
                        CacCauHoi = chon
                    });
                    soDe++;
                }

                TaoDeMau("MH006", "Đề mẫu Vật lý đại cương", 45);
                TaoDeMau("MH007", "Đề mẫu Hóa học đại cương", 45);
                TaoDeMau("MH008", "Đề mẫu Giải tích", 60);
                TaoDeMau("MH009", "Đề mẫu Xác suất thống kê", 60);
                TaoDeMau("MH010", "Đề mẫu Đại số tuyến tính", 60);

                return $"Đã seed xong: câu CH052–CH{maxId:D3} (60 câu) và {soDe} đề mẫu.";
            }
            catch (Exception ex)
            {
                return "Lỗi Seed dữ liệu: " + ex.Message;
            }
        }
    }
}
