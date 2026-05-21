using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HRMApp.Data;
using HRMApp.Models;
using HRMApp.DTOs;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace HRMApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LeaveController : ControllerBase
    {
        private readonly HRMDbContext _context;

        public LeaveController(HRMDbContext context)
        {
            _context = context;
        }

        // GET: api/Leave — All leaves (Admin/HR/Manager)
        [HttpGet]
        [Authorize(Roles = "Admin,HR,Manager")]
        public async Task<IActionResult> GetAll()
        {
            var leaves = await _context.LeaveApplications
                .Include(l => l.Employee)
                .Include(l => l.LeaveType)
                .Select(l => new LeaveResponseDto
                {
                    Id = l.Id,
                    EmployeeId = l.EmployeeId,
                    EmployeeName = l.Employee.Name,
                    LeaveTypeId = l.LeaveTypeId,
                    LeaveTypeName = l.LeaveType.Name,
                    FromDate = l.FromDate,
                    ToDate = l.ToDate,
                    Days = l.Days,
                    Reason = l.Reason,
                    Status = l.Status,
                    CreatedAt = l.CreatedAt
                })
                .ToListAsync();

            return Ok(leaves);
        }

        // GET: api/Leave/my — Employee inte own leaves
        [HttpGet("my/{employeeId}")]
        public async Task<IActionResult> GetMyLeaves(int employeeId)
        {
            var leaves = await _context.LeaveApplications
                .Include(l => l.LeaveType)
                .Where(l => l.EmployeeId == employeeId)
                .Select(l => new LeaveResponseDto
                {
                    Id = l.Id,
                    EmployeeId = l.EmployeeId,
                    LeaveTypeId = l.LeaveTypeId,
                    LeaveTypeName = l.LeaveType.Name,
                    FromDate = l.FromDate,
                    ToDate = l.ToDate,
                    Days = l.Days,
                    Reason = l.Reason,
                    Status = l.Status,
                    CreatedAt = l.CreatedAt
                })
                .ToListAsync();

            return Ok(leaves);
        }

        // POST: api/Leave — Apply leave
        [HttpPost]
        public async Task<IActionResult> Apply(CreateLeaveApplicationDto dto)
        {
            // Days calculate cheyyunnu
            int days = (int)(dto.ToDate - dto.FromDate).TotalDays + 1;

            var leave = new LeaveApplication
            {
                EmployeeId = 1, 
                LeaveTypeId = dto.LeaveTypeId,
                FromDate = dto.FromDate,
                ToDate = dto.ToDate,
                Days = days,
                Reason = dto.Reason,
                Status = "Pending",
                CreatedAt = DateTime.Now
            };

            _context.LeaveApplications.Add(leave);
            await _context.SaveChangesAsync();

            return Ok(new LeaveResponseDto
            {
                Id = leave.Id,
                EmployeeId = leave.EmployeeId,
                LeaveTypeId = leave.LeaveTypeId,
                FromDate = leave.FromDate,
                ToDate = leave.ToDate,
                Days = leave.Days,
                Reason = leave.Reason,
                Status = leave.Status,
                CreatedAt = leave.CreatedAt
            });
        }

        [HttpPut("approve/{id}")]
        [Authorize(Roles = "Admin,HR,Manager")]
        public async Task<IActionResult> Approve(int id, ApproveLeaveDto dto)
        {
            var leave = await _context.LeaveApplications
                .FirstOrDefaultAsync(l => l.Id == id);

            if (leave == null)
                return NotFound("Leave not found!");

            // Approved annel — balance update cheyyunnu!
            if (dto.Status == "Approved")
            {
                var balance = await _context.LeaveBalances
                    .FirstOrDefaultAsync(b =>
                        b.EmployeeId == leave.EmployeeId &&
                        b.LeaveTypeId == leave.LeaveTypeId &&
                        b.Year == DateTime.Now.Year);

                if (balance == null)
                    return BadRequest("Leave balance not found!");

                // Balance enough undoo check cheyyunnu!
                if (balance.RemainingDays < leave.Days)
                    return BadRequest($"Insufficient leave balance! Available: {balance.RemainingDays} days");

                // Balance update cheyyunnu!
                balance.UsedDays += leave.Days;
                balance.RemainingDays -= leave.Days;
            }

            leave.Status = dto.Status;
            leave.ApprovedOn = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok("Leave " + dto.Status + " successfully!");
        }
    }
}