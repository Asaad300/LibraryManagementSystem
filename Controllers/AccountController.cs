using LibraryManagementSystem.Models.ViewModels;
using LibraryManagementSystem.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers;

/// <summary>Handles Login, Logout, and Access-Denied.</summary>
public class AccountController : Controller
{
    private readonly IMemberRepository _members;

    public AccountController(IMemberRepository members) => _members = members;

    // ── GET /Account/Login ────────────────────────────────────────────────
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        // Already logged in → route by role
        var role = HttpContext.Session.GetString("MemberRole");
        if (!string.IsNullOrEmpty(role))
            return RoleRedirect(role);

        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginViewModel());
    }

    // ── POST /Account/Login ───────────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
            return View(model);

        var member = await _members.AuthenticateAsync(model.Name, model.Password);
        if (member is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid name or password.");
            return View(model);
        }

        // Determine role: exactly "Kazim Hussain" → Admin, everyone else → Student
        var role = member.Name.Trim().Equals("Kazim Hussain", StringComparison.OrdinalIgnoreCase)
                   ? "Admin"
                   : "Student";

        // Persist identity + role in session
        HttpContext.Session.SetInt32("MemberId",   member.MemberId);
        HttpContext.Session.SetString("MemberName", member.Name);
        HttpContext.Session.SetString("MemberRole", role);

        // Honour an explicit returnUrl if it's local and safe
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RoleRedirect(role);
    }

    // ── POST /Account/Logout ──────────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    // ── GET /Account/AccessDenied ─────────────────────────────────────────
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    // ── Helper ────────────────────────────────────────────────────────────
    private IActionResult RoleRedirect(string role)
        => role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
            ? RedirectToAction("Index", "Home")           // Admin dashboard
            : RedirectToAction("Index", "Student");       // Student dashboard
}
