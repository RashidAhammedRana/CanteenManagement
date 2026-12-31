using CMS.Data;
using CMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CMS.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductController> _logger;

        public EmployeeController(ApplicationDbContext context, ILogger<ProductController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ============================================
        // LOAD Departments
        // ============================================

        private async Task LoadDropdowns()
        {
            ViewBag.Departments = new SelectList(
                await _context.TblDepartments
                    .Where(x => x.IsActive == true)
                    .OrderBy(x => x.Name)
                    .ToListAsync(),
                "Id",
                "Name"
            );
        }
        public IActionResult Index()
        {
            return View();
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> EmployeeList(int page = 1,string searchString = "")
        {
            int pageSize = 15;

            // USER ID
            var userId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier
            )?.Value;

            // MENU ID
            var menuId = await _context.TblMenu
                .Where(x => x.MenuName == "Employee")
                .Select(x => x.MenuId)
                .FirstOrDefaultAsync();

            // USER PERMISSIONS
            var userPermissions = await (
                from up in _context.TblUserPermission
                join pa in _context.TblPermissionAction
                    on up.ActionId equals pa.ActionId
                where up.UserId == userId
                      && up.MenuId == menuId
                      && up.IsAllowed
                select pa.ActionName
            ).ToListAsync();

            ViewBag.CanView = userPermissions.Contains("View");
            ViewBag.CanCreate = userPermissions.Contains("Create");
            ViewBag.CanEdit = userPermissions.Contains("Edit");
            ViewBag.CanDelete = userPermissions.Contains("Delete");

            // EMPLOYEE QUERY
            var query = _context.TblEmployees
                .Include(x=>x.Department).AsQueryable();

            // SEARCH
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                query = query.Where(x =>
                    (x.EmployeeCode ?? "").Contains(searchString) ||
                    (x.FullName ?? "").Contains(searchString) ||
                    (x.Department != null && (x.Department.Name ?? "").Contains(searchString)) ||
                    (x.Designation ?? "").Contains(searchString)
                );
            }

            // TOTAL RECORDS
            var totalRecords = await query.CountAsync();

            // PAGINATION
            int totalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize
            );

            if (page < 1)
                page = 1;

            if (totalPages > 0 && page > totalPages)
                page = totalPages;

            // GET DATA
            var data = await query
                .OrderBy(x => x.FullName)
                .ThenBy(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchString = searchString;
            ViewBag.TotalEmployees = totalRecords;

            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();

            return View();
        }


        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TblEmployee employee)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(employee);
            }

            employee.CreatedAt = DateTime.UtcNow;

            _context.TblEmployees.Add(employee);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Employee created successfully!";

            return RedirectToAction(nameof(EmployeeList));
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _context.TblEmployees
                .FirstOrDefaultAsync(x => x.Id == id);

            if (employee == null)
            {
                return NotFound();
            }

            await LoadDropdowns();

            return View(employee);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TblEmployee employee)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(employee);
            }

            var existingEmployee = await _context.TblEmployees
                .FirstOrDefaultAsync(x => x.Id == employee.Id);

            if (existingEmployee == null)
            {
                return NotFound();
            }

            // UPDATE FIELDS
            existingEmployee.EmployeeCode = employee.EmployeeCode;
            existingEmployee.FullName = employee.FullName;
            existingEmployee.DepartmentId = employee.DepartmentId;
            existingEmployee.Designation = employee.Designation;
            existingEmployee.Phone = employee.Phone;
            existingEmployee.IsActive = employee.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Employee updated successfully!";

            return RedirectToAction(nameof(EmployeeList));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.TblEmployees.FindAsync(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var data = await _context.TblEmployees
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data == null)
            {
                TempData["ErrorMessage"] = "Employee not found.";
                return RedirectToAction(nameof(EmployeeList));
            }

            _context.TblEmployees.Remove(data);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Employee deleted successfully.";

            return RedirectToAction(nameof(EmployeeList));
        }
    }

}
