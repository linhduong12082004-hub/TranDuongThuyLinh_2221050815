using DemoMVC.Data;
using DemoMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Controllers;

[Authorize(Roles = "Administrator,Manager,ExamStaff,Viewer")]
public class LanguagesController : Controller
{
    private readonly ApplicationDbContext _db;

    public LanguagesController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Languages.AsNoTracking().Include(x => x.Levels).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(x => x.Code.Contains(search) || x.Name.Contains(search));
        }

        ViewBag.Search = search;
        return View(await query.OrderBy(x => x.Name).ToListAsync());
    }

    [Authorize(Roles = "Administrator,Manager")]
    public IActionResult Create() => View(new Language());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<IActionResult> Create(Language model)
    {
        if (await _db.Languages.AnyAsync(x => x.Code == model.Code))
        {
            ModelState.AddModelError(nameof(model.Code), "Ma ngoai ngu da ton tai.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        model.Code = model.Code.Trim();
        model.Name = model.Name.Trim();
        _db.Languages.Add(model);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Da them ngoai ngu.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrator,Manager")]
    public async Task<IActionResult> Edit(int id)
    {
        var language = await _db.Languages.FindAsync(id);
        return language is null ? NotFound() : View(language);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<IActionResult> Edit(int id, Language model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (await _db.Languages.AnyAsync(x => x.Id != id && x.Code == model.Code))
        {
            ModelState.AddModelError(nameof(model.Code), "Ma ngoai ngu da ton tai.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var language = await _db.Languages.FindAsync(id);
        if (language is null)
        {
            return NotFound();
        }

        language.Code = model.Code.Trim();
        language.Name = model.Name.Trim();
        language.Description = model.Description;
        language.IsActive = model.IsActive;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Da cap nhat ngoai ngu.";
        return RedirectToAction(nameof(Index));
    }
}
