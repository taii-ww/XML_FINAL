namespace Final_XML.Helpers
{
    public class ValidationError
    {
        public int LineNumber { get; set; }
        public int LinePosition { get; set; }
        public string Message { get; set; }
        public string Severity { get; set; }

        public override string ToString()
        {
            return $"Dòng {LineNumber}, Cột {LinePosition} [{Severity}]: {Message}";
        }
    }
}