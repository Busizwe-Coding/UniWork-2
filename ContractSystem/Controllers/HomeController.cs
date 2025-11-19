using System.Diagnostics;
using System.Security.Claims;
using ContractSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace ContractSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly ClaimsDBContext _dbContext;

        public HomeController(ILogger<HomeController> logger, ClaimsDBContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Lecturer_Dashboard()
        {
            var allClaims = _dbContext.Claims.ToList();
            return View(allClaims);
        }

        public IActionResult Manager_Dashboard()
        {
            var claims = _dbContext.Claims.ToList();
            return View(claims);
        }
 
        public IActionResult NewClaim(Claims model)
        {
            return View();
        }
        public IActionResult deleteClaim(int ID)
        {
            var claimInDB = _dbContext.Claims.SingleOrDefault(claim=>claim.LecturerID == ID);
            _dbContext.Claims.Remove(claimInDB);
            _dbContext.SaveChanges();

            return RedirectToAction("Lecturer_Dashboard");
        }

        [HttpPost] 
        [ValidateAntiForgeryToken]
        public IActionResult NewClaimForm(Claims model)
        {
            if (!ModelState.IsValid)
            {
                return View("NewClaim", model);
            }

            model.TotalAmount = model.HoursWorked * model.HourlyRate;

            model.Status = "Pending";
            model.SubmissionDate = DateTime.Now;

            // Add files to DB
            if (model.ClaimFile != null && model.ClaimFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = $"{model.LecturerID}_{Path.GetFileName(model.ClaimFile.FileName)}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    model.ClaimFile.CopyTo(stream);
                }

                model.AttachFile = $"uploads/{uniqueFileName}";
            }
            //Create a record
            _dbContext.Claims.Add(model);
            _dbContext.SaveChanges();

            return RedirectToAction("Lecturer_Dashboard");
        }

        public IActionResult ManageClaim(int id)
        {
            var claim = _dbContext.Claims.FirstOrDefault(c => c.LecturerID == id);
            if (claim == null)
                return NotFound();

            return View(claim);
        }

        public IActionResult ApproveClaim(int id)
        {
            var claim = _dbContext.Claims.FirstOrDefault(c => c.LecturerID == id);
            if (claim == null)
                return NotFound();

            claim.Status = "Approved";
            _dbContext.SaveChanges();

            return RedirectToAction("Manager_Dashboard");
        }

        public IActionResult RejectClaim(int id)
        {
            var claim = _dbContext.Claims.FirstOrDefault(c => c.LecturerID == id);
            if (claim == null)
                return NotFound();

            claim.Status = "Rejected";
            _dbContext.SaveChanges();

            return RedirectToAction("Manager_Dashboard");
        }

        public IActionResult Claim_Tracking(int id)
        {
            var claims = _dbContext.Claims.ToList();
            return View(claims);
        }

        public IActionResult Invoices_Dashboard()
        {
            var approvedClaims = _dbContext.Claims
                .Where(c => c.Status == "Approved")
                .ToList();
            return View(approvedClaims);
        }

        public IActionResult GenerateInvoiceReport()
        {
            var approvedClaims = _dbContext.Claims
                .Where(c => c.Status == "Approved")
                .ToList();

            return View("InvoiceReport", approvedClaims);
        }

        public IActionResult DownloadInvoicesPDF()
        {
            var approvedClaims = _dbContext.Claims
                .Where(c => c.Status == "Approved")
                .ToList();

            // Simple PDF generation using built-in features
            return View("InvoicePDF", approvedClaims);
        }

        [HttpGet]
        public IActionResult EditContact(int id)
        {
            var claim = _dbContext.Claims.FirstOrDefault(c => c.LecturerID == id);
            if (claim == null)
                return NotFound();

            var viewModel = new EditContactViewModel
            {
                LecturerID = claim.LecturerID,
                Email = claim.Email,
                Phone = claim.Phone
            };

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditContact(EditContactViewModel model)
        {
            if (ModelState.IsValid)
            {
                var claim = _dbContext.Claims.FirstOrDefault(c => c.LecturerID == model.LecturerID);
                if (claim != null)
                {
                    claim.Email = model.Email;
                    claim.Phone = model.Phone;
                    _dbContext.SaveChanges();
                    TempData["SuccessMessage"] = "Contact details updated successfully!";
                    return RedirectToAction("GenerateInvoiceReport");
                }
            }
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        //new stuff
    }
}
