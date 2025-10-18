using System;
using System.ComponentModel.DataAnnotations;

namespace OnlineExamSystem.Models
{
    /// <summary>
    /// Represents a single answer by a user to a specific question during an exam.
    /// </summary>
    public class UserAnswer
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int QuestionId { get; set; }

        [Required]
        public int ExamResultId { get; set; }

        // The option selected by the user: "A", "B", "C", "D" or empty if not answered
        [MaxLength(1)]
        public string SelectedAnswer { get; set; } = string.Empty;

        // Indicates whether the selected answer is correct
        public bool IsCorrect { get; set; }

        // When the answer was provided
        public DateTime AnsweredAt { get; set; } = DateTime.Now;

        // Navigation properties
        public User User { get; set; } = null!;
        public Question Question { get; set; } = null!;
        public ExamResult ExamResult { get; set; } = null!;
    }
}