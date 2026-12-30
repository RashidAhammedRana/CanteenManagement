using CMS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CMS.Models;

public class CategoryController : Controller
{
    private readonly ApplicationDbContext _context;

    public CategoryController(ApplicationDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> CategoryList(int page = 1, string searchString = "")
    {
        int pageSize = 15;

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        var menuId = await _context.TblMenu
            .Where(x => x.MenuName == "Category")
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

        var query = _context.TblCategories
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
        ViewBag.totalCategories = totalRecords;
        return View(data);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TblCategory categories)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill all required fields.";
                return View(categories);
            }

            // Set default value for IsActive
            categories.IsActive ??= false;

            // Check duplicate category name
            var isExist = await _context.TblCategories
                .AnyAsync(x => x.Name.Trim().ToLower() == categories.Name.Trim().ToLower());

            if (isExist)
            {
                ModelState.AddModelError("Name", "Category already exists!");
                return View(categories);
            }

            // Save category
            _context.TblCategories.Add(categories);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Category created successfully.";

            return RedirectToAction(nameof(CategoryList));
        }
        catch (Exception ex)
        {
            // Log exception here if ILogger is available
            TempData["ErrorMessage"] = "Failed to create Category.";
            return View(categories);
        }
    }

    // GET: Edit Category
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var categoryInfo = await _context.TblCategories
            .FindAsync(id);

        if (categoryInfo == null)
        {
            return NotFound();
        }

        return View(categoryInfo);
    }


    // POST: Edit Category
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TblCategory categories)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(categories);
            }

            var data = await _context.TblCategories
                .FirstOrDefaultAsync(x => x.Id == categories.Id);

            if (data == null)
            {
                TempData["ErrorMessage"] = "Category not found.";
                return RedirectToAction(nameof(CategoryList));
            }

            // Check duplicate category name
            var isExist = await _context.TblCategories
                .AnyAsync(x => x.Id != categories.Id && x.Name.Trim().ToLower() == categories.Name.Trim().ToLower());

            if (isExist)
            {
                ModelState.AddModelError("Name", "Category already exists!");
                return View(categories);
            }

            // Update category information
            data.Name = categories.Name;
            data.IsActive = categories.IsActive ?? false;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Category updated successfully.";

            return RedirectToAction(nameof(CategoryList));
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "Failed to update Category.";
            return View(categories);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var data = await _context.TblCategories.FindAsync(id);

        if (data == null)
            return NotFound();

        return View(data);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var data = await _context.TblCategories
            .FirstOrDefaultAsync(x => x.Id == id);

        if (data == null)
        {
            TempData["ErrorMessage"] = "Category not found.";
            return RedirectToAction(nameof(CategoryList));
        }

        _context.TblCategories.Remove(data);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Category deleted successfully.";

        return RedirectToAction(nameof(CategoryList));
    }

}



