using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Pages
{
    /// <summary>
    /// Dashboard page model - displays user stats and exam access
    /// </summary>
    public class DashboardModel : PageModel
    {
        private readonly ExamDbContext _context;

        public DashboardModel(ExamDbContext context)
        {
            _context = context;
        }

        // Properties to display in the view
        public User? CurrentUser { get; set; }
        public ExamResult? LatestResult { get; set; }
        public int TotalExamsTaken { get; set; }
        public decimal AverageScore { get; set; }
        public int HighestScore { get; set; }
        public int UpcomingExamsCount { get; set; } = 2; // Static for demo
        public int PendingAssignments { get; set; } = 3; // Static for demo

        /// <summary>
        /// Handle GET request - load dashboard data
        /// </summary>
        public async Task<IActionResult> OnGetAsync()
        {
            // Check if user is logged in
            var userIdString = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
            {
                return RedirectToPage("/Login");
            }

            try
            {
                // Load current user
                CurrentUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (CurrentUser == null)
                {
                    return RedirectToPage("/Login");
                }

                // Load user's exam results
                var examResults = await _context.ExamResults
                    .Where(er => er.UserId == userId)
                    .OrderByDescending(er => er.CompletedAt)
                    .ToListAsync();

                // Calculate statistics
                TotalExamsTaken = examResults.Count;

                if (examResults.Any())
                {
                    LatestResult = examResults.First();
                    AverageScore = Math.Round(examResults.Average(er => er.Score), 1);
                    HighestScore = (int)examResults.Max(er => er.Score);
                }
                else
                {
                    AverageScore = 0;
                    HighestScore = 0;
                }

                return Page();
            }
            catch (Exception ex)
            {
                // In production, log the exception
                TempData["ErrorMessage"] = "An error occurred loading your dashboard.";
                return Page();
            }
        }
    }
}