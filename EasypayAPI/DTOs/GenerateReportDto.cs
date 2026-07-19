namespace EasypayAPI.DTOs
{
    public class GenerateReportDto
    {
        public string ReportType { get; set; }
            = string.Empty;
        public string? Month { get; set; }
        public string? Year { get; set; }
    }
}