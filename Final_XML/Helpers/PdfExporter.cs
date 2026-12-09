using System;
using System.IO;
using System.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Final_XML.Models;
using Final_XML.DAL;

namespace Final_XML.Helpers
{
    public static class PdfExporter
    {
        public static void Export(DeThi dt, string outputPath, bool showAnswer)
        {
            // Sử dụng font hệ thống (Arial) để hiển thị đúng tiếng Việt
            string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "Arial.ttf");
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

                // --- HEADER ---
                Paragraph title = new Paragraph(dt.TenDeThi.ToUpper(), fontTieuDe);
                title.Alignment = Element.ALIGN_CENTER;
                document.Add(title);

                var monHoc = MonHocDAL.GetById(dt.MaMonHoc);
                Paragraph info = new Paragraph($"Môn: {monHoc?.TenMonHoc} | Thời gian: {dt.ThoiGianLamBai} phút | Ngày tạo: {dt.NgayTao}", fontNghieng);
                info.Alignment = Element.ALIGN_CENTER;
                document.Add(info);
                document.Add(new Paragraph("--------------------------------------------------------------------------------", fontThuong));

                // --- BODY (DANH SÁCH CÂU HỎI) ---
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
                        document.Add(new Paragraph("................................................................", fontThuong));
                        document.Add(new Paragraph("................................................................", fontThuong));
                        document.Add(new Paragraph("................................................................", fontThuong));
                        document.Add(new Paragraph("................................................................", fontThuong));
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
    }
}
