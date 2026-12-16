using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonelTakipApp.Data;
using PersonelTakipApp.Models;

namespace PersonelTakipApp.Controllers
{
    [Authorize]
    public class LeaveRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public LeaveRequestsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task<ApplicationUser?> GetCurrentUserWithEmployeeAsync()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null) return null;

            return await _context.Users
                .Include(u => u.Employee)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<IActionResult> Index()
        {
            var currentUser = await GetCurrentUserWithEmployeeAsync();
            if (currentUser == null) return Challenge();

            var query = _context.LeaveRequests
                .Include(l => l.Employee)
                .ThenInclude(e => e!.Department)
                .AsQueryable();

            if (!User.IsInRole("Yonetici"))
            {
                if (currentUser.Employee == null)
                {
                    return View(new List<LeaveRequest>());
                }

                query = query.Where(l => l.EmployeeId == currentUser.Employee.Id);
            }

            var leaveRequests = await query
                .OrderBy(l => l.Status)
                .ThenByDescending(l => l.StartDate)
                .ToListAsync();

            return View(leaveRequests);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LeaveRequest model)
        {
            var currentUser = await GetCurrentUserWithEmployeeAsync();
            if (currentUser?.Employee == null)
            {
                ModelState.AddModelError(string.Empty, "Hesabınıza tanımlı bir personel kaydı bulunamadı.");
                return View(model);
            }

            if (model.EndDate < model.StartDate)
            {
                ModelState.AddModelError("EndDate", "Bitiş tarihi başlangıç tarihinden önce olamaz.");
            }

            ModelState.Remove("Employee");
            ModelState.Remove("ReviewedByUser");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.EmployeeId = currentUser.Employee.Id;
            model.Status = LeaveStatus.Pending;
            model.CreatedAt = DateTime.UtcNow;

            _context.LeaveRequests.Add(model);
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog
            {
                ActorUserId = currentUser.Id,
                ActionType = "Create",
                TargetEntity = "LeaveRequest",
                TargetRecordId = model.Id.ToString(),
                Summary = $"{currentUser.Employee.FirstName} {currentUser.Employee.LastName} yeni izin talebi oluşturdu.",
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "Yonetici")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            return await UpdateStatusAsync(id, LeaveStatus.Approved, "Approve", "onayladı");
        }

        [HttpPost]
        [Authorize(Roles = "Yonetici")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            return await UpdateStatusAsync(id, LeaveStatus.Rejected, "Reject", "reddetti");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var currentUser = await GetCurrentUserWithEmployeeAsync();
            var leaveRequest = await _context.LeaveRequests.FindAsync(id);

            if (leaveRequest == null) return NotFound();

            if (currentUser?.Employee == null || leaveRequest.EmployeeId != currentUser.Employee.Id || leaveRequest.Status != LeaveStatus.Pending)
            {
                return Forbid();
            }

            leaveRequest.Status = LeaveStatus.Cancelled;
            leaveRequest.UpdatedAt = DateTime.UtcNow;

            _context.AuditLogs.Add(new AuditLog
            {
                ActorUserId = currentUser.Id,
                ActionType = "Cancel",
                TargetEntity = "LeaveRequest",
                TargetRecordId = leaveRequest.Id.ToString(),
                Summary = $"#{leaveRequest.Id} numaralı izin talebi personel tarafından iptal edildi.",
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> UpdateStatusAsync(int id, LeaveStatus newStatus, string actionType, string actionText)
        {
            var currentUser = await GetCurrentUserWithEmployeeAsync();
            if (currentUser == null) return Challenge();

            var leaveRequest = await _context.LeaveRequests.FindAsync(id);
            if (leaveRequest == null) return NotFound();
            if (leaveRequest.Status != LeaveStatus.Pending) return BadRequest();

            leaveRequest.Status = newStatus;
            leaveRequest.ReviewedByUserId = currentUser.Id;
            leaveRequest.ReviewedAt = DateTime.UtcNow;
            leaveRequest.UpdatedAt = DateTime.UtcNow;

            _context.AuditLogs.Add(new AuditLog
            {
                ActorUserId = currentUser.Id,
                ActionType = actionType,
                TargetEntity = "LeaveRequest",
                TargetRecordId = leaveRequest.Id.ToString(),
                Summary = $"#{leaveRequest.Id} numaralı izin talebi yönetici tarafından {actionText}.",
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}