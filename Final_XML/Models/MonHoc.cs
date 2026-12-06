namespace Final_XML.Models
{
    public class MonHoc
    {
        public string MaMonHoc { get; set; }
        public string TenMonHoc { get; set; }
        public string MoTa { get; set; }

        public MonHoc() { }

        public MonHoc(string ma, string ten, string moTa)
        {
            MaMonHoc = ma;
            TenMonHoc = ten;
            MoTa = moTa;
        }
    }
}