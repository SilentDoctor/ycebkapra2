namespace ArendaApp.Models
{
    public class ValidationResult
    {
        public string PhoneNumber           { get; set; } = string.Empty;
        public bool   Criterion1Passed      { get; set; }
        public string Criterion1Description { get; set; } = string.Empty;
        public bool   Criterion2Passed      { get; set; }
        public string Criterion2Description { get; set; } = string.Empty;
        public bool   IsValid               { get; set; }
        public string ResultText            { get; set; } = string.Empty;
    }
}
