using HRMApp.Data;
using HRMApp.DTO;
using HRMApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRMApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DesignationController : ControllerBase
    {
        private readonly HRMDbContext _context;

        public DesignationController(HRMDbContext context)
        {
            _context = context;
        }

        // GET: api/Designation
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var designations = await _context.Designations
                .Include(d => d.Department)
                .Where(d => d.IsActive == true)
                .Select(d => new DesignationResponseDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    DepartmentId = d.DepartmentId,
                    DepartmentName = d.Department.Name,
                    IsActive = d.IsActive
                })
                .ToListAsync();

            return Ok(designations);
        }

        // GET: api/Designation/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var designation = await _context.Designations
                .Include(d => d.Department)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (designation == null)
                return NotFound("Designation not found!");

            return Ok(new DesignationResponseDto
            {
                Id = designation.Id,
                Name = designation.Name,
                DepartmentId = designation.DepartmentId,
                DepartmentName = designation.Department.Name,
                IsActive = designation.IsActive
            });
        }

        // GET: api/Designation/department/1
        [HttpGet("department/{deptId}")]
        public async Task<IActionResult> GetByDepartment(int deptId)
        {
            var designations = await _context.Designations
                .Include(d => d.Department)
                .Where(d => d.DepartmentId == deptId && d.IsActive == true)
                .Select(d => new DesignationResponseDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    DepartmentId = d.DepartmentId,
                    DepartmentName = d.Department.Name,
                    IsActive = d.IsActive
                })
                .ToListAsync();

            return Ok(designations);
        }

        // POST: api/Designation
        [HttpPost]
        [Authorize(Roles = "Admin,HR")]
        public async Task<IActionResult> Create(CreateDesignationDto dto)
        {
            var designation = new Designation
            {
                Name = dto.Name,
                DepartmentId = dto.DepartmentId,
                IsActive = true
            };

            _context.Designations.Add(designation);
            await _context.SaveChangesAsync();

            return Ok(new DesignationResponseDto
            {
                Id = designation.Id,
                Name = designation.Name,
                DepartmentId = designation.DepartmentId,
                IsActive = designation.IsActive
            });
        }

        // PUT: api/Designation/1
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,HR")]
        public async Task<IActionResult> Update(int id, CreateDesignationDto dto)
        {
            var designation = await _context.Designations
                .FirstOrDefaultAsync(d => d.Id == id);

            if (designation == null)
                return NotFound("Designation not found!");

            designation.Name = dto.Name;
            designation.DepartmentId = dto.DepartmentId;

            await _context.SaveChangesAsync();

            return Ok(new DesignationResponseDto
            {
                Id = designation.Id,
                Name = designation.Name,
                DepartmentId = designation.DepartmentId,
                IsActive = designation.IsActive
            });
        }

        // DELETE: api/Designation/1
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var designation = await _context.Designations
                .FirstOrDefaultAsync(d => d.Id == id);

            if (designation == null)
                return NotFound("Designation not found!");

            designation.IsActive = false;
            await _context.SaveChangesAsync();

            return Ok("Designation deleted!");
        }
    }
}