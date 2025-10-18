using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Data;
using OnlineExamSystem.Models;
using System.Text.Json;

namespace OnlineExamSystem.Pages
{
    public class ExamModel : PageModel
    {
        private readonly ExamDbContext _context;

        public ExamModel(ExamDbContext context)
        {
            _context = context;
        }

        public string ExamName { get; set; } = "Advanced Web Technologies";
        [BindProperty]
        public int CurrentQuestionIndex { get; set; } = 1;
        public int TotalQuestions { get; set; }
        public Question? CurrentQuestion { get; set; }
        public List<Question> Questions { get; set; } = new();
        public int TimeLimit { get; set; } = 30;
        public int TimeRemaining { get; set; }
        public double ProgressPercentage => TotalQuestions > 0 ? (double)CurrentQuestionIndex / TotalQuestions * 100 : 0;

        [BindProperty]
        public string SelectedAnswer { get; set; } = string.Empty;

        private const string QuestionsSessionKey = "ExamQuestions";
        private const string AnswersSessionKey = "ExamAnswers";
        private const string StartTimeSessionKey = "ExamStartTime";

        public async Task<IActionResult> OnGetAsync(int questionIndex = 1, bool practice = false)
        {
            var userIdString = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
                return RedirectToPage("/Login");

            // Only set session once at the very start (not on every navigation)
            var questionsJson = HttpContext.Session.GetString(QuestionsSessionKey);
            if (string.IsNullOrEmpty(questionsJson))
            {
                var loadedQuestions = await _context.Questions
                    .Where(q => q.Subject == "Advanced Web Technologies")
                    .OrderBy(q => q.Id)
                    .ToListAsync();

                if (practice)
                {
                    loadedQuestions = loadedQuestions.Take(5).ToList();
                    TimeLimit = 15;
                    ExamName = "Practice Test - Web Technologies";
                }

                HttpContext.Session.SetString(QuestionsSessionKey, JsonSerializer.Serialize(loadedQuestions));
                HttpContext.Session.SetString(AnswersSessionKey, JsonSerializer.Serialize(new Dictionary<int, string>()));
                HttpContext.Session.SetString(StartTimeSessionKey, DateTime.Now.ToString("o")); // Use ISO 8601 format!
            }

            Questions = JsonSerializer.Deserialize<List<Question>>(HttpContext.Session.GetString(QuestionsSessionKey) ?? "[]") ?? new List<Question>();
            TotalQuestions = Questions.Count;
            CurrentQuestionIndex = questionIndex;
            if (CurrentQuestionIndex < 1) CurrentQuestionIndex = 1;
            if (CurrentQuestionIndex > TotalQuestions) CurrentQuestionIndex = TotalQuestions;
            if (Questions.Count > 0)
                CurrentQuestion = Questions[CurrentQuestionIndex - 1];

            var answersJson = HttpContext.Session.GetString(AnswersSessionKey);
            if (!string.IsNullOrEmpty(answersJson) && CurrentQuestion != null)
            {
                var answers = JsonSerializer.Deserialize<Dictionary<int, string>>(answersJson) ?? new();
                if (answers.ContainsKey(CurrentQuestion.Id))
                    SelectedAnswer = answers[CurrentQuestion.Id];
            }

            var startTimeString = HttpContext.Session.GetString(StartTimeSessionKey);
            if (!string.IsNullOrEmpty(startTimeString) && DateTime.TryParse(startTimeString, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime startTime))
            {
                var elapsed = DateTime.Now - startTime;
                var totalTimeMinutes = TimeLimit;
                var remainingMinutes = totalTimeMinutes - (int)elapsed.TotalMinutes;
                TimeRemaining = Math.Max(0, remainingMinutes);

                if (TimeRemaining == 0)
                    return await SubmitExamAsync();
            }
            else
            {
                TimeRemaining = TimeLimit;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string action)
        {
            await SaveCurrentAnswer();

            switch (action?.ToLower())
            {
                case "next":
                    return RedirectToPage("/Exam", new { questionIndex = CurrentQuestionIndex + 1 });
                case "previous":
                    return RedirectToPage("/Exam", new { questionIndex = CurrentQuestionIndex - 1 });
                case "submit":
                    return await SubmitExamAsync();
                default:
                    return RedirectToPage("/Exam", new { questionIndex = CurrentQuestionIndex });
            }
        }

        private async Task SaveCurrentAnswer()
        {
            var questionsJson = HttpContext.Session.GetString(QuestionsSessionKey);
            if (!string.IsNullOrEmpty(questionsJson))
            {
                var questions = JsonSerializer.Deserialize<List<Question>>(questionsJson) ?? new List<Question>();
                if (CurrentQuestionIndex > 0 && CurrentQuestionIndex <= questions.Count)
                {
                    var currentQuestion = questions[CurrentQuestionIndex - 1];

                    var answersJson = HttpContext.Session.GetString(AnswersSessionKey);
                    var answers = !string.IsNullOrEmpty(answersJson)
                        ? JsonSerializer.Deserialize<Dictionary<int, string>>(answersJson) ?? new()
                        : new Dictionary<int, string>();

                    answers[currentQuestion.Id] = SelectedAnswer;
                    HttpContext.Session.SetString(AnswersSessionKey, JsonSerializer.Serialize(answers));
                }
            }
        }

        private async Task<IActionResult> SubmitExamAsync()
        {
            var userIdString = HttpContext.Session.GetString("UserId");
            if (!int.TryParse(userIdString, out int userId))
                return RedirectToPage("/Login");

            try
            {
                var questionsJson = HttpContext.Session.GetString(QuestionsSessionKey);
                var answersJson = HttpContext.Session.GetString(AnswersSessionKey);
                var startTimeString = HttpContext.Session.GetString(StartTimeSessionKey);

                // Use ISO format for robust parsing
                if (string.IsNullOrEmpty(questionsJson) || !DateTime.TryParse(startTimeString, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime startTime))
                    return RedirectToPage("/Dashboard");

                var questions = JsonSerializer.Deserialize<List<Question>>(questionsJson) ?? new List<Question>();
                var answers = !string.IsNullOrEmpty(answersJson)
                    ? JsonSerializer.Deserialize<Dictionary<int, string>>(answersJson) ?? new()
                    : new Dictionary<int, string>();

                int correctCount = 0, wrongCount = 0, skippedCount = 0;
                foreach (var question in questions)
                {
                    if (answers.ContainsKey(question.Id) && !string.IsNullOrEmpty(answers[question.Id]))
                    {
                        if (answers[question.Id].Equals(question.CorrectAnswer, StringComparison.OrdinalIgnoreCase))
                            correctCount++;
                        else
                            wrongCount++;
                    }
                    else
                    {
                        skippedCount++;
                    }
                }

                var totalQuestions = questions.Count;
                var score = totalQuestions > 0 ? (decimal)correctCount / totalQuestions * 100 : 0;
                var timeTaken = DateTime.Now - startTime; // ALWAYS a valid TimeSpan

                var examResult = new ExamResult
                {
                    UserId = userId,
                    ExamName = ExamName,
                    TotalQuestions = totalQuestions,
                    CorrectAnswers = correctCount,
                    WrongAnswers = wrongCount,
                    SkippedAnswers = skippedCount,
                    Score = Math.Round(score, 1),
                    TimeTaken = timeTaken,
                    CompletedAt = DateTime.Now
                };

                _context.ExamResults.Add(examResult);
                await _context.SaveChangesAsync();

                foreach (var question in questions)
                {
                    var userAnswer = new UserAnswer
                    {
                        UserId = userId,
                        QuestionId = question.Id,
                        ExamResultId = examResult.Id,
                        SelectedAnswer = answers.ContainsKey(question.Id) ? answers[question.Id] : string.Empty,
                        IsCorrect = answers.ContainsKey(question.Id) && answers[question.Id].Equals(question.CorrectAnswer, StringComparison.OrdinalIgnoreCase),
                        AnsweredAt = DateTime.Now
                    };

                    _context.UserAnswers.Add(userAnswer);
                }

                await _context.SaveChangesAsync();

                HttpContext.Session.Remove(QuestionsSessionKey);
                HttpContext.Session.Remove(AnswersSessionKey);
                HttpContext.Session.Remove(StartTimeSessionKey);

                return RedirectToPage("/Result", new { examResultId = examResult.Id });
            }
            catch
            {
                TempData["ErrorMessage"] = "An error occurred submitting your exam.";
                return RedirectToPage("/Dashboard");
            }
        }
    }
}