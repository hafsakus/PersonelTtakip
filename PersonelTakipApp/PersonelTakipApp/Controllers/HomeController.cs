using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonelTakipApp.Data;
using PersonelTakipApp.Models;

namespace PersonelTakipApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Yonetici"))
            {
                ViewBag.ActiveEmployees = await _context.Employees.CountAsync(e => e.IsActive);
                ViewBag.ActiveDepartments = await _context.Departments.CountAsync(d => d.IsActive);
                ViewBag.PendingLeaves = await _context.LeaveRequests.CountAsync(l => l.Status == LeaveStatus.Pending);

                ViewBag.RecentLeaves = await _context.LeaveRequests
                    .Include(l => l.Employee)
                    .ThenInclude(e => e!.Department)
                    .OrderByDescending(l => l.Id)
                    .Take(5)
                    .ToListAsync();

                ViewBag.RecentLogs = await _context.AuditLogs
                    .OrderByDescending(a => a.CreatedAt)
                    .Take(5)
                    .ToListAsync();
            }

            return View();
        }

        public IActionResult AccessDenied()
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