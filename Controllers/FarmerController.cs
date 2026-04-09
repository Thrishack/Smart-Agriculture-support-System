// Controllers/FarmerController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartAgri.Data;
using SmartAgri.Models;
using SmartAgri.ViewModels;

namespace SmartAgri.Controllers
{
    [Authorize(Roles = "Farmer")]
    public class FarmerController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public FarmerController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.UserName = user?.FullName;

            var equipmentCount = await _db.Equipment.CountAsync(e => e.IsAvailable);
            var workerCount = await _db.WorkerProfiles.CountAsync(w => w.IsAvailable);
            var myEquipmentRequests = await _db.EquipmentRequests.CountAsync(r => r.FarmerId == user!.Id);
            var myWorkerRequests = await _db.WorkerRequests.CountAsync(r => r.FarmerId == user!.Id);

            ViewBag.EquipmentCount = equipmentCount;
            ViewBag.WorkerCount = workerCount;
            ViewBag.MyEquipmentRequests = myEquipmentRequests;
            ViewBag.MyWorkerRequests = myWorkerRequests;

            return View();
        }

        // ── Equipment Browse ──────────────────────────────────────────────────

        public async Task<IActionResult> BrowseEquipment(string? search, string? category)
        {
            var query = _db.Equipment
                .Include(e => e.Owner)
                .Where(e => e.IsAvailable)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(e => e.Name.Contains(search) || e.Description.Contains(search));

            if (!string.IsNullOrWhiteSpace(category) && Enum.TryParse<EquipmentCategory>(category, out var cat))
                query = query.Where(e => e.Category == cat);

            var list = await query.OrderByDescending(e => e.CreatedAt).ToListAsync();

            var vm = list.Select(e => new EquipmentListViewModel
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                Category = e.Category,
                Condition = e.Condition,
                AvailableFrom = e.AvailableFrom,
                AvailableTo = e.AvailableTo,
                IsAvailable = e.IsAvailable,
                ImageUrl = e.ImageUrl,
                OwnerName = e.Owner?.FullName ?? "Unknown",
                OwnerLocation = e.Owner?.Location ?? "",
                OwnerId = e.OwnerId
            }).ToList();

            ViewBag.Search = search;
            ViewBag.Category = category;
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> RequestEquipment(int id)
        {
            var equipment = await _db.Equipment.FindAsync(id);
            if (equipment == null) return NotFound();

            var vm = new EquipmentRequestFormViewModel
            {
                EquipmentId = equipment.Id,
                EquipmentName = equipment.Name,
                RequestedFrom = DateTime.Today,
                RequestedTo = DateTime.Today.AddDays(7)
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestEquipment(EquipmentRequestFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            var request = new EquipmentRequest
            {
                FarmerId = user!.Id,
                EquipmentId = model.EquipmentId,
                RequestedFrom = model.RequestedFrom,
                RequestedTo = model.RequestedTo,
                Purpose = model.Purpose,
                Status = RequestStatus.Pending,
                RequestedAt = DateTime.UtcNow
            };

            _db.EquipmentRequests.Add(request);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Equipment request sent successfully!";
            return RedirectToAction("MyEquipmentRequests");
        }

        public async Task<IActionResult> MyEquipmentRequests()
        {
            var user = await _userManager.GetUserAsync(User);
            var requests = await _db.EquipmentRequests
                .Include(r => r.Equipment)
                .Where(r => r.FarmerId == user!.Id)
                .OrderByDescending(r => r.RequestedAt)
                .ToListAsync();

            var vm = requests.Select(r => new EquipmentRequestListViewModel
            {
                Id = r.Id,
                EquipmentName = r.Equipment?.Name ?? "N/A",
                RequestedFrom = r.RequestedFrom,
                RequestedTo = r.RequestedTo,
                Purpose = r.Purpose,
                Status = r.Status,
                RequestedAt = r.RequestedAt,
                RespondedAt = r.RespondedAt,
                EquipmentId = r.EquipmentId
            }).ToList();

            return View(vm);
        }

        // ── Worker Browse ─────────────────────────────────────────────────────

        public async Task<IActionResult> BrowseWorkers(string? search)
        {
            var query = _db.WorkerProfiles
                .Include(w => w.Worker)
                .Where(w => w.IsAvailable)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(w => w.Skills.Contains(search) || w.Worker!.Location.Contains(search));

            var list = await query.OrderByDescending(w => w.Id).ToListAsync();

            var vm = list.Select(w => new WorkerListViewModel
            {
                ProfileId = w.Id,
                WorkerId = w.WorkerId,
                WorkerName = w.Worker?.FullName ?? "Unknown",
                WorkerLocation = w.Worker?.Location ?? "",
                Skills = w.Skills,
                Experience = w.Experience,
                DailyRate = w.DailyRate,
                AvailableFrom = w.AvailableFrom,
                AvailableTo = w.AvailableTo,
                IsAvailable = w.IsAvailable
            }).ToList();

            ViewBag.Search = search;
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> RequestWorker(int id)
        {
            var profile = await _db.WorkerProfiles.Include(w => w.Worker).FirstOrDefaultAsync(w => w.Id == id);
            if (profile == null) return NotFound();

            var vm = new WorkerRequestFormViewModel
            {
                WorkerProfileId = profile.Id,
                WorkerName = profile.Worker?.FullName ?? "Unknown",
                WorkStartDate = DateTime.Today,
                WorkEndDate = DateTime.Today.AddDays(7)
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestWorker(WorkerRequestFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            var request = new WorkerRequest
            {
                FarmerId = user!.Id,
                WorkerProfileId = model.WorkerProfileId,
                WorkStartDate = model.WorkStartDate,
                WorkEndDate = model.WorkEndDate,
                TaskDescription = model.TaskDescription,
                Status = RequestStatus.Pending,
                RequestedAt = DateTime.UtcNow
            };

            _db.WorkerRequests.Add(request);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Worker hire request sent successfully!";
            return RedirectToAction("MyWorkerRequests");
        }

        public async Task<IActionResult> MyWorkerRequests()
        {
            var user = await _userManager.GetUserAsync(User);
            var requests = await _db.WorkerRequests
                .Include(r => r.WorkerProfile).ThenInclude(wp => wp!.Worker)
                .Where(r => r.FarmerId == user!.Id)
                .OrderByDescending(r => r.RequestedAt)
                .ToListAsync();

            var vm = requests.Select(r => new WorkerRequestListViewModel
            {
                Id = r.Id,
                WorkerName = r.WorkerProfile?.Worker?.FullName ?? "N/A",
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
