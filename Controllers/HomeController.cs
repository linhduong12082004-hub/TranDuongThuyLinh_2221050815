using System.Diagnostics;
using DemoMVC.Data;
using Microsoft.AspNetCore.Mvc;
using DemoMVC.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using DemoMVC.ViewModels;

namespace DemoMVC.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly SignInManager<IdentityUser> _signInManager;

    public HomeController(ApplicationDbContext db, SignInManager<IdentityUser> signInManager)
    {
        _db = db;
        _signInManager = signInManager;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.CandidateCount = await _db.Candidates.CountAsync();
        ViewBag.LanguageCount = await _db.Languages.CountAsync();
        ViewBag.SkillCount = await _db.ExamSkills.CountAsync(x => x.IsActive);
        ViewBag.AchievementCount = await _db.AchievementLevels.CountAsync(x => x.IsActive);
        ViewBag.ExamCount = await _db.Exams.CountAsync();
        ViewBag.SessionCount = await _db.ExamSessions.CountAsync();
        ViewBag.RegistrationCount = await _db.ExamRegistrations.CountAsync();
        ViewBag.ResultCount = await _db.ExamResults.CountAsync();
        ViewBag.AppealCount = await _db.AppealRequests.CountAsync();
        ViewBag.CertificateCount = await _db.CertificateIssues.CountAsync();
        return View();
    }

    [AllowAnonymous]
    [HttpGet]
    [ActionName("Login")]
    public IActionResult LoginGet(string? returnUrl = null)
    {
        return View("~/Views/Account/Login.cshtml", new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Login")]
    public async Task<IActionResult> LoginPost(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View("~/Views/Account/Login.cshtml", model);
        var result = await _signInManager.PasswordSignInAsync(
            model.UserName.Trim(), model.Password, model.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);
            return RedirectToAction(nameof(Index));
        }
        ModelState.AddModelError(string.Empty, result.IsLockedOut
            ? "Tai khoan tam thoi bi khoa."
            : "Tai khoan hoac mat khau khong dung.");
        return View("~/Views/Account/Login.cshtml", model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
