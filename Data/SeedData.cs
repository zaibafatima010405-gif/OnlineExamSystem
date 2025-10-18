using System;
using System.Linq;
using OnlineExamSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace OnlineExamSystem.Data
{
    /// <summary>
    /// Seeds the database with initial data for testing.
    /// Call SeedData.Initialize(context) from Program.cs after creating the DbContext.
    /// </summary>
    public static class SeedData
    {
        public static void Initialize(ExamDbContext context)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // If there is already data, skip seeding
            if (context.Users.Any() || context.Questions.Any())
            {
                return;
            }

            // Seed Users
            var users = new User[]
            {
                new User { Username = "student1", Password = "password123", FullName = "Alex Johnson", Email = "alex@example.com" },
                new User { Username = "student2", Password = "password123", FullName = "Priya Sharma", Email = "priya@example.com" },
                new User { Username = "admin",     Password = "admin123",  FullName = "Administrator", Email = "admin@example.com" }
            };

            context.Users.AddRange(users);
            context.SaveChanges();

            // Seed Questions (10 sample questions for Advanced Web Technologies)
            var questions = new Question[]
            {
                new Question
                {
                    Text = "Which of the following is NOT a key feature of responsive web design?",
                    OptionA = "Flexible grid layouts using relative units like percentages",
                    OptionB = "Media queries adapting to different screen widths",
                    OptionC = "Fixed layout width for mobile compatibility",
                    OptionD = "Flexible images and media using max-width property",
                    CorrectAnswer = "C",
                    Subject = "Advanced Web Technologies",
                    Points = 2
                },
                new Question
                {
                    Text = "What does CSS stand for?",
                    OptionA = "Computer Style Sheets",
                    OptionB = "Creative Style Sheets",
                    OptionC = "Cascading Style Sheets",
                    OptionD = "Colorful Style Sheets",
                    CorrectAnswer = "C",
                    Subject = "Advanced Web Technologies",
                    Points = 1
                },
                new Question
                {
                    Text = "Which HTML5 element is used to define navigation links?",
                    OptionA = "<navigation>",
                    OptionB = "<nav>",
                    OptionC = "<navigate>",
                    OptionD = "<menu>",
                    CorrectAnswer = "B",
                    Subject = "Advanced Web Technologies",
                    Points = 1
                },
                new Question
                {
                    Text = "What is the purpose of the 'viewport' meta tag in HTML?",
                    OptionA = "To set the page title",
                    OptionB = "To control the page's dimensions and scaling for different devices",
                    OptionC = "To link external stylesheets",
                    OptionD = "To define page keywords",
                    CorrectAnswer = "B",
                    Subject = "Advanced Web Technologies",
                    Points = 2
                },
                new Question
                {
                    Text = "Which JavaScript method is used to add an element to the end of an array?",
                    OptionA = "append()",
                    OptionB = "add()",
                    OptionC = "push()",
                    OptionD = "insert()",
                    CorrectAnswer = "C",
                    Subject = "Advanced Web Technologies",
                    Points = 1
                },
                new Question
                {
                    Text = "What does AJAX stand for?",
                    OptionA = "Asynchronous JavaScript and XML",
                    OptionB = "Advanced JavaScript and XHTML",
                    OptionC = "Asynchronous Java and XML",
                    OptionD = "Advanced JSON and XML",
                    CorrectAnswer = "A",
                    Subject = "Advanced Web Technologies",
                    Points = 1
                },
                new Question
                {
                    Text = "Which CSS property is used to change the text color of an element?",
                    OptionA = "text-color",
                    OptionB = "font-color",
                    OptionC = "color",
                    OptionD = "text-style",
                    CorrectAnswer = "C",
                    Subject = "Advanced Web Technologies",
                    Points = 1
                },
                new Question
                {
                    Text = "What is the correct way to include an external JavaScript file?",
                    OptionA = "<script href='script.js'>",
                    OptionB = "<script src='script.js'>",
                    OptionC = "<javascript src='script.js'>",
                    OptionD = "<js src='script.js'>",
                    CorrectAnswer = "B",
                    Subject = "Advanced Web Technologies",
                    Points = 1
                },
                new Question
                {
                    Text = "Which HTTP method is used to send form data that should not be visible in the URL?",
                    OptionA = "GET",
                    OptionB = "POST",
                    OptionC = "PUT",
                    OptionD = "DELETE",
                    CorrectAnswer = "B",
                    Subject = "Advanced Web Technologies",
                    Points = 1
                },
                new Question
                {
                    Text = "What is the purpose of the z-index property in CSS?",
                    OptionA = "To set the font size",
                    OptionB = "To control the stacking order of elements",
                    OptionC = "To set the width of an element",
                    OptionD = "To change the opacity",
                    CorrectAnswer = "B",
                    Subject = "Advanced Web Technologies",
                    Points = 2
                }
            };

            context.Questions.AddRange(questions);
            context.SaveChanges();

            // Seed a sample ExamResult for the first user
            var sampleResult = new ExamResult
            {
                UserId = context.Users.First().Id,
                ExamName = "Advanced Web Technologies - Practice Test",
                TotalQuestions = questions.Length,
                CorrectAnswers = 8,
                WrongAnswers = 2,
                SkippedAnswers = 0,
                Score = 80.0m,
                TimeTaken = TimeSpan.FromMinutes(25),
                CompletedAt = DateTime.Now.AddDays(-1)
            };

            context.ExamResults.Add(sampleResult);
            context.SaveChanges();
        }
    }
}