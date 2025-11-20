namespace ContractMonthlyClaimSystem.Models
{
    public class ApprovalWorkflow
    {
        public int Id { get; set; }
        public int ClaimId { get; set; }
        public string CurrentApproverRole { get; set; } = string.Empty;
        public string NextApproverRole { get; set; } = string.Empty;
        public ApprovalStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }
        public string? Comments { get; set; }
    }

    public enum ApprovalStatus
    {
        Pending,
        Approved,
        Rejected,
        Escalated
    }

    public class ApprovalCriteria
    {
        public int Id { get; set; }
        public string Role { get; set; } = string.Empty;
        public decimal MaxHoursAllowed { get; set; } = 160;
        public decimal MaxHourlyRateAllowed { get; set; } = 500;
        public decimal MaxTotalAmountAllowed { get; set; } = 80000; // 160 * 500
        public bool RequiresDocumentation { get; set; } = true;
    }

    public class Invoice
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public int ClaimId { get; set; }
        public DateTime GeneratedDate { get; set; } = DateTime.Now;
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Generated";
        public string? PaymentReference { get; set; }
    }
}