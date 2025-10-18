using Microsoft.EntityFrameworkCore;
using OnlineExamSystem.Models;

namespace OnlineExamSystem.Data
{
    /// <summary>
    /// Database context for the Online Exam System
    /// </summary>
    public class ExamDbContext : DbContext
    {
        public ExamDbContext(DbContextOptions<ExamDbContext> options) : base(options)
        {
        }

        // DbSets for each model
        public DbSet<User> Users { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<ExamResult> ExamResults { get; set; }
        public DbSet<UserAnswer> UserAnswers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Username).IsUnique();
                entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
                entity.Property(u => u.Password).IsRequired().HasMaxLength(100);
                entity.Property(u => u.FullName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).HasMaxLength(100);
            });

            // Configure Question entity
            modelBuilder.Entity<Question>(entity =>
            {
                entity.HasKey(q => q.Id);
                entity.Property(q => q.Text).IsRequired();
                entity.Property(q => q.OptionA).IsRequired();
                entity.Property(q => q.OptionB).IsRequired();
                entity.Property(q => q.OptionC).IsRequired();
                entity.Property(q => q.OptionD).IsRequired();
                entity.Property(q => q.CorrectAnswer).IsRequired().HasMaxLength(1);
                entity.Property(q => q.Subject).HasMaxLength(100);
                entity.Property(q => q.Points).HasDefaultValue(1);
            });

            // Configure ExamResult entity
            modelBuilder.Entity<ExamResult>(entity =>
            {
                entity.HasKey(er => er.Id);
                entity.Property(er => er.ExamName).IsRequired().HasMaxLength(100);
                entity.Property(er => er.Score).HasColumnType("decimal(5,2)");

                // Foreign key relationship with User
                entity.HasOne(er => er.User)
                      .WithMany(u => u.ExamResults)
                      .HasForeignKey(er => er.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure UserAnswer entity
            modelBuilder.Entity<UserAnswer>(entity =>
            {
                entity.HasKey(ua => ua.Id);
                entity.Property(ua => ua.SelectedAnswer).HasMaxLength(1);

                // Foreign key relationships
                entity.HasOne(ua => ua.User)
                      .WithMany()
                      .HasForeignKey(ua => ua.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ua => ua.Question)
                      .WithMany(q => q.UserAnswers)
                      .HasForeignKey(ua => ua.QuestionId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ua => ua.ExamResult)
                      .WithMany(er => er.UserAnswers)
                      .HasForeignKey(ua => ua.ExamResultId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}