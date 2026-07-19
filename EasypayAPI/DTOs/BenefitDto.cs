using System.ComponentModel.DataAnnotations;

namespace EasypayAPI.DTOs
{
    public class BenefitCreateDto
    {
        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public string BenefitType { get; set; }
            = string.Empty;

        [Required]
        public decimal Amount { get; set; }

        public string? Description { get; set; }

        [Required]
        public DateTime EffectiveDate { get; set; }

        public DateTime? EndDate { get; set; }
    }

    public class BenefitResponseDto
    {
        public int BenefitId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
            = string.Empty;
        public string BenefitType { get; set; }
            = string.Empty;
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; }
            = string.Empty;
    }

    public class BenefitUpdateDto
    {
        public decimal? Amount { get; set; }
        public string? Description { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Status { get; set; }
    }
}
