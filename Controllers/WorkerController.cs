// Controllers/WorkerController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartAgri.Data;
using SmartAgri.Models;
using SmartAgri.ViewModels;

namespace SmartAgri.Controllers
{
    [Authorize(Roles = "Worker")]
    public class WorkerController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public WorkerController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.UserName = user?.FullName;

            var profile = await _db.WorkerProfiles.FirstOrDefaultAsync(w => w.WorkerId == user!.Id);
            ViewBag.HasProfile = profile != null;

            if (profile != null)
            {
                var pending = await _db.WorkerRequests.CountAsync(r => r.WorkerProfileId == profile.Id && r.Status == RequestStatus.Pending);
                ViewBag.PendingRequests = pending;
                var total = await _db.WorkerRequests.CountAsync(r => r.WorkerProfileId == profile.Id);
                ViewBag.TotalRequests = total;
            }

            return View();
        }

        // ── Profile ───────────────────────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> ManageProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            var profile = await _db.WorkerProfiles.FirstOrDefaultAsync(w => w.WorkerId == user!.Id);

            if (profile == null)
                return View(new WorkerProfileFormViewModel());

            var vm = new WorkerProfileFormViewModel
            {
                Id = profile.Id,
                Skills = profile.Skills,
                Experience = profile.Experience,
                DailyRate = profile.DailyRate,
                AvailableFrom = profile.AvailableFrom,
                AvailableTo = profile.AvailableTo,
                IsAvailable = profile.IsAvailable
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageProfile(WorkerProfileFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            var profile = await _db.WorkerProfiles.FirstOrDefaultAsync(w => w.WorkerId == user!.Id);

            if (profile == null)
            {
                profile = new WorkerProfile
                {
                    WorkerId = user!.Id,
                    Skills = model.Skills,
                    Experience = model.Experience,
                    DailyRate = model.DailyRate,
                    AvailableFrom = model.AvailableFrom,
                    AvailableTo = model.AvailableTo,
                    IsAvailable = model.IsAvailable
                };
                _db.WorkerProfiles.Add(profile);
                TempData["Success"] = "Profile created successfully!";
            }
            else
            {
                profile.Skills = model.Skills;
                profile.Experience = model.Experience;
                profile.DailyRate = model.DailyRate;
                profile.AvailableFrom = model.AvailableFrom;
                profile.AvailableTo = model.AvailableTo;
                profile.IsAvailable = model.IsAvailable;
                TempData["Success"] = "Profile updated successfully!";
            }

            await _db.SaveChangesAsync();
            return RedirectToAction("Dashboard");
        }

        // ── Requests ──────────────────────────────────────────────────────────

        public async Task<IActionResult> IncomingRequests()
        {
            var user = await _userManager.GetUserAsync(User);
            var profile = await _db.WorkerProfiles.FirstOrDefaultAsync(w => w.WorkerId == user!.Id);
            if (profile == null)
            {
                TempData["Error"] = "Please create your profile first.";
                return RedirectToAction("ManageProfile");
            }

            var requests = await _db.WorkerRequests
                .Include(r => r.Farmer)
                .Where(r => r.WorkerProfileId == profile.Id)
                .OrderByDescending(r => r.RequestedAt)
                .ToListAsync();

            var vm = requests.Select(r => new WorkerRequestListViewModel
            {
                Id = r.Id,
                FarmerName = r.Farmer?.FullName ?? "Unknown",
                FarmerLocation = r.Farmer?.Location ?? "",
                WorkStartDate = r.WorkStartDate,
                WorkEndDate = r.WorkEndDate,
                TaskDescription = r.TaskDescription,
                Status = r.Status,
                RequestedAt = r.RequestedAt,
                RespondedAt = r.RespondedAt
            }).ToList();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RespondRequest(int id, string action)
        {
            var user = await _userManager.GetUserAsync(User);
            var profile = await _db.WorkerProfiles.FirstOrDefaultAsync(w => w.WorkerId == user!.Id);
            if (profile == null) return NotFound();

            var request = await _db.WorkerRequests
                .FirstOrDefaultAsync(r => r.Id == id && r.WorkerProfileId == profile.Id);

            if (request == null) return NotFound();

            request.Status = action == "approve" ? RequestStatus.Approved : RequestStatus.Rejected;
            request.RespondedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Request has been {request.Status.ToString().ToLower()}.";
            return RedirectToAction("IncomingRequests");
        }

        public async Task<IActionResult> WorkHistory()
        {
            var user = await _userManager.GetUserAsync(User);
            var profile = await _db.WorkerProfiles.FirstOrDefaultAsync(w => w.WorkerId == user!.Id);
            if (profile == null)
            {
                TempData["Error"] = "Please create your profile first.";
                return RedirectToAction("ManageProfile");
            }

            var requests = await _db.WorkerRequests
                .Include(r => r.Farmer)
                .Where(r => r.WorkerProfileId == profile.Id && r.Status != RequestStatus.Pending)
                .OrderByDescending(r => r.RespondedAt)
                .ToListAsync();

            var vm = requests.Select(r => new WorkerRequestListViewModel
            {
                Id = r.Id,
                FarmerName = r.Farmer?.FullName ?? "Unknown",
                FarmerLocation = r.Farmer?.Location ?? "",
                WorkStartDate = r.WorkStartDate,
                WorkEndDate = r.WorkEndDate,
                TaskDescription = r.TaskDescription,
                Status = r.Status,
                RequestedAt = r.RequestedAt,
                RespondedAt = r.RespondedAt
            }).ToList();

            return View(vm);
        }
    }
}
