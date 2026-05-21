using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HRMApp.Data;
using Microsoft.AspNetCore.Authorization;

namespace HRMApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly HRMDbContext _context;

        public DashboardController(HRMDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            // Total employees
            var totalEmployees = await _context.Employees
                .Where(e => e.IsActive == true)
                .CountAsync();

            // Pending leaves
            var pendingLeaves = await _context.LeaveApplications
                .Where(l => l.Status.ToLower() == "pending")
                .CountAsync();

            // Department wise count
            var deptWise = await _context.Employees
                .Include(e => e.Department)
                .Where(e => e.IsActive == true)
                .GroupBy(e => e.Department.Name)
                .Select(g => new {
                    Department = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            // Leave status chart
            var leaveStatus = await _context.LeaveApplications
                .GroupBy(l => l.Status)
                .Select(g => new {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            return Ok(new
            {
                TotalEmployees = totalEmployees,
                PendingLeaves = pendingLeaves,
                DepartmentWise = deptWise,
                LeaveStatusChart = leaveStatus
            });
        }
    }
}