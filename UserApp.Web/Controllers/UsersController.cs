using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UserApp.Web.Models;

namespace UserApp.Web.Controllers;

[Authorize]
public class UsersController : Controller
{
    private readonly UserManager<Users> _userManager;
    private readonly SignInManager<Users> _signInManager;

    public UsersController(
        UserManager<Users> userManager,
        SignInManager<Users> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // =========================
    // Helper: check if current user is blocked
    // =========================
    private async Task<bool> IsCurrentUserBlocked()
    {
        var user = await _userManager.GetUserAsync(User);
        return user == null || user.Status == "Blocked";
    }

    // =========================
    // USERS LIST
    // =========================
    public async Task<IActionResult> Index()
    {
        // Kick ONLY on reload
        if (await IsCurrentUserBlocked())
        {
            TempData["Error"] = "Your account has been blocked.";
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        var users = _userManager.Users
            .OrderByDescending(u => u.LastLoginTime)
            .ToList();

        return View(users);
    }

    // =========================
    // BLOCK
    // =========================
    [HttpPost]
    public async Task<IActionResult> Block(string[] ids)
    {
        if (await IsCurrentUserBlocked())
        {
            TempData["Error"] = "Your account has been blocked.";
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        foreach (var id in ids)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                continue;

            //Save previous state ONLY once
            if (user.Status != "Blocked")
            {
                user.PreviousStatus = user.Status;
                user.Status = "Blocked";
                await _userManager.UpdateAsync(user);
            }
        }

        return RedirectToAction("Index");
    }


    // =========================
    // UNBLOCK
    // =========================
    [HttpPost]
    public async Task<IActionResult> Unblock(string[] ids)
    {
        if (await IsCurrentUserBlocked())
        {
            TempData["Error"] = "Your account has been blocked.";
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        foreach (var id in ids)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                continue;

            if (user.Status == "Blocked")
            {
                user.Status = user.PreviousStatus ?? "Active";
                user.PreviousStatus = null;
                await _userManager.UpdateAsync(user);
            }
        }

        return RedirectToAction("Index");
    }


    // =========================
    // DELETE
    // =========================
    [HttpPost]
    public async Task<IActionResult> Delete(string[] ids)
    {
        if (await IsCurrentUserBlocked())
        {
            TempData["Error"] = "Your account has been blocked.";
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        foreach (var id in ids)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
                await _userManager.DeleteAsync(user);
        }

        return RedirectToAction("Index");
    }

    // =========================
    // DELETE UNVERIFIED
    // =========================
    [HttpPost]
    public async Task<IActionResult> DeleteUnverified()
    {
        if (await IsCurrentUserBlocked())
        {
            TempData["Error"] = "Your account has been blocked.";
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        var users = _userManager.Users
            .Where(u => u.Status == "Unverified")
            .ToList();

        foreach (var user in users)
            await _userManager.DeleteAsync(user);

        return RedirectToAction("Index");
    }
}
