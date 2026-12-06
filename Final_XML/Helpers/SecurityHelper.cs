using System.Security.Cryptography;
using System.Text;

namespace Final_XML.Helpers
{
    public static class SecurityHelper
    {
        public static string Sha256Hex(string plainText)
        {
            if (string.IsNullOrEmpty(plainText)) return "";

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(plainText));

                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2")); // "x2" để ra chữ thường
                }
                return builder.ToString();
            }
        }
    }
}