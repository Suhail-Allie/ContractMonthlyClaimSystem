using Microsoft.AspNetCore.Mvc;
using ContractMonthlyClaimSystem.Models;
using ContractMonthlyClaimSystem.Services;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class CoordinatorController : Controller
    {
        private readonly ClaimService _claimService;

        public CoordinatorController(ClaimService claimService)
        {
            _claimService = claimService;
        }

        public IActionResult Dashboard()
        {
            var pendingClaims = _claimService.GetClaimsForApproval(UserRoles.Coordinator);
            return View(pendingClaims);
        }

        public IActionResult ReviewClaim(int id)
        {
            var claim = _claimService.GetClaimById(id);
            if (claim == null)
            {
                return NotFound();
            }

            // Automated validation check
            ViewBag.ValidationMessage = claim.ValidationMessage;
            ViewBag.IsValid = claim.ValidationMessage == "Valid";

            return View(claim);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApproveClaim(int id, string comments)
        {
            var result = _claimService.ProcessApproval(id, UserRoles.Coordinator, true, comments);

            if (result)
            {
                TempData["SuccessMessage"] = "Claim approved and forwarded to Manager for final approval.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to process approval.";
            }

            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RejectClaim(int id, string comments)
        {
            var result = _claimService.ProcessApproval(id, UserRoles.Coordinator, false, comments);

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

        public IActionResult ApprovalHistory()
        {
            var workflows = _claimService.GetWorkflows()
                .Where(w => w.CurrentApproverRole == UserRoles.Coordinator)
                .OrderByDescending(w => w.CreatedAt)
                .ToList();

            return View(workflows);
        }

        // API for automated validation
        [HttpGet]
        public JsonResult ValidateClaim(int id)
        {
            var claim = _claimService.GetClaimById(id);
            if (claim == null)
            {
                return Json(new { isValid = false, message = "Claim not found" });
            }

            var isValid = claim.ValidationMessage == "Valid";
            return Json(new
            {
                isValid = isValid,
                message = claim.ValidationMessage,
                hours = claim.HoursWorked,
                rate = claim.HourlyRate,
                total = claim.TotalAmount
            });
        }
    }
}