using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UserApp.Web.Models;

namespace UserApp.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<Users> _userManager;
    private readonly SignInManager<Users> _signInManager;

    public AccountController(
        UserManager<Users> userManager,
        SignInManager<Users> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // =========================
    // LOGIN
    // =========================
    public IActionResult Login()
    {
        //Prevent logged-in users from seeing login page
        if (User.Identity!.IsAuthenticated)
            return RedirectToAction("Index", "Users");

        //Prevent browser cache
        Response.Headers["Cache-Control"] = "no-store";
        Response.Headers["Pragma"] = "no-cache";
        Response.Headers["Expires"] = "0";

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        if (User.Identity!.IsAuthenticated)
            return RedirectToAction("Index", "Users");

        var user = await _userManager.FindByEmailAsync(email);

        //Blocked user
        if (user != null && user.Status == "Blocked")
        {
            TempData["Error"] = "Your account has been blocked.";
            return View();
        }

        //User not found
        if (user == null)
        {
            TempData["Error"] = "Invalid email or password.";
            return View();
        }

        var result = await _signInManager.PasswordSignInAsync(
            user, password, false, false);

        if (!result.Succeeded)
        {
            TempData["Error"] = "Invalid email or password.";
            return View();
        }

        //Successful login
        user.LastLoginTime = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        return RedirectToAction("Index", "Users");
    }



    // =========================
    // REGISTER
    // =========================
    public IActionResult Register()
    {
        // 🔒 Prevent logged-in users from seeing register page
        if (User.Identity!.IsAuthenticated)
            return RedirectToAction("Index", "Users");

        Response.Headers["Cache-Control"] = "no-store";
        Response.Headers["Pragma"] = "no-cache";
        Response.Headers["Expires"] = "0";

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(string email, string password)
    {
        if (User.Identity!.IsAuthenticated)
            return RedirectToAction("Index", "Users");

        var user = new Users
        {
            UserName = email,
            Email = email,
            Status = "Unverified"
        };

        var result = await _userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            return RedirectToAction(
                "VerifyChoice",
                new { userId = user.Id });
        }

        // Show error instantly on SAME page
        foreach (var error in result.Errors)
        {
            if (error.Code == "DuplicateUserName" || error.Code == "DuplicateEmail")
            {
                ModelState.AddModelError(string.Empty, "This email address is already in use.");
                break;
            }
        }

        return View();
    }



    // =========================
    // EMAIL VERIFICATION CHOICE
    // =========================
    public async Task<IActionResult> VerifyChoice(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            return RedirectToAction("Login");

        return View(model: userId);
    }

    [HttpPost]
    public async Task<IActionResult> Verify(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            return RedirectToAction("Login");

        if (user.Status != "Blocked")
        {
            user.Status = "Active";
            await _userManager.UpdateAsync(user);
        }

        return RedirectToAction("Login");
    }

    [HttpPost]
    public IActionResult SkipVerification(string userId)
    {
        return RedirectToAction("Login");
    }

    // =========================
    // LOGOUT
    // =========================
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login");
    }
}
