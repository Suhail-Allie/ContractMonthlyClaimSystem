using ContractMonthlyClaimSystem.Models;

namespace ContractMonthlyClaimSystem.Services
{
    public class ClaimService
    {
        private readonly List<Claim> _claims = new List<Claim>();
        private readonly List<LecturerProfile> _lecturers = new List<LecturerProfile>();
        private readonly List<ApprovalWorkflow> _workflows = new List<ApprovalWorkflow>();
        private readonly List<Invoice> _invoices = new List<Invoice>();
        private int _claimIdCounter = 1;
        private int _invoiceIdCounter = 1;

        public List<Claim> GetAllClaims()
        {
            return _claims.OrderByDescending(c => c.SubmissionDate).ToList();
        }

        public List<Claim> GetPendingClaims()
        {
            return _claims.Where(c => c.Status == ClaimStatus.Pending).ToList();
        }

        public List<Claim> GetClaimsForApproval(string role)
        {
            return _claims.Where(c =>
                c.Status == ClaimStatus.Pending ||
                c.Status == ClaimStatus.UnderReview)
                .ToList();
        }

        public Claim? GetClaimById(int id)
        {
            return _claims.FirstOrDefault(c => c.Id == id);
        }

        public void AddClaim(Claim claim)
        {
            claim.Id = _claimIdCounter++;

            // Automated validation
            claim.ValidationMessage = ValidateClaim(claim);

            // Initialize status history with the submitter's name
            claim.StatusHistory.Add(new StatusUpdate
            {
                Id = claim.StatusHistory.Count + 1,
                ClaimId = claim.Id,
                Status = claim.Status,
                UpdatedBy = claim.LecturerName,
                Notes = "Claim submitted" + (string.IsNullOrEmpty(claim.ValidationMessage) ? "" : $". Validation: {claim.ValidationMessage}")
            });

            // Create approval workflow
            CreateApprovalWorkflow(claim);

            _claims.Add(claim);
        }

        private string ValidateClaim(Claim claim)
        {
            var messages = new List<string>();

            if (claim.HoursWorked > 160)
                messages.Add("Hours worked exceed monthly limit (160 hours)");

            if (claim.HourlyRate > 500)
                messages.Add("Hourly rate exceeds maximum allowed rate (R500)");

            if (claim.TotalAmount > 80000)
                messages.Add("Total amount exceeds maximum allowed (R80,000)");

            return messages.Any() ? string.Join("; ", messages) : "Valid";
        }

        private void CreateApprovalWorkflow(Claim claim)
        {
            var workflow = new ApprovalWorkflow
            {
                Id = _workflows.Count + 1,
                ClaimId = claim.Id,
                CurrentApproverRole = UserRoles.Coordinator,
                NextApproverRole = UserRoles.Manager,
                Status = ApprovalStatus.Pending
            };

            _workflows.Add(workflow);
        }

        public void UpdateClaimStatus(int id, ClaimStatus newStatus, string updatedBy = "System")
        {
            var claim = GetClaimById(id);
            if (claim != null)
            {
                var oldStatus = claim.Status;
                claim.Status = newStatus;

                // Add to status history
                claim.StatusHistory.Add(new StatusUpdate
                {
                    Id = claim.StatusHistory.Count + 1,
                    ClaimId = claim.Id,
                    Status = newStatus,
                    UpdatedBy = updatedBy,
                    Notes = $"Status changed from {oldStatus} to {newStatus}"
                });

                // If approved, generate invoice
                if (newStatus == ClaimStatus.Approved)
                {
                    GenerateInvoice(claim);
                }
            }
        }

        public bool ProcessApproval(int claimId, string role, bool isApproved, string comments)
        {
            var claim = GetClaimById(claimId);
            var workflow = _workflows.FirstOrDefault(w => w.ClaimId == claimId);

            if (claim == null || workflow == null) return false;

            if (isApproved)
            {
                if (role == UserRoles.Coordinator)
                {
                    workflow.Status = ApprovalStatus.Approved;
                    workflow.CompletedAt = DateTime.Now;
                    workflow.Comments = comments;

                    // Move to next approver
                    var nextWorkflow = new ApprovalWorkflow
                    {
                        Id = _workflows.Count + 1,
                        ClaimId = claimId,
                        CurrentApproverRole = UserRoles.Manager,
                        Status = ApprovalStatus.Pending
                    };
                    _workflows.Add(nextWorkflow);

                    claim.Status = ClaimStatus.UnderReview;
                }
                else if (role == UserRoles.Manager)
                {
                    workflow.Status = ApprovalStatus.Approved;
                    workflow.CompletedAt = DateTime.Now;
                    workflow.Comments = comments;

                    claim.Status = ClaimStatus.Approved;
                    GenerateInvoice(claim);
                }
            }
            else
            {
                workflow.Status = ApprovalStatus.Rejected;
                workflow.CompletedAt = DateTime.Now;
                workflow.Comments = comments;
                claim.Status = ClaimStatus.Rejected;
            }

            return true;
        }

        private void GenerateInvoice(Claim claim)
        {
            var invoice = new Invoice
            {
                Id = _invoiceIdCounter++,
                InvoiceNumber = $"INV-{DateTime.Now:yyyyMMdd}-{_invoiceIdCounter:000}",
                ClaimId = claim.Id,
                Amount = claim.TotalAmount,
                GeneratedDate = DateTime.Now,
                Status = "Generated"
            };

            _invoices.Add(invoice);
        }

        public List<Claim> GetClaimsByLecturer(string lecturerName)
        {
            return _claims.Where(c => c.LecturerName.Equals(lecturerName, StringComparison.OrdinalIgnoreCase))
                         .OrderByDescending(c => c.SubmissionDate)
                         .ToList();
        }

        public List<string> GetAllLecturerNames()
        {
            return _claims.Select(c => c.LecturerName)
                         .Distinct()
                         .OrderBy(name => name)
                         .ToList();
        }

        public List<Invoice> GetInvoices()
        {
            return _invoices.OrderByDescending(i => i.GeneratedDate).ToList();
        }

        public List<ApprovalWorkflow> GetWorkflows()
        {
            return _workflows;
        }

        // HR Methods for lecturer management
        public void AddLecturer(LecturerProfile lecturer)
        {
            lecturer.Id = _lecturers.Count + 1;
            _lecturers.Add(lecturer);
        }

        public List<LecturerProfile> GetAllLecturers()
        {
            return _lecturers.OrderBy(l => l.FullName).ToList();
        }

        public LecturerProfile? GetLecturerById(int id)
        {
            return _lecturers.FirstOrDefault(l => l.Id == id);
        }

        public void UpdateLecturer(LecturerProfile lecturer)
        {
            var existing = GetLecturerById(lecturer.Id);
            if (existing != null)
            {
                existing.FullName = lecturer.FullName;
                existing.Email = lecturer.Email;
                existing.PhoneNumber = lecturer.PhoneNumber;
                existing.Department = lecturer.Department;
                existing.DefaultHourlyRate = lecturer.DefaultHourlyRate;
                existing.IsActive = lecturer.IsActive;
            }
        }
    }
}