using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RegisterationApplication.Data;
using RegisterationApplication.Models;

namespace RegisterationApplication.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ======================
        // Helpers
        // ======================
        private static string Sha256(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }

        private void SignIn(User u)
        {
            HttpContext.Session.SetInt32("UserId", u.Id);
            HttpContext.Session.SetString("UserName", u.UserName);
            HttpContext.Session.SetString("FullName", $"{u.FirstName} {u.LastName}");
        }

        private int? CurrentUserId => HttpContext.Session.GetInt32("UserId");

        // ======================
        // Register
        // ======================
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            bool exists = await _context.Users
                .AnyAsync(u => u.UserName == model.UserName || u.Email == model.Email);
            if (exists)
            {
                ModelState.AddModelError(string.Empty, "Username or Email already exists.");
                return View(model);
            }

            var user = new User
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                UserName = model.UserName,
                PhoneNumber = model.PhoneNumber ?? string.Empty,
                ZipCode = model.ZipCode ?? string.Empty,
                City = model.City ?? string.Empty,
                State = model.State ?? string.Empty,
                Password = Sha256(model.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            SignIn(user);
            return RedirectToAction(nameof(Profile));
        }

        // ======================
        // Login
        // ======================
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == model.UserNameOrEmail || u.Email == model.UserNameOrEmail);

            if (user == null || user.Password != Sha256(model.Password))
            {
                ModelState.AddModelError(string.Empty, "Invalid username/email or password.");
                return View(model);
            }

            SignIn(user);
            return RedirectToAction(nameof(Profile));
        }

        // ======================
        // Profile (current user)
        // ======================
        public async Task<IActionResult> Profile()
        {
            if (CurrentUserId is null) return RedirectToAction(nameof(Login));

           
            var user = await _context.Users
                                      .Include(u => u.Customers) // Eager load Customers
                                      .FirstOrDefaultAsync(u => u.Id == CurrentUserId.Value);

            if (user == null) return RedirectToAction(nameof(Login));

            return View(user);
        }

        // ======================
        // Edit Profile
        // ======================
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            if (CurrentUserId is null) return RedirectToAction(nameof(Login));
            var user = await _context.Users.FindAsync(CurrentUserId.Value);
            if (user == null) return RedirectToAction(nameof(Login));
            
            return View(user);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(User model)
        {
            ModelState.Remove("Password");
            if (!ModelState.IsValid) return View(model);
            Console.WriteLine($"Edit POST: model.Id = {model.Id}");
            var user = await _context.Users.FindAsync(model.Id);
            if (user == null) return NotFound();

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Email = model.Email;
            user.UserName = model.UserName;
            user.PhoneNumber = model.PhoneNumber;
            user.ZipCode = model.ZipCode;
            user.City = model.City;
            user.State = model.State;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Profile updated successfully!";
            return RedirectToAction(nameof(Profile));
        }

        // ======================
        // Delete Account
        // ======================
        [HttpGet]
        public async Task<IActionResult> Delete()
        {
            if (CurrentUserId is null) return RedirectToAction(nameof(Login));
            var user = await _context.Users.FindAsync(CurrentUserId.Value);
            if (user == null) return RedirectToAction(nameof(Login));
            return View(user);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed()
        {
            if (CurrentUserId is null) return RedirectToAction(nameof(Login));
            var user = await _context.Users.FindAsync(CurrentUserId.Value);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // ======================
        // Logout
        // ======================
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
    }
}
