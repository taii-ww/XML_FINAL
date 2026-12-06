using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Xsl;

namespace Final_XML.Helpers
{
    public static class XslHelper
    {
        // Hàm chuyển đổi XML + XSLT thành chuỗi HTML
        public static string TransformToHtml(string xslFile, string maDeThi)
        {
            try
            {
                // Đường dẫn tới file XSLT và file XML đầu vào
                string xslPath = Path.Combine(Application.StartupPath, "Styles", xslFile);
                string xmlPath = XmlHelper.DataPath("DeThi.xml");

                if (!File.Exists(xslPath)) throw new Exception($"Không tìm thấy file XSLT: {xslPath}");
                if (!File.Exists(xmlPath)) throw new Exception($"Không tìm thấy file DeThi.xml");

                // Cấu hình XSLT (Bật document() để đọc chéo file CauHoi.xml và MonHoc.xml)
                XsltSettings settings = new XsltSettings(enableDocumentFunction: true, enableScript: false);
                XslCompiledTransform xslt = new XslCompiledTransform();
                xslt.Load(xslPath, settings, new XmlUrlResolver());

                // Truyền tham số vào XSLT
                XsltArgumentList args = new XsltArgumentList();
                args.AddParam("maDeThi", "", maDeThi);
                // Phải dùng Uri tuyệt đối (AbsoluteUri) để XSLT biết đường dẫn tới thư mục Data
                args.AddParam("cauHoiPath", "", new Uri(XmlHelper.DataPath("CauHoi.xml")).AbsoluteUri);
                args.AddParam("monHocPath", "", new Uri(XmlHelper.DataPath("MonHoc.xml")).AbsoluteUri);

                // Thực hiện biến đổi
                using (StringWriter sw = new StringWriter())
                {
                    using (XmlReader xr = XmlReader.Create(xmlPath))
                    {
                        xslt.Transform(xr, args, sw);
                    }
                    return sw.ToString();
                }
            }
            catch (Exception ex)
            {
                return $"<html><body style='color:red; font-family:Arial;'><h3>Lỗi hiển thị:</h3><p>{ex.Message}</p></body></html>";
            }
        }

        // Hàm xuất trực tiếp ra file HTML
        public static void TransformToFile(string xslFile, string maDeThi, string outputPath)
        {
            string htmlContent = TransformToHtml(xslFile, maDeThi);
            // Ghi file với encoding UTF-8 để không bị lỗi font tiếng Việt
            File.WriteAllText(outputPath, htmlContent, new UTF8Encoding(true));
        }
    }
}