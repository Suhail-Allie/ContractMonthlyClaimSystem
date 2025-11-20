using Microsoft.AspNetCore.Mvc;
using ContractMonthlyClaimSystem.Models;
using ContractMonthlyClaimSystem.Services;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class LecturerController : Controller
    {
        private readonly FileUploadService _fileUploadService;
        private readonly ClaimService _claimService;
        private readonly IWebHostEnvironment _environment;

        public LecturerController(IWebHostEnvironment environment, ClaimService claimService)
        {
            _environment = environment;
            _fileUploadService = new FileUploadService(environment);
            _claimService = claimService;
        }

        public IActionResult SubmitClaim()
        {
            var model = new Claim();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitClaim(Claim claim, IFormFile supportingFile)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Always set status to Pending
                    claim.Status = ContractMonthlyClaimSystem.Models.ClaimStatus.Pending;

                    // Handle file upload
                    if (supportingFile != null && supportingFile.Length > 0)
                    {
                        var storedFileName = await _fileUploadService.SaveUploadedFile(supportingFile, claim.Id);
                        claim.DocumentFileName = storedFileName;
                        claim.OriginalFileName = supportingFile.FileName;
                    }

                    // Save claim using service
                    _claimService.AddClaim(claim);

                    TempData["SuccessMessage"] = $"Claim submitted successfully for {claim.LecturerName}! Status: {claim.Status}";
                    return RedirectToAction("ClaimStatus");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error: {ex.Message}");
                }
            }

            return View(claim);
        }

        public IActionResult ClaimStatus()
        {
            var claims = _claimService.GetAllClaims();
            return View(claims);
        }

        [HttpPost]
        public IActionResult UpdateClaimStatus(int id, ClaimStatus newStatus)
        {
            var currentUser = "Lecturer"; // Would come from authentication
            _claimService.UpdateClaimStatus(id, newStatus, currentUser);

            TempData["SuccessMessage"] = $"Claim status updated to {newStatus}";
            return RedirectToAction("ClaimStatus");
        }

        public IActionResult ClaimDetails(int id)
        {
            var claim = _claimService.GetClaimById(id);
            if (claim == null)
            {
                return NotFound();
            }
            return View(claim);
        }

        public IActionResult DownloadDocument(int id)
        {
            var claim = _claimService.GetClaimById(id);
            if (claim == null || string.IsNullOrEmpty(claim.DocumentFileName))
            {
                return NotFound();
            }

            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads");
            var filePath = Path.Combine(uploadsPath, claim.DocumentFileName);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }

            var fileExtension = Path.GetExtension(claim.DocumentFileName).ToLowerInvariant();
            var contentType = fileExtension switch
            {
                ".pdf" => "application/pdf",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".jpg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            var downloadFileName = claim.OriginalFileName ?? claim.DocumentFileName;
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, contentType, downloadFileName);
        }

        // API endpoint for auto-calculation
        [HttpGet]
        public JsonResult CalculateTotal(double hours, decimal rate)
        {
            var total = (decimal)hours * rate;
            var isValid = hours <= 160 && rate <= 500;
            var message = isValid ? "Valid" : "Hours or rate exceed limits";

            return Json(new
            {
                total = total.ToString("C2"),
                isValid = isValid,
                message = message
            });
        }
    }
}