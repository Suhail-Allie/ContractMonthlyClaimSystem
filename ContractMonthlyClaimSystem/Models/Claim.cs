using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContractMonthlyClaimSystem.Models
{
    public class Claim
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter your name")]
        [Display(Name = "Lecturer Name")]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
        public string LecturerName { get; set; } = string.Empty;

        public DateTime SubmissionDate { get; set; } = DateTime.Now;

        [Required]
        [Range(0.1, 1000, ErrorMessage = "Hours worked must be between 0.1 and 1000")]
        [Display(Name = "Hours Worked")]
        public double HoursWorked { get; set; }

        [Required]
        [Range(1, 10000, ErrorMessage = "Hourly rate must be between 1 and 10000")]
        [Display(Name = "Hourly Rate (ZAR)")]
        public decimal HourlyRate { get; set; }

        [Display(Name = "Additional Notes")]
        public string? Notes { get; set; }

        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;

        public List<StatusUpdate> StatusHistory { get; set; } = new List<StatusUpdate>();

        [Display(Name = "Total Amount")]
        public decimal TotalAmount => (decimal)HoursWorked * HourlyRate;

        [Display(Name = "Document File Name")]
        public string? DocumentFileName { get; set; }

        public string? OriginalFileName { get; set; }

        public bool HasDocument => !string.IsNullOrEmpty(DocumentFileName);

        public string DisplayDocumentName
        {
            get
            {
                if (!string.IsNullOrEmpty(OriginalFileName))
                    return OriginalFileName;
                if (!string.IsNullOrEmpty(DocumentFileName))
                    return System.IO.Path.GetFileName(DocumentFileName);
                return "No document";
            }
        }

        public bool IsWithinHourLimit => HoursWorked <= 160;
        public bool IsWithinRateLimit => HourlyRate <= 500;
        public string ValidationMessage { get; set; } = string.Empty;

        public string ValidateClaim()
        {
            var messages = new System.Collections.Generic.List<string>();

            if (HoursWorked > 160)
                messages.Add("Hours worked exceed monthly limit (160 hours)");

            if (HourlyRate > 500)
                messages.Add("Hourly rate exceeds maximum allowed rate (R500)");

            if (TotalAmount > 80000)
                messages.Add("Total amount exceeds maximum allowed (R80,000)");

            ValidationMessage = messages.Count > 0 ? string.Join("; ", messages) : "Valid";
            return ValidationMessage;
        }

        public bool IsReadyForSubmission()
        {
            return !string.IsNullOrEmpty(LecturerName) &&
                   HoursWorked > 0 &&
                   HourlyRate > 0 &&
                   ValidateClaim() == "Valid";
        }

        public string GetValidationBadgeClass()
        {
            return ValidationMessage == "Valid" ? "bg-success" : "bg-danger";
        }

        public string GetStatusBadgeClass()
        {
            if (Status == ClaimStatus.Pending)
                return "bg-warning";
            else if (Status == ClaimStatus.Approved)
                return "bg-success";
            else if (Status == ClaimStatus.Rejected)
                return "bg-danger";
            else
                return "bg-secondary";
        }
    }

    public class StatusUpdate
    {
        public int Id { get; set; }
        public int ClaimId { get; set; }
        public ClaimStatus Status { get; set; }
        public DateTime UpdateDate { get; set; } = DateTime.Now;
        public string? UpdatedBy { get; set; }
        public string? Notes { get; set; }

        public string FormattedDate => UpdateDate.ToString("dd/MM/yyyy HH:mm");
    }
}