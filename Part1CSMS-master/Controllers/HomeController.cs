using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Part1ex.Models;
using System.Collections.Generic;
using Part1ex.Data;
using Microsoft.EntityFrameworkCore;

namespace Part1ex.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        // ── Index / Login ────────────────────────────────────────────
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string Email, string Password)
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                TempData["LoginError"] = "Please enter email and password.";
                return RedirectToAction("Index");
            }

            var user = await _dbContext.Roles.FirstOrDefaultAsync(u => u.Email == Email && u.Password == Password);

            if (user != null)
            {
                HttpContext.Session.SetString("UserRole", user.Role);
                HttpContext.Session.SetString("UserName", user.Name);

                return user.Role switch
                {
                    "Lecturer" => RedirectToAction("Dashboard"),
                    "Program Coordinator" => RedirectToAction("CoordinatorDashboard"),
                    "Program Manager" => RedirectToAction("ManagerDashboard"),
                    _ => RedirectToAction("Dashboard")
                };
            }

            TempData["LoginError"] = "Invalid email or password.";
            return RedirectToAction("Index");
        }

        // ── Register ─────────────────────────────────────────────────
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Rol model)
        {
            if (!ModelState.IsValid)
            {
                TempData["RegisterError"] = "All fields are required.";
                return View(model);
            }

            if (await _dbContext.Roles.AnyAsync(r => r.Email == model.Email))
            {
                TempData["RegisterError"] = "Email is already registered.";
                return View(model);
            }

            await _dbContext.Roles.AddAsync(model);
            await _dbContext.SaveChangesAsync();

            TempData["SuccessMessage"] = "Registration successful. Please login.";
            return RedirectToAction("Index");
        }

        // ── Lecturer Dashboard ───────────────────────────────────────
        public IActionResult Dashboard()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Lecturer") return RedirectToAction("Index");

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View();
        }

        // ── Claims ───────────────────────────────────────────────────
        [HttpGet]
        public IActionResult Claims()
        {
            var model = new Calculations();

            if (TempData.ContainsKey("TotalAmount"))
                model.TotalAmount = decimal.Parse(TempData["TotalAmount"].ToString());

            if (TempData.ContainsKey("UploadMessage"))
                ViewBag.UploadMessage = TempData["UploadMessage"];

            if (TempData.ContainsKey("ClaimError"))
                ViewBag.ClaimError = TempData["ClaimError"];

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Claims(Calculations model, IFormFile? uploadFile)
        {
            if (model == null || model.HoursWorked <= 0 || model.HourlyRate <= 0)
            {
                TempData["ClaimError"] = "Please ensure all fields are valid and positive values are entered.";
                return View(new Calculations());
            }

            model.TotalAmount = model.HoursWorked * model.HourlyRate;
            model.ClaimDate = DateTime.Now;
            model.ClaimStatus = "Pending";
            model.DocumentsUploaded = uploadFile != null && uploadFile.Length > 0 ? uploadFile.FileName : null;
            model.Lecturer = HttpContext.Session.GetString("UserName") ?? "Unknown";

            ModelState.Clear();
            if (!TryValidateModel(model))
            {
                TempData["ClaimError"] = "Please ensure all fields are valid.";
                return View(model);
            }

            try
            {
                await _dbContext.Claims.AddAsync(model);
                await _dbContext.SaveChangesAsync();

                TempData["UploadMessage"] = model.DocumentsUploaded != null
                    ? $"File '{uploadFile!.FileName}' uploaded successfully."
                    : "No file uploaded.";

                TempData["TotalAmount"] = model.TotalAmount.ToString();
                return RedirectToAction("Claims");
            }
            catch (Exception ex)
            {
                TempData["ClaimError"] = $"Error saving claim: {ex.Message}";
                return View(model);
            }
        }

        // ── Claims Dashboard (Lecturer) ──────────────────────────────
        public async Task<IActionResult> Claims_Dashboard(string? status)
        {
            try
            {
                var lecturerName = HttpContext.Session.GetString("UserName");
                if (string.IsNullOrEmpty(lecturerName))
                {
                    TempData["ClaimError"] = "You must login first.";
                    return RedirectToAction("Index");
                }

                IQueryable<Calculations> query = _dbContext.Claims
                    .Where(c => c.Lecturer == lecturerName);

                if (!string.IsNullOrEmpty(status) && status != "All")
                    query = query.Where(c => c.ClaimStatus == status);

                var claims = await query.OrderByDescending(c => c.ClaimDate).ToListAsync();

                ViewBag.UserName = lecturerName;
                ViewBag.SelectedStatus = status ?? "All";

                return View(claims);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load claims");
                TempData["ClaimError"] = "Something went wrong, please try again.";
                return RedirectToAction("Dashboard");
            }
        }

        // ── Edit Claim ───────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> EditClaim(int id)
        {
            var claim = await _dbContext.Claims.FindAsync(id);
            if (claim == null)
            {
                TempData["ClaimError"] = "Claim not found.";
                return RedirectToAction("Claims_Dashboard");
            }

            if (claim.ClaimStatus != "Pending")
            {
                TempData["ClaimError"] = "Only pending claims can be edited.";
                return RedirectToAction("Claims_Dashboard");
            }

            return View(claim);
        }

        [HttpPost]
        public async Task<IActionResult> EditClaimAjax(int id, decimal hoursWorked, decimal hourlyRate, IFormFile? newDocument)
        {
            var claim = await _dbContext.Claims.FindAsync(id);
            if (claim == null)
                return Json(new { success = false, message = "Claim not found." });

            if (claim.ClaimStatus != "Pending")
                return Json(new { success = false, message = "Only pending claims can be edited." });

            claim.HoursWorked = hoursWorked;
            claim.HourlyRate = hourlyRate;
            claim.TotalAmount = hoursWorked * hourlyRate;
            claim.ClaimDate = DateTime.Now;

            if (newDocument != null && newDocument.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                var filePath = Path.Combine(uploadsFolder, newDocument.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                    await newDocument.CopyToAsync(stream);

                claim.DocumentsUploaded = "/uploads/" + newDocument.FileName;
            }

            await _dbContext.SaveChangesAsync();
            return Json(new { success = true, message = $"Claim #{claim.claimid} updated successfully." });
        }

        // ── Delete Claim ─────────────────────────────────────────────
        public class DeleteClaimRequest
        {
            public int Id { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteClaim([FromBody] DeleteClaimRequest request)
        {
            var claim = await _dbContext.Claims.FindAsync(request.Id);
            if (claim == null)
                return Json(new { success = false, message = "Claim not found." });

            if (claim.ClaimStatus != "Pending")
                return Json(new { success = false, message = "Only pending claims can be deleted." });

            _dbContext.Claims.Remove(claim);
            await _dbContext.SaveChangesAsync();
            return Json(new { success = true, message = $"Claim #{request.Id} deleted successfully." });
        }

        // ── Coordinator Dashboard ────────────────────────────────────
        // Shows the welcome page only — does NOT load claims here
        public IActionResult CoordinatorDashboard()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Program Coordinator") return RedirectToAction("Index");

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View();
        }

        // ── View Claims (Coordinator) ────────────────────────────────
        // Loads all claims with optional status + lecturer filters
        public async Task<IActionResult> ViewClaims(string? status, string? lecturer)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Program Coordinator") return RedirectToAction("Index");

            IQueryable<Calculations> query = _dbContext.Claims;

            if (!string.IsNullOrEmpty(status) && status != "All")
                query = query.Where(c => c.ClaimStatus == status);

            if (!string.IsNullOrEmpty(lecturer) && lecturer != "All")
                query = query.Where(c => c.Lecturer == lecturer);

            var claims = await query.OrderByDescending(c => c.ClaimDate).ToListAsync();

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.SelectedStatus = status ?? "All";
            ViewBag.SelectedLecturer = lecturer ?? "All";
            ViewBag.AllLecturers = await _dbContext.Claims
                .Select(c => c.Lecturer)
                .Distinct()
                .ToListAsync();

            return View(claims);
        }

        // ── Manager Dashboard ────────────────────────────────────────
        public async Task<IActionResult> ManagerDashboard()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Program Manager") return RedirectToAction("Index");

            ViewBag.UserName = HttpContext.Session.GetString("UserName");

            var claims = await _dbContext.Claims
                .Where(c => c.ClaimStatus == "Verified"
                         || c.ClaimStatus == "Approved"
                         || c.ClaimStatus == "Denied")
                .Select(c => new Calculations
                {
                    claimid = c.claimid,
                    Lecturer = c.Lecturer ?? "Unknown",
                    VerifiedBy = c.VerifiedBy ?? "-",
                    HoursWorked = c.HoursWorked,
                    HourlyRate = c.HourlyRate,
                    TotalAmount = c.TotalAmount,
                    DocumentsUploaded = c.DocumentsUploaded ?? "-",
                    ClaimDate = c.ClaimDate,
                    ClaimStatus = c.ClaimStatus
                })
                .ToListAsync();

            return View(claims);
        }

        // ── Approve / Reject (Coordinator) ───────────────────────────
        [HttpPost]
        public async Task<IActionResult> ApproveClaim(int claimid)
        {
            try
            {
                var role = HttpContext.Session.GetString("UserRole");
                if (role != "Program Coordinator")
                    return Json(new { success = false, message = "Unauthorized." });

                var coordinatorName = HttpContext.Session.GetString("UserName");
                if (string.IsNullOrEmpty(coordinatorName))
                    return Json(new { success = false, message = "Coordinator not found in session." });

                var claim = await _dbContext.Claims.FindAsync(claimid);
                if (claim == null)
                    return Json(new { success = false, message = "Claim not found." });

                if (claim.ClaimStatus != "Pending")
                    return Json(new { success = false, message = "Only pending claims can be verified." });

                claim.ClaimStatus = "Verified";
                claim.VerifiedBy = coordinatorName;
                await _dbContext.SaveChangesAsync();

                return Json(new { success = true, message = $"Claim #{claim.claimid} has been verified." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Server error: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> RejectClaim(int claimid)
        {
            try
            {
                var role = HttpContext.Session.GetString("UserRole");
                if (role != "Program Coordinator")
                    return Json(new { success = false, message = "Unauthorized." });

                var coordinatorName = HttpContext.Session.GetString("UserName") ?? "Unknown Coordinator";

                var claim = await _dbContext.Claims.FindAsync(claimid);
                if (claim == null)
                    return Json(new { success = false, message = "Claim not found." });

                if (claim.ClaimStatus != "Pending")
                    return Json(new { success = false, message = "Only pending claims can be denied." });

                claim.ClaimStatus = "Denied";
                claim.DeniedBy = coordinatorName;
                await _dbContext.SaveChangesAsync();

                return Json(new { success = true, message = $"Claim #{claim.claimid} has been denied." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ── Approve / Reject (Manager) ───────────────────────────────
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> ApproveClaimManager(int claimid)
        {
            try
            {
                var role = HttpContext.Session.GetString("UserRole");
                _logger.LogInformation($"ApproveClaimManager called. Role={role}, claimid={claimid}");

                if (role != "Program Manager")
                    return Json(new { success = false, message = "Unauthorized." });

                var claim = await _dbContext.Claims.FindAsync(claimid);
                if (claim == null)
                    return Json(new { success = false, message = "Claim not found." });

                if (claim.ClaimStatus != "Verified")
                    return Json(new { success = false, message = "Claim is not verified." });

                claim.ClaimStatus = "Approved";
                await _dbContext.SaveChangesAsync();

                return Json(new { success = true, message = $"Claim #{claim.claimid} approved." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Server error: {ex.Message}" });
            }
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> RejectClaimManager(int claimid)
        {
            try
            {
                var role = HttpContext.Session.GetString("UserRole");
                if (role != "Program Manager")
                    return Json(new { success = false, message = "Unauthorized." });

                var claim = await _dbContext.Claims.FindAsync(claimid);
                if (claim == null)
                    return Json(new { success = false, message = "Claim not found." });

                if (claim.ClaimStatus != "Verified")
                    return Json(new { success = false, message = "Claim is not verified." });

                claim.ClaimStatus = "Denied";
                await _dbContext.SaveChangesAsync();

                return Json(new { success = true, message = $"Claim #{claim.claimid} denied successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Server error: {ex.Message}" });
            }
        }

        // ── Upload Document ──────────────────────────────────────────
        public IActionResult UploadDocument(IFormFile uploadFile)
        {
            TempData["UploadMessage"] = uploadFile != null && uploadFile.Length > 0
                ? $"File '{uploadFile.FileName}' uploaded successfully."
                : "No file selected.";

            return RedirectToAction("Claims");
        }

        // ── Logout ───────────────────────────────────────────────────
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        // ── Privacy / Error ──────────────────────────────────────────
        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
