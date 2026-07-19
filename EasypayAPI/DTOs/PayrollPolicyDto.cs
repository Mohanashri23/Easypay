namespace EasypayAPI.DTOs
{
    public class PayrollPolicyCreateDto
    {
        public string PolicyName { get; set; }
            = string.Empty;
        public string PolicyType { get; set; }
            = string.Empty;
        public decimal Percentage { get; set; }
        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; } = 1;
    }
}