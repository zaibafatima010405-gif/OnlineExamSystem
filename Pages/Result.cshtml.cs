using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Pages
{
    public class ResultModel : PageModel
    {
        private readonly ExamDbContext _context;

        public ResultModel(ExamDbContext context)
        {
            _context = context;
        }

        public ExamResult? CurrentResult { get; set; }
        public List<ExamResult> AllResults { get; set; } = new();
        public List<QuestionResultViewModel> QuestionResults { get; set; } = new();

        public class QuestionResultViewModel
        {
            public Question Question { get; set; } = null!;
            public UserAnswer UserAnswer { get; set; } = null!;
        }

        public async Task<IActionResult> OnGetAsync(int? examResultId)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!int.TryParse(userIdStr, out int userId))
            {
                return RedirectToPage("/Login");
            }

            AllResults = await _context.ExamResults
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CompletedAt)
                .ToListAsync();

            if (examResultId.HasValue)
            {
                CurrentResult = AllResults.FirstOrDefault(r => r.Id == examResultId.Value);
            }

            if (CurrentResult == null && AllResults.Any())
            {
                CurrentResult = AllResults.First();
            }

            if (CurrentResult != null)
            {
                await LoadQuestionResults(CurrentResult.Id);
            }

            return Page();
        }

        private async Task LoadQuestionResults(int examResultId)
        {
            var userAnswers = await _context.UserAnswers
                .Include(ua => ua.Question)
                .Where(ua => ua.ExamResultId == examResultId)
                .OrderBy(ua => ua.QuestionId)
                .ToListAsync();

            QuestionResults = userAnswers.Select(ua => new QuestionResultViewModel
            {
                Question = ua.Question,
                UserAnswer = ua
            }).ToList();
        }

        public string GetClassRank()
        {
            if (CurrentResult == null) return "N/A";

            var score = CurrentResult.Score;
            if (score >= 90) return "Top 5%";
            if (score >= 80) return "Top 15%";
            if (score >= 70) return "Top 30%";
            if (score >= 60) return "Top 50%";
            return "Bottom 50%";
        }
    }
}