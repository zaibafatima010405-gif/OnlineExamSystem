using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineExamSystem.Models
{
    /// <summary>
    /// Represents the result of a completed exam.
    /// </summary>
    public class ExamResult
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public string ExamName { get; set; } = string.Empty;

        public int TotalQuestions { get; set; }

        public int CorrectAnswers { get; set; }

        public int WrongAnswers { get; set; }

        public int SkippedAnswers { get; set; }

        public decimal Score { get; set; } // Percentage score

        public TimeSpan TimeTaken { get; set; }

        public DateTime CompletedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public User User { get; set; } = null!;
        public ICollection<UserAnswer> UserAnswers { get; set; } = new List<UserAnswer>();
    }
}