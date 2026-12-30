
using CMS.Data;
using CMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CMS.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductController> _logger;

        public ProductController(
            ApplicationDbContext context,
            ILogger<ProductController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ============================================
        // LOAD CATEGORY & UNIT DROPDOWNS
        // ============================================

        private async Task LoadDropdowns(int? categoryId = null, int? unitId = null)
        {
            ViewBag.Categories = new SelectList(
                await _context.TblCategories
                    .Where(x => x.IsActive == true)
                    .OrderBy(x => x.Name)
                    .ToListAsync(),
                "Id",
                "Name",
                categoryId
            );

            ViewBag.Units = new SelectList(
                await _context.TblUnits.OrderBy(x => x.Name)
                    .ToListAsync(),
                "Id",
                "Name",
                unitId
            );
        }

        // PRODUCT LIST
        // ============================================

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ProductList(
            int page = 1,
            string searchString = "")
        {
            int pageSize = 15;

            // USER ID
            var userId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier
            )?.Value;

            // MENU ID
            var menuId = await _context.TblMenu
                .Where(x => x.MenuName == "Product")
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

            // PRODUCT QUERY
            var query =
                from p in _context.TblProducts
                join c in _context.TblCategories
                    on p.CategoryId equals c.Id
                join u in _context.TblUnits
                    on p.UnitId equals u.Id
                select new CMS.Models.ViewModels.ProductViewModel
                {
                    Id = p.Id,
                    SKU = p.Sku,
                    Name = p.Name,
                    CategoryName = c.Name,
                    UnitName = u.Name,
                    UnitPrice = p.UnitPrice,
                    HasBarcode = p.HasBarcode,
                    TrackStock = p.TrackStock,
                    IsActive = p.IsActive
                };

            // SEARCH
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                query = query.Where(x =>
                    x.SKU.Contains(searchString) ||
                    x.Name.Contains(searchString) ||
                    x.CategoryName.Contains(searchString) ||
                    x.UnitName.Contains(searchString)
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

            var data = await query
                .OrderBy(x => x.Name)
                .ThenBy(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchString = searchString;
            ViewBag.totalProducts = totalRecords;

            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TblProduct product)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await LoadDropdowns(
                        product.CategoryId,
                        product.UnitId
                    );

                    return View(product);
                }

                // Normalize values
                product.Sku = product.Sku?.Trim();
                product.Name = product.Name?.Trim();

                // Set default Boolean values
                product.HasBarcode ??= false;
                product.TrackStock ??= false;
                product.IsActive ??= false;

                // Check duplicate SKU
                var isExist = await _context.TblProducts
                    .AnyAsync(x => x.Sku == product.Sku);

                if (isExist)
                {
                    ModelState.AddModelError(
                        "Sku",
                        "This SKU already exists!"
                    );

                    await LoadDropdowns(
                        product.CategoryId,
                        product.UnitId
                    );

                    return View(product);
                }

                // Validate Category
                var categoryExists = await _context.TblCategories
                    .AnyAsync(x =>
                        x.Id == product.CategoryId &&
                        x.IsActive == true
                    );

                if (!categoryExists)
                {
                    ModelState.AddModelError(
                        "CategoryId",
                        "Please select a valid active category."
                    );
                }

                // Validate Unit
                var unitExists = await _context.TblUnits
                    .AnyAsync(x =>
                        x.Id == product.UnitId
                    );

                if (!unitExists)
                {
                    ModelState.AddModelError(
                        "UnitId",
                        "Please select a valid active unit."
                    );
                }

                if (!ModelState.IsValid)
                {
                    await LoadDropdowns(
                        product.CategoryId,
                        product.UnitId
                    );

                    return View(product);
                }

                // Set Created Date
                product.CreatedAt = DateTime.UtcNow;

                // Save Product
                _context.TblProducts.Add(product);

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "Product created successfully.";

                return RedirectToAction(nameof(ProductList));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product.");

                TempData["ErrorMessage"] =
                    "Failed to create product.";

                await LoadDropdowns(
                    product.CategoryId,
                    product.UnitId
                );

                return View(product);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _context.TblProducts
                .FirstOrDefaultAsync(x => x.Id == id);

            if (product == null)
                return NotFound();

            await LoadDropdowns(
                product.CategoryId,
                product.UnitId
            );

            return View(product);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TblProduct product)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await LoadDropdowns(
                        product.CategoryId,
                        product.UnitId
                    );

                    return View(product);
                }

                var data = await _context.TblProducts
                    .FirstOrDefaultAsync(x => x.Id == product.Id);

                if (data == null)
                {
                    TempData["ErrorMessage"] = "Product not found.";

                    return RedirectToAction(nameof(ProductList));
                }

                // Normalize values
                product.Sku = product.Sku?.Trim();
                product.Name = product.Name?.Trim();

                // Set default Boolean values
                product.HasBarcode ??= false;
                product.TrackStock ??= false;
                product.IsActive ??= false;

                // Check duplicate SKU excluding current product
                var isExist = await _context.TblProducts
                    .AnyAsync(x =>
                        x.Id != product.Id &&
                        x.Sku == product.Sku
                    );

                if (isExist)
                {
                    ModelState.AddModelError(
                        "Sku",
                        "This SKU already exists!"
                    );

                    await LoadDropdowns(
                        product.CategoryId,
                        product.UnitId
                    );

                    return View(product);
                }

                // Validate Category
                var categoryExists = await _context.TblCategories
                    .AnyAsync(x =>
                        x.Id == product.CategoryId &&
                        x.IsActive == true
                    );

                if (!categoryExists)
                {
                    ModelState.AddModelError(
                        "CategoryId",
                        "Please select a valid active category."
                    );
                }

                // Validate Unit
                var unitExists = await _context.TblUnits
                    .AnyAsync(x =>
                        x.Id == product.UnitId
                    );

                if (!unitExists)
                {
                    ModelState.AddModelError(
                        "UnitId",
                        "Please select a valid active unit."
                    );
                }

                if (!ModelState.IsValid)
                {
                    await LoadDropdowns(
                        product.CategoryId,
                        product.UnitId
                    );

                    return View(product);
                }

                // Update Product Information
                data.Sku = product.Sku;
                data.Name = product.Name;
                data.CategoryId = product.CategoryId;
                data.UnitId = product.UnitId;
                data.UnitPrice = product.UnitPrice;

                // Update Boolean values
                data.HasBarcode = product.HasBarcode ?? false;
                data.TrackStock = product.TrackStock ?? false;
                data.IsActive = product.IsActive ?? false;

                // CreatedAt remains unchanged

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "Product updated successfully.";

                return RedirectToAction(nameof(ProductList));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product.");

                TempData["ErrorMessage"] =
                    "Failed to update product.";

                await LoadDropdowns(
                    product.CategoryId,
                    product.UnitId
                );

                return View(product);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var product = await _context.TblProducts
                .FirstOrDefaultAsync(x => x.Id == id);

            if (product == null)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction(nameof(ProductList));
            }

            // Toggle nullable Boolean
            product.IsActive = !(product.IsActive ?? false);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                product.IsActive == true
                    ? "Product activated successfully."
                    : "Product deactivated successfully.";

            return RedirectToAction(nameof(ProductList));
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.TblProducts.FindAsync(id);

            if (data == null)
                return NotFound();

            return View(data);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var data = await _context.TblProducts
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data == null)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction(nameof(ProductList));
            }

            _context.TblProducts.Remove(data);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Product deleted successfully.";

            return RedirectToAction(nameof(ProductList));
        }
    }
}
