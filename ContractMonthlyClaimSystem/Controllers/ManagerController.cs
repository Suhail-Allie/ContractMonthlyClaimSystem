using Microsoft.AspNetCore.Mvc;
using ContractMonthlyClaimSystem.Models;
using ContractMonthlyClaimSystem.Services;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class ManagerController : Controller
    {
        private readonly ClaimService _claimService;

        public ManagerController(ClaimService claimService)
        {
            _claimService = claimService;
        }

        public IActionResult Dashboard()
        {
            var pendingClaims = _claimService.GetClaimsForApproval(UserRoles.Manager)
                .Where(c => c.Status == ClaimStatus.UnderReview)
                .ToList();
            return View(pendingClaims);
        }

        public IActionResult ReviewClaim(int id)
        {
            var claim = _claimService.GetClaimById(id);
            if (claim == null)
            {
                return NotFound();
            }

            ViewBag.ValidationMessage = claim.ValidationMessage;
            ViewBag.IsValid = claim.ValidationMessage == "Valid";

            return View(claim);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult FinalApprove(int id, string comments)
        {
            var result = _claimService.ProcessApproval(id, UserRoles.Manager, true, comments);

            if (result)
            {
                TempData["SuccessMessage"] = "Claim finally approved and invoice generated.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to process final approval.";
            }

            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RejectClaim(int id, string comments)
        {
            var result = _claimService.ProcessApproval(id, UserRoles.Manager, false, comments);

            if (result)
            {
                TempData["SuccessMessage"] = "Claim has been rejected.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to process rejection.";
            }

            return RedirectToAction("Dashboard");
        }

        public IActionResult Reports()
        {
            var claims = _claimService.GetAllClaims();
            var approvedClaims = claims.Where(c => c.Status == ClaimStatus.Approved).ToList();
            var totalApprovedAmount = approvedClaims.Sum(c => c.TotalAmount);
            var averageClaimAmount = approvedClaims.Any() ? approvedClaims.Average(c => c.TotalAmount) : 0;

            ViewBag.TotalClaims = claims.Count;
            ViewBag.ApprovedClaims = approvedClaims.Count;
            ViewBag.TotalAmount = totalApprovedAmount;
            ViewBag.AverageAmount = averageClaimAmount;

            return View(claims);
        }

        public IActionResult GenerateMonthlyReport()
        {
            var claims = _claimService.GetAllClaims();
            var monthlyData = claims
                .GroupBy(c => new { c.SubmissionDate.Year, c.SubmissionDate.Month })
                .Select(g => new {
                    Period = $"{g.Key.Year}-{g.Key.Month:00}",
                    TotalClaims = g.Count(),
                    ApprovedClaims = g.Count(c => c.Status == ClaimStatus.Approved),
                    TotalAmount = g.Where(c => c.Status == ClaimStatus.Approved).Sum(c => c.TotalAmount)
                })
                .ToList();

            return Json(monthlyData);
        }
    }
}