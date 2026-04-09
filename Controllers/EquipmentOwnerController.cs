// Controllers/EquipmentOwnerController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartAgri.Data;
using SmartAgri.Models;
using SmartAgri.ViewModels;

namespace SmartAgri.Controllers
{
    [Authorize(Roles = "EquipmentOwner")]
    public class EquipmentOwnerController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public EquipmentOwnerController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.UserName = user?.FullName;

            var myEquipment = await _db.Equipment.CountAsync(e => e.OwnerId == user!.Id);
            var pendingRequests = await _db.EquipmentRequests
                .Include(r => r.Equipment)
                .CountAsync(r => r.Equipment!.OwnerId == user!.Id && r.Status == RequestStatus.Pending);

            ViewBag.MyEquipmentCount = myEquipment;
            ViewBag.PendingRequests = pendingRequests;

            return View();
        }

        // ── Equipment CRUD ────────────────────────────────────────────────────

        public async Task<IActionResult> MyEquipment()
        {
            var user = await _userManager.GetUserAsync(User);
            var equipment = await _db.Equipment
                .Where(e => e.OwnerId == user!.Id)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();

            var vm = equipment.Select(e => new EquipmentListViewModel
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                Category = e.Category,
                Condition = e.Condition,
                AvailableFrom = e.AvailableFrom,
                AvailableTo = e.AvailableTo,
                IsAvailable = e.IsAvailable,
                ImageUrl = e.ImageUrl
            }).ToList();

            return View(vm);
        }

        [HttpGet]
        public IActionResult AddEquipment() => View(new EquipmentFormViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddEquipment(EquipmentFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            var equipment = new Equipment
            {
                OwnerId = user!.Id,
                Name = model.Name,
                Description = model.Description,
                Category = model.Category,
                Condition = model.Condition,
                AvailableFrom = model.AvailableFrom,
                AvailableTo = model.AvailableTo,
                IsAvailable = model.IsAvailable,
                ImageUrl = model.ImageUrl,
                CreatedAt = DateTime.UtcNow
            };

            _db.Equipment.Add(equipment);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Equipment '{equipment.Name}' added successfully!";
            return RedirectToAction("MyEquipment");
        }

        [HttpGet]
        public async Task<IActionResult> EditEquipment(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var equipment = await _db.Equipment.FirstOrDefaultAsync(e => e.Id == id && e.OwnerId == user!.Id);
            if (equipment == null) return NotFound();

            var vm = new EquipmentFormViewModel
            {
                Id = equipment.Id,
                Name = equipment.Name,
                Description = equipment.Description,
                Category = equipment.Category,
                Condition = equipment.Condition,
                AvailableFrom = equipment.AvailableFrom,
                AvailableTo = equipment.AvailableTo,
                IsAvailable = equipment.IsAvailable,
                ImageUrl = equipment.ImageUrl
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEquipment(EquipmentFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            var equipment = await _db.Equipment.FirstOrDefaultAsync(e => e.Id == model.Id && e.OwnerId == user!.Id);
            if (equipment == null) return NotFound();

            equipment.Name = model.Name;
            equipment.Description = model.Description;
            equipment.Category = model.Category;
            equipment.Condition = model.Condition;
            equipment.AvailableFrom = model.AvailableFrom;
            equipment.AvailableTo = model.AvailableTo;
            equipment.IsAvailable = model.IsAvailable;
            equipment.ImageUrl = model.ImageUrl;

            await _db.SaveChangesAsync();

            TempData["Success"] = "Equipment updated successfully!";
            return RedirectToAction("MyEquipment");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEquipment(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var equipment = await _db.Equipment.FirstOrDefaultAsync(e => e.Id == id && e.OwnerId == user!.Id);
            if (equipment == null) return NotFound();

            _db.Equipment.Remove(equipment);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Equipment deleted successfully.";
            return RedirectToAction("MyEquipment");
        }

        // ── Requests ──────────────────────────────────────────────────────────

        public async Task<IActionResult> IncomingRequests()
        {
            var user = await _userManager.GetUserAsync(User);
            var requests = await _db.EquipmentRequests
                .Include(r => r.Equipment)
                .Include(r => r.Farmer)
                .Where(r => r.Equipment!.OwnerId == user!.Id)
                .OrderByDescending(r => r.RequestedAt)
                .ToListAsync();

            var vm = requests.Select(r => new EquipmentRequestListViewModel
            {
                Id = r.Id,
                EquipmentName = r.Equipment?.Name ?? "N/A",
                FarmerName = r.Farmer?.FullName ?? "Unknown",
                FarmerLocation = r.Farmer?.Location ?? "",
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RespondRequest(int id, string action)
        {
            var user = await _userManager.GetUserAsync(User);
            var request = await _db.EquipmentRequests
                .Include(r => r.Equipment)
                .FirstOrDefaultAsync(r => r.Id == id && r.Equipment!.OwnerId == user!.Id);

            if (request == null) return NotFound();

            request.Status = action == "approve" ? RequestStatus.Approved : RequestStatus.Rejected;
            request.RespondedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Request has been {request.Status.ToString().ToLower()}.";
            return RedirectToAction("IncomingRequests");
        }

        public async Task<IActionResult> BookingHistory()
        {
            var user = await _userManager.GetUserAsync(User);
            var requests = await _db.EquipmentRequests
                .Include(r => r.Equipment)
                .Include(r => r.Farmer)
                .Where(r => r.Equipment!.OwnerId == user!.Id && r.Status != RequestStatus.Pending)
                .OrderByDescending(r => r.RespondedAt)
                .ToListAsync();

            var vm = requests.Select(r => new EquipmentRequestListViewModel
            {
                Id = r.Id,
                EquipmentName = r.Equipment?.Name ?? "N/A",
                FarmerName = r.Farmer?.FullName ?? "Unknown",
                FarmerLocation = r.Farmer?.Location ?? "",
                RequestedFrom = r.RequestedFrom,
                RequestedTo = r.RequestedTo,
                Purpose = r.Purpose,
                Status = r.Status,
                RequestedAt = r.RequestedAt,
                RespondedAt = r.RespondedAt
            }).ToList();

            return View(vm);
        }
    }
}
