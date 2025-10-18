using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using OnlineExamSystem.Data;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Pages
{
    /// <summary>
    /// Login page model handling user authentication.
    /// </summary>
    public class LoginModel : PageModel
    {
        private readonly ExamDbContext _context;

        public LoginModel(ExamDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        /// <summary>
        /// Handle GET request - display login form.
        /// </summary>
        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("UserId") != null)
            {
                return RedirectToPage("/Dashboard");
            }

            return Page();
        }

        /// <summary>
        /// Handle POST request - process login attempt.
        /// </summary>
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                // Find user by username and password (for demo - plain text password)
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username == Username && u.Password == Password);

                if (user != null)
                {
                    // Store user information in session
                    HttpContext.Session.SetString("UserId", user.Id.ToString());
                    HttpContext.Session.SetString("UserName", user.FullName);
                    HttpContext.Session.SetString("Username", user.Username);

                    // Redirect to dashboard after successful login
                    return RedirectToPage("/Dashboard");
                }
                else
                {
                    ErrorMessage = "Invalid username or password. Please try again.";
                    return Page();
                }
            }
            catch (Exception)
            {
                ErrorMessage = "An error occurred during login. Please try again.";
                return Page();
            }
        }

        /// <summary>
        /// Handle logout request.
        /// </summary>
        public IActionResult OnGetLogout()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Login");
        }
    }
}