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
            return View();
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
        public IActionResult NewClaimForm(Claims model)
        {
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

        public IActionResult ManageClaim()
        {
            return View();
        }

        public IActionResult Claim_Tracking()
        {
            return View();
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
    }
}
