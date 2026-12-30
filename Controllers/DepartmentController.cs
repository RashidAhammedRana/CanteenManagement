using CMS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CMS.Models;
using Microsoft.AspNetCore.Authorization;

public class DepartmentController : Controller
{
    private readonly ApplicationDbContext _context;

    public DepartmentController(ApplicationDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        return View();
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> DepartmentList(int page = 1, string searchString = "")
    {
        int pageSize = 15;

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        var menuId = await _context.TblMenu
            .Where(x => x.MenuName == "Department")
            .Select(x => x.MenuId)
            .FirstOrDefaultAsync();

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

        var query = _context.TblDepartments
                .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            searchString = searchString.Trim();

            query = query.Where(x =>
                x.Name.Contains(searchString));
        }

        var totalRecords = await query.CountAsync();

        var data = await query
            .OrderBy(x => x.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
        ViewBag.SearchString = searchString;
        ViewBag.totalDepartments = totalRecords;
        return View(data);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TblDepartment department)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill all required fields.";
                return View(department);
            }

            // Set default value for IsActive
            department.IsActive ??= false;

            // Check duplicate department name
            var isExist = await _context.TblDepartments
                .AnyAsync(x => x.Name.Trim().ToLower() == department.Name.Trim().ToLower());

            if (isExist)
            {
                ModelState.AddModelError("Name", "Department already exists!");
                return View(department);
            }

            // Save department
            _context.TblDepartments.Add(department);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Department created successfully.";

            return RedirectToAction(nameof(DepartmentList));
        }
        catch (Exception ex)
        {
            // Log exception here if ILogger is available
            TempData["ErrorMessage"] = "Failed to create department.";
            return View(department);
        }
    }

    // GET: Edit Department
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var departmentInfo = await _context.TblDepartments
            .FindAsync(id);

        if (departmentInfo == null)
        {
            return NotFound();
        }

        return View(departmentInfo);
    }


    // POST: Edit Department
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TblDepartment department)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(department);
            }

            var data = await _context.TblDepartments
                .FirstOrDefaultAsync(x => x.Id == department.Id);

            if (data == null)
            {
                TempData["ErrorMessage"] = "Department not found.";
                return RedirectToAction(nameof(DepartmentList));
            }

            // Check duplicate department name
            var isExist = await _context.TblDepartments
                .AnyAsync(x => x.Id != department.Id && x.Name.Trim().ToLower() == department.Name.Trim().ToLower());

            if (isExist)
            {
                ModelState.AddModelError("Name", "Department already exists!");
                return View(department);
            }

            // Update department information
            data.Name = department.Name;
            data.IsActive = department.IsActive ?? false;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Department updated successfully.";

            return RedirectToAction(nameof(DepartmentList));
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "Failed to update Department.";
            return View(department);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var data = await _context.TblDepartments.FindAsync(id);

        if (data == null)
            return NotFound();

        return View(data);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var data = await _context.TblDepartments
            .FirstOrDefaultAsync(x => x.Id == id);

        if (data == null)
        {
            TempData["ErrorMessage"] = "Department not found.";
            return RedirectToAction(nameof(DepartmentList));
        }

        _context.TblDepartments.Remove(data);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Department deleted successfully.";

        return RedirectToAction(nameof(DepartmentList));
    }

}



