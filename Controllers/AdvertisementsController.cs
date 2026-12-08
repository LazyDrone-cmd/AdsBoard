using System.Security.Claims;
using AdsBoard.Data;
using AdsBoard.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AdsBoard.Controllers;

[Authorize]
public class AdvertisementsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private const long MaxImageSize = 5 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];

    private string? GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
    }

    public AdvertisementsController(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var ads = await _context.Advertisements
            .Include(a => a.Category)
            .Include(a => a.User)
            .Where(a => a.IsActive)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
        return View(ads);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var ad = await _context.Advertisements
            .Include(a => a.Category)
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.Id == id);
        return ad == null ? NotFound() : View(ad);
    }

    public async Task<IActionResult> Create()
    {
        await LoadCategories();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
    [Bind("Title,Description,Price,City,Phone,CategoryId,IsActive")] Advertisement advertisement,
    IFormFile? imageFile)
    {
        var userId = GetCurrentUserId();

        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        advertisement.UserId = userId;

        ModelState.Remove(nameof(Advertisement.UserId));

        if (imageFile != null && imageFile.Length > 0 && !ValidateImage(imageFile))
        {
            await LoadCategories(advertisement.CategoryId);
            return View(advertisement);
        }

        if (!ModelState.IsValid)
        {
            await LoadCategories(advertisement.CategoryId);
            return View(advertisement);
        }

        advertisement.CreatedAt = DateTime.UtcNow;
        advertisement.IsActive = true;

        if (imageFile != null && imageFile.Length > 0)
            advertisement.ImageUrl = await SaveImage(imageFile);

        _context.Advertisements.Add(advertisement);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var ad = await _context.Advertisements.FindAsync(id);
        if (ad == null) return NotFound();
        if (!IsOwner(ad)) return Forbid();

        await LoadCategories(ad.CategoryId);
        return View(ad);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Title,Description,Price,City,Phone,CategoryId,IsActive")] Advertisement advertisement,
        IFormFile? imageFile)
    {
        if (id != advertisement.Id) return NotFound();

        var existing = await _context.Advertisements.FirstOrDefaultAsync(a => a.Id == id);
        if (existing == null) return NotFound();
        if (!IsOwner(existing)) return Forbid();

        if (imageFile != null && imageFile.Length > 0 && !ValidateImage(imageFile))
        {
            advertisement.ImageUrl = existing.ImageUrl;
            await LoadCategories(advertisement.CategoryId);
            return View(advertisement);
        }

        ModelState.Remove(nameof(Advertisement.UserId));

        if (!ModelState.IsValid)
        {
            advertisement.ImageUrl = existing.ImageUrl;
            await LoadCategories(advertisement.CategoryId);
            return View(advertisement);
        }

        existing.Title = advertisement.Title;
        existing.Description = advertisement.Description;
        existing.Price = advertisement.Price;
        existing.City = advertisement.City;
        existing.Phone = advertisement.Phone;
        existing.CategoryId = advertisement.CategoryId;
        existing.IsActive = advertisement.IsActive;

        if (imageFile != null && imageFile.Length > 0)
        {
            var oldImage = existing.ImageUrl;
            existing.ImageUrl = await SaveImage(imageFile);
            DeleteImage(oldImage);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var ad = await _context.Advertisements
            .Include(a => a.Category)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (ad == null) return NotFound();
        if (!IsOwner(ad)) return Forbid();
        return View(ad);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ad = await _context.Advertisements.FindAsync(id);
        if (ad == null) return RedirectToAction(nameof(Index));
        if (!IsOwner(ad)) return Forbid();

        DeleteImage(ad.ImageUrl);
        _context.Advertisements.Remove(ad);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool IsOwner(Advertisement ad) =>
        ad.UserId == User.FindFirstValue(ClaimTypes.NameIdentifier);

    private async Task LoadCategories(int? selectedId = null)
    {
        ViewBag.CategoryId = new SelectList(
            await _context.Categories.OrderBy(c => c.Name).ToListAsync(),
            "Id", "Name", selectedId);
    }

    private bool ValidateImage(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            ModelState.AddModelError("imageFile", "Дозволені формати: jpg, jpeg, png, gif, webp.");
            return false;
        }

        if (file.Length > MaxImageSize)
        {
            ModelState.AddModelError("imageFile", "Розмір файлу не повинен перевищувати 5 МБ.");
            return false;
        }

        return true;
    }

    private async Task<string> SaveImage(IFormFile file)
    {
        var folder = Path.Combine(_environment.WebRootPath, "images", "ads");
        Directory.CreateDirectory(folder);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid()}{extension}";
        var fullPath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/images/ads/{fileName}";
    }

    private void DeleteImage(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl)) return;

        var fileName = Path.GetFileName(imageUrl);
        var fullPath = Path.Combine(_environment.WebRootPath, "images", "ads", fileName);

        if (System.IO.File.Exists(fullPath))
            System.IO.File.Delete(fullPath);
    }
}
