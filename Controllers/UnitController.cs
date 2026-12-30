using CMS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CMS.Models;

public class UnitController : Controller
{
    private readonly ApplicationDbContext _context;

    public UnitController(ApplicationDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> UnitList(int page = 1, string searchString = "")
    {
        int pageSize = 15;

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        var menuId = await _context.TblMenu
            .Where(x => x.MenuName == "Unit")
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

        var query = _context.TblUnits
                .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            searchString = searchString.Trim();

            query = query.Where(x =>
                x.Name.Contains(searchString) ||
                x.Symbol.Contains(searchString)
            );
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
        ViewBag.totalUnits = totalRecords;
        return View(data);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TblUnit unit)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill all required fields.";
                return View(unit);
            }

            // ✅ CHECK DUPLICATE SL NO
            var isExist = await _context.TblUnits
                .AnyAsync(x => x.Name == unit.Name);

            if (isExist)
            {
                ModelState.AddModelError("Name", "Unit already exists!");
                return View(unit);
            }

            _context.TblUnits.Add(unit);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Unit Created successfully.";

            return RedirectToAction(nameof(UnitList));
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = "Failed to create Unit.";
            return View(unit);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var brandInfo = await _context.TblUnits.FindAsync(id);
        if (brandInfo == null)
        {
            return NotFound();
        }
        return View(brandInfo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TblUnit unit)
    {
        if (!ModelState.IsValid)
            return View(unit);

        var data = await _context.TblUnits
            .FirstOrDefaultAsync(x => x.Id == unit.Id);

        if (data == null)
        {
            TempData["ErrorMessage"] = "Unit not found.";
            return RedirectToAction(nameof(UnitList));
        }

        data.Name = unit.Name;
        data.Symbol = unit.Symbol;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Unit Updated successfully.";

        return RedirectToAction(nameof(UnitList));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var data = await _context.TblUnits.FindAsync(id);

        if (data == null)
            return NotFound();

        return View(data);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var data = await _context.TblUnits
            .FirstOrDefaultAsync(x => x.Id == id);

        if (data == null)
        {
            TempData["ErrorMessage"] = "Unit not found.";
            return RedirectToAction(nameof(UnitList));
        }

        _context.TblUnits.Remove(data);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Unit deleted successfully.";

        return RedirectToAction(nameof(UnitList));
    }

}



