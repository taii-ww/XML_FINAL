using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;

namespace Final_XML.Helpers
{
    public static class XmlHelper
    {
        public static string DataPath(string fileName) => Path.Combine(Application.StartupPath, "Data", fileName);
        public static string SchemaPath(string fileName) => Path.Combine(Application.StartupPath, "Schemas", fileName);

        public static XDocument LoadXml(string fileName)
        {
            string path = DataPath(fileName);
            if (!File.Exists(path))
                throw new FileNotFoundException($"Không tìm thấy file dữ liệu tại: {path}");

            string xsdFile = Path.GetFileNameWithoutExtension(fileName) + ".xsd";
            if (ValidateXml(fileName, xsdFile, out List<string> errors))
            {
                return XDocument.Load(path);
            }
            else
            {
                throw new Exception($"File {fileName} không hợp lệ theo chuẩn XSD:\n" + string.Join("\n", errors));
            }
        }

        public static void SaveXml(XDocument doc, string fileName)
        {
            string path = DataPath(fileName);
            string tempPath = path + ".tmp";

            try
            {
                doc.Save(tempPath);

                string xsdFile = Path.GetFileNameWithoutExtension(fileName) + ".xsd";
                string xsdPath = SchemaPath(xsdFile);

                XmlSchemaSet schemas = new XmlSchemaSet();
                schemas.Add("", xsdPath);

                List<string> errors = new List<string>();
                bool isValid = true;

                using (XmlReader reader = XmlReader.Create(tempPath))
                {
                    XDocument tempDoc = XDocument.Load(reader);
                    tempDoc.Validate(schemas, (o, e) => {
                        isValid = false;
                        errors.Add($"Dòng {e.Exception.LineNumber}, Cột {e.Exception.LinePosition}: {e.Message}");
                    });
                }

                if (!isValid)
                {
                    File.Delete(tempPath);
                    throw new Exception("Dữ liệu không hợp lệ:\n" + string.Join("\n", errors));
                }

                // Sửa: Backup và thay thế an toàn, không xóa file gốc trước
                BackupFile(fileName);

                if (File.Exists(path))
                {
                    File.Replace(tempPath, path, null); // Thay thế an toàn
                }
                else
                {
                    File.Move(tempPath, path);
                }
            }
            catch (Exception ex)
            {
                if (File.Exists(tempPath)) { try { File.Delete(tempPath); } catch { } }
                throw new Exception($"Lỗi khi lưu file {fileName}:\n{ex.Message}"); // Ném lỗi về caller
            }
        }

        public static bool ValidateXmlDetail(string xmlFile, string xsdFile, out List<ValidationError> detailedErrors)
        {
            List<ValidationError> errorList = new List<ValidationError>();
            detailedErrors = errorList;
            string xmlPath = DataPath(xmlFile);
            string xsdPath = SchemaPath(xsdFile);

            try
            {
                if (!File.Exists(xmlPath) || !File.Exists(xsdPath))
                {
                    errorList.Add(new ValidationError { Message = "Không tìm thấy file XML hoặc XSD.", Severity = "Error" });
                    return false;
                }

                XmlSchemaSet schemas = new XmlSchemaSet();
                schemas.Add("", xsdPath);

                XDocument doc = XDocument.Load(xmlPath);
                bool isValid = true;

                doc.Validate(schemas, (o, e) =>
                {
                    isValid = false;
                    errorList.Add(new ValidationError
                    {
                        LineNumber = e.Exception.LineNumber,
                        LinePosition = e.Exception.LinePosition,
                        Message = e.Message,
                        Severity = e.Severity.ToString()
                    });
                });

                return isValid;
            }
            catch (Exception ex)
            {
                errorList.Add(new ValidationError { Message = "Lỗi hệ thống: " + ex.Message, Severity = "Error" });
                return false;
            }
        }

        public static bool ValidateXml(string xmlFile, string xsdFile, out List<string> errors)
        {
            bool result = ValidateXmlDetail(xmlFile, xsdFile, out List<ValidationError> detailErrors);
            errors = detailErrors.Select(e => e.ToString()).ToList();
            return result;
        }

        public static void BackupFile(string fileName)
        {
            string sourcePath = DataPath(fileName);
            if (!File.Exists(sourcePath)) return;

            string backupDir = Path.Combine(Application.StartupPath, "Data", "Backup");
            if (!Directory.Exists(backupDir)) Directory.CreateDirectory(backupDir);

            string backupFileName = $"{Path.GetFileNameWithoutExtension(fileName)}_{DateTime.Now:yyyyMMdd_HHmmss_fff}{Path.GetExtension(fileName)}";
            string backupPath = Path.Combine(backupDir, backupFileName);

            // Sửa: Truyền lỗi backup ra ngoài (không nuốt lỗi)
            File.Copy(sourcePath, backupPath, true);

            var files = new DirectoryInfo(backupDir).GetFiles($"{Path.GetFileNameWithoutExtension(fileName)}_*{Path.GetExtension(fileName)}")
                                                    .OrderByDescending(f => f.CreationTime).ToList();
            if (files.Count > 20)
            {
                for (int i = 20; i < files.Count; i++) files[i].Delete();
            }
        }
    }
}