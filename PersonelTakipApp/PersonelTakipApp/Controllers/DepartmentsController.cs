using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonelTakipApp.Data;
using PersonelTakipApp.Models;

namespace PersonelTakipApp.Controllers
{
    [Authorize(Roles = "Yonetici")]
    public class DepartmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        }

        public async Task<IActionResult> Index()
        {
            var departments = await _context.Departments
                .Include(d => d.Employees)
                .ToListAsync();

            return View(departments);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department department)
        {
            ModelState.Remove("Employees");

            if (!ModelState.IsValid)
            {
                return View(department);
            }

            department.CreatedAt = DateTime.UtcNow;
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog
            {
                ActorUserId = GetCurrentUserId(),
                ActionType = "Create",
                TargetEntity = "Department",
                TargetRecordId = department.Id.ToString(),
                Summary = $"{department.Name} departmanı oluşturuldu.",
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();

            TempData["Success"] = "Departman başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var department = await _context.Departments.FindAsync(id);
            if (department == null) return NotFound();

            return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Department model)
        {
            if (id != model.Id) return NotFound();

            var department = await _context.Departments.FindAsync(id);
            if (department == null) return NotFound();

            ModelState.Remove("Employees");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            department.Name = model.Name;
            department.Description = model.Description;
            department.IsActive = model.IsActive;
            department.UpdatedAt = DateTime.UtcNow;

            _context.AuditLogs.Add(new AuditLog
            {
                ActorUserId = GetCurrentUserId(),
                ActionType = "Update",
                TargetEntity = "Department",
                TargetRecordId = department.Id.ToString(),
                Summary = $"{department.Name} departmanı güncellendi.",
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            TempData["Success"] = "Departman bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null) return NotFound();

            bool hasActiveEmployees = await _context.Employees
                .AnyAsync(e => e.DepartmentId == id && e.IsActive);

            if (hasActiveEmployees)
            {
                TempData["Error"] = $"'{department.Name}' departmanında aktif personel bulunduğu için silinemez. Önce personelleri başka departmana aktarın veya pasife alın.";
                return RedirectToAction(nameof(Index));
            }

            bool hasAnyEmployees = await _context.Employees
                .AnyAsync(e => e.DepartmentId == id);

            if (hasAnyEmployees)
            {
                TempData["Error"] = $"'{department.Name}' departmanına bağlı geçmiş (pasif) personel kayıtları bulunduğu için silinemez; bunun yerine Düzenle ekranından pasife alabilirsiniz.";
                return RedirectToAction(nameof(Index));
            }

            var departmentName = department.Name;
            var departmentId = department.Id.ToString();

            _context.Departments.Remove(department);

            _context.AuditLogs.Add(new AuditLog
            {
                ActorUserId = GetCurrentUserId(),
                ActionType = "Delete",
                TargetEntity = "Department",
                TargetRecordId = departmentId,
                Summary = $"{departmentName} departmanı silindi.",
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            TempData["Success"] = "Departman başarıyla silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}