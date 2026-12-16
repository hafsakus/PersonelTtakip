using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PersonelTakipApp.Data;
using PersonelTakipApp.Models;

namespace PersonelTakipApp.Controllers
{
    [Authorize(Roles = "Yonetici")]
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees
                .Include(e => e.Department)
                .ToListAsync();
            return View(employees);
        }

        public IActionResult Create()
        {
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name");
            ViewBag.Users = new SelectList(_context.Users, "Id", "Email");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Add(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", employee.DepartmentId);
            ViewBag.Users = new SelectList(_context.Users, "Id", "Email", employee.UserId);
            return View(employee);
        }
        
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            ViewBag.Departments = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Departments, "Id", "Name", employee.DepartmentId);
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee model)
        {
            if (id != model.Id) return NotFound();

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            ModelState.Remove("UserId");
            ModelState.Remove("User");
            ModelState.Remove("ApplicationUser");
            ModelState.Remove("Department");
            ModelState.Remove("LeaveRequests");

            if (!ModelState.IsValid)
            {
                ViewBag.Departments = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Departments, "Id", "Name", model.DepartmentId);
                return View(model);
            }

            employee.FirstName = model.FirstName;
            employee.LastName = model.LastName;
            employee.CorporateEmail = model.CorporateEmail;
            employee.DepartmentId = model.DepartmentId;
            employee.HireDate = model.HireDate;
            employee.IsActive = model.IsActive;
            employee.UpdatedAt = DateTime.UtcNow;

            var actorUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
            _context.AuditLogs.Add(new AuditLog
            {
                ActorUserId = actorUserId,
                ActionType = "Update",
                TargetEntity = "Employee",
                TargetRecordId = employee.Id.ToString(),
                Summary = $"{employee.FirstName} {employee.LastName} personel bilgileri güncellendi.",
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            employee.IsActive = !employee.IsActive;
            employee.UpdatedAt = DateTime.UtcNow;

            var durumMetni = employee.IsActive ? "aktifleştirildi" : "pasife alındı";
            var actorUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

            _context.AuditLogs.Add(new AuditLog
            {
                ActorUserId = actorUserId,
                ActionType = employee.IsActive ? "Activate" : "Deactivate",
                TargetEntity = "Employee",
                TargetRecordId = employee.Id.ToString(),
                Summary = $"{employee.FirstName} {employee.LastName} personel kaydı {durumMetni}.",
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
