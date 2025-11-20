using Microsoft.AspNetCore.Mvc;
using ContractMonthlyClaimSystem.Models;
using ContractMonthlyClaimSystem.Services;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class HRController : Controller
    {
        private readonly ClaimService _claimService;

        public HRController(ClaimService claimService)
        {
            _claimService = claimService;
        }

        public IActionResult Dashboard()
        {
            var claims = _claimService.GetAllClaims();
            var lecturers = _claimService.GetAllLecturers();
            var invoices = _claimService.GetInvoices();

            ViewBag.TotalLecturers = lecturers.Count;
            ViewBag.TotalClaims = claims.Count;
            ViewBag.PendingClaims = claims.Count(c => c.Status == ClaimStatus.Pending);
            ViewBag.TotalInvoices = invoices.Count;
            ViewBag.TotalInvoiceAmount = invoices.Sum(i => i.Amount);

            return View();
        }

        public IActionResult LecturerManagement()
        {
            var lecturers = _claimService.GetAllLecturers();
            return View(lecturers);
        }

        public IActionResult AddLecturer()
        {
            return View(new LecturerProfile());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddLecturer(LecturerProfile lecturer)
        {
            if (ModelState.IsValid)
            {
                _claimService.AddLecturer(lecturer);
                TempData["SuccessMessage"] = $"Lecturer {lecturer.FullName} added successfully.";
                return RedirectToAction("LecturerManagement");
            }
            return View(lecturer);
        }

        public IActionResult EditLecturer(int id)
        {
            var lecturer = _claimService.GetLecturerById(id);
            if (lecturer == null)
            {
                return NotFound();
            }
            return View(lecturer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditLecturer(LecturerProfile lecturer)
        {
            if (ModelState.IsValid)
            {
                _claimService.UpdateLecturer(lecturer);
                TempData["SuccessMessage"] = $"Lecturer {lecturer.FullName} updated successfully.";
                return RedirectToAction("LecturerManagement");
            }
            return View(lecturer);
        }

        public IActionResult InvoiceManagement()
        {
            var invoices = _claimService.GetInvoices();
            return View(invoices);
        }

        public IActionResult GenerateInvoiceReport()
        {
            var invoices = _claimService.GetInvoices();
            var reportData = invoices.Select(i => new {
                i.InvoiceNumber,
                i.GeneratedDate,
                i.Amount,
                i.Status,
                i.PaymentReference
            }).ToList();

            return Json(new
            {
                success = true,
                data = reportData,
                totalAmount = invoices.Sum(i => i.Amount),
                generatedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            });
        }

        public IActionResult ClaimsOverview()
        {
            var claims = _claimService.GetAllClaims();
            return View(claims);
        }

        public IActionResult ExportClaimsData()
        {
            var claims = _claimService.GetAllClaims();
            var csvData = "ClaimID,LecturerName,SubmissionDate,HoursWorked,HourlyRate,TotalAmount,Status,ValidationMessage\n";

            foreach (var claim in claims)
            {
                csvData += $"{claim.Id},{claim.LecturerName},{claim.SubmissionDate:yyyy-MM-dd},{claim.HoursWorked},{claim.HourlyRate},{claim.TotalAmount},{claim.Status},{claim.ValidationMessage}\n";
            }

            var bytes = System.Text.Encoding.UTF8.GetBytes(csvData);
            return File(bytes, "text/csv", $"Claims_Export_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }

        public IActionResult SystemReports()
        {
            var claims = _claimService.GetAllClaims();
            var lecturers = _claimService.GetAllLecturers();
            var invoices = _claimService.GetInvoices();

            var report = new
            {
                Summary = new
                {
                    TotalLecturers = lecturers.Count,
                    TotalClaims = claims.Count,
                    ApprovedClaims = claims.Count(c => c.Status == ClaimStatus.Approved),
                    PendingClaims = claims.Count(c => c.Status == ClaimStatus.Pending),
                    TotalInvoiceAmount = invoices.Sum(i => i.Amount)
                },
                MonthlyBreakdown = claims
                    .Where(c => c.Status == ClaimStatus.Approved)
                    .GroupBy(c => new { c.SubmissionDate.Year, c.SubmissionDate.Month })
                    .Select(g => new {
                        Period = $"{g.Key.Year}-{g.Key.Month:00}",
                        Amount = g.Sum(c => c.TotalAmount),
                        Claims = g.Count()
                    })
                    .ToList()
            };

            return Json(report);
        }
    }
}