using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mywebapp.Data;
using mywebapp.Models;

namespace mywebapp.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public AuthController(AppDbContext context) => _context = context;

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string username,
            string email,
            string password,
            bool rememberMe = false,
            string? returnUrl = null)
        {
            username = username?.Trim() ?? string.Empty;
            email = email?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError(string.Empty, "Username, email, and password are required.");
                ViewData["Username"] = username;
                ViewData["Email"] = email;
                return View();
            }

            var candidates = await _context.Users
                .AsNoTracking()
                .Where(u => u.Username == username || u.Email == email)
                .ToListAsync();

            var user = candidates.FirstOrDefault(u =>
                string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));

            var passwordValid = user != null && (
                user.Password == password ||
                _passwordHasher.VerifyHashedPassword(user, user.Password, password) != PasswordVerificationResult.Failed);

            if (!passwordValid)
            {
                ModelState.AddModelError(string.Empty, "Invalid username, email, or password.");
                ViewData["Username"] = username;
                ViewData["Email"] = email;
                return View();
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user!.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var principal = new ClaimsPrincipal(new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme));

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = rememberMe,
                    AllowRefresh = true
                });

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Registeration()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Registration()
        {
            return View("Registeration");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registration(
            string username,
            string email,
            string password,
            string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                ModelState.AddModelError(string.Empty, "All fields are required.");
                ViewData["Username"] = username?.Trim();
                ViewData["Email"] = email?.Trim();
                return View("Registeration");
            }

            if (password.Length < 8)
            {
                ModelState.AddModelError(string.Empty, "Password must be at least 8 characters long.");
                return View("Registeration");
            }

            if (password != confirmPassword)
            {
                ModelState.AddModelError(string.Empty, "Passwords do not match.");
                return View("Registeration");
            }

            var normalizedEmail = email.Trim();
            var normalizedUsername = username.Trim();

            var existingUsers = await _context.Users
                .AsNoTracking()
                .ToListAsync();

            if (existingUsers.Any(u => string.Equals(u.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(string.Empty, "An account with this email already exists.");
                ViewData["Username"] = normalizedUsername;
                ViewData["Email"] = normalizedEmail;
                return View("Registeration");
            }

            if (existingUsers.Any(u => string.Equals(u.Username, normalizedUsername, StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(string.Empty, "This username is already taken.");
                ViewData["Username"] = normalizedUsername;
                ViewData["Email"] = normalizedEmail;
                return View("Registeration");
            }

            var user = new User
            {
                Username = normalizedUsername,
                Email = normalizedEmail
            };

            user.Password = _passwordHasher.HashPassword(user, password);

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Registration successful. You can now log in.";
            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }
    }
}
