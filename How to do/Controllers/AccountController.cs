using Microsoft.AspNetCore.Mvc;
using HowToDoWeb.Data;
using HowToDoWeb.Models;
using HowToDoWeb.ViewModels;
using HowToDoWeb.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace HowToDoWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;

        public AccountController(AppDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // --- 1. REGISTRATION METHODS ---
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (_context.Users.Any(u => u.Username == model.Username))
                {
                    ModelState.AddModelError("", "Username already exists.");
                    return View(model);
                }

                // Generate a random 6-digit code
                Random random = new Random();
                string verificationCode = random.Next(100000, 999999).ToString();

                var user = new User
                {
                    Username = model.Username,
                    Email = model.Email,
                    PasswordHash = model.Password,
                    IsEmailConfirmed = false,
                    VerificationCode = verificationCode
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Send the email using our Service
                string subject = "Welcome to HowToDo! Your Verification Code";
                string body = $"Hello {user.Username},\n\nYour 6-digit verification code is: {verificationCode}\n\nPlease enter this on the website to verify your account.";

                await _emailService.SendEmailAsync(user.Email, subject, body);

                TempData["UsernameForVerify"] = user.Username;
                return RedirectToAction("VerifyEmail");
            }
            return View(model);
        }

        // --- 2. LOGIN METHODS ---
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _context.Users.FirstOrDefault(u => u.Username == model.Username && u.PasswordHash == model.Password);

                if (user != null)
                {
                    // 1. Give them their standard name badge
                    var claims = new List<Claim> { new Claim(ClaimTypes.Name, user.Username) };

                    // 2. THE CRITICAL STEP: Give the Admin their VIP badge
                    if (user.Username == "Admin")
                    {
                        claims.Add(new Claim(ClaimTypes.Role, "Admin"));
                    }

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                    return RedirectToAction("Index", "Tutorial");
                }

                ModelState.AddModelError("", "Invalid username or password.");
            }
            return View(model);
        }

        // --- 3. VERIFICATION METHODS ---
        [HttpGet]
        public IActionResult VerifyEmail()
        {
            return View();
        }

        [HttpPost]
        public IActionResult VerifyEmail(string code)
        {
            string username = TempData["UsernameForVerify"]?.ToString();
            var user = _context.Users.FirstOrDefault(u => u.Username == username);

            if (user != null && user.VerificationCode == code)
            {
                user.IsEmailConfirmed = true;
                user.VerificationCode = null;
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Email verified! You can now log in and create guides.";
                return RedirectToAction("Login");
            }

            ModelState.AddModelError("", "Invalid Verification Code.");
            TempData.Keep("UsernameForVerify");
            return View();
        }

        // --- 4. LOGOUT METHOD ---
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}