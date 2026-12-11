using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mywebapp.Data;
using mywebapp.Models;

namespace mywebapp.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string email, string password)
        {
            var user = await _context.Users.SingleOrDefaultAsync(u =>
                u.Username == username &&
                u.Email == email &&
                u.password == password);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid username, email, or password.");
                return View();
            }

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

            if (await _context.Users.AnyAsync(u => u.Email == normalizedEmail))
            {
                ModelState.AddModelError(string.Empty, "An account with this email already exists.");
                return View("Registeration");
            }

            if (await _context.Users.AnyAsync(u => u.Username == normalizedUsername))
            {
                ModelState.AddModelError(string.Empty, "This username is already taken.");
                return View("Registeration");
            }

            _context.Users.Add(new User
            {
                Username = normalizedUsername,
                Email = normalizedEmail,
                password = password
            });

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Login));
        }
    }
}
