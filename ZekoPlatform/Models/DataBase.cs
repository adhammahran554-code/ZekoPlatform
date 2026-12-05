
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ZekoPlatform.Models
{
    public class DataBase : IdentityDbContext<Accounts>
    {
        public DataBase(DbContextOptions<DataBase> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Prevent a student from taking the same exam more than once
            modelBuilder.Entity<ExamAttempts>()
                .HasIndex(a => new { a.ExamId, a.StudentUsername })
                .IsUnique();

            // Prevent duplicate answers for the same question in one attempt
            modelBuilder.Entity<StudentAnswers>()
                .HasIndex(a => new { a.ExamAttemptId, a.QuestionId })
                .IsUnique();

            // Exam -> Questions
            modelBuilder.Entity<Exams>()
                .HasMany(e => e.Questions)
                .WithOne(q => q.Exam)
                .HasForeignKey(q => q.ExamId)
                .OnDelete(DeleteBehavior.Cascade);

            // Questions -> Choices
            modelBuilder.Entity<Questions>()
                .HasMany(q => q.Choices)
                .WithOne(c => c.Question)
                .HasForeignKey(c => c.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            // StudentAnswers -> Questions
            // Prevent multiple cascade paths
            modelBuilder.Entity<StudentAnswers>()
                .HasOne(sa => sa.Question)
                .WithMany()
                .HasForeignKey(sa => sa.QuestionId)
                .OnDelete(DeleteBehavior.NoAction);
        }

        public DbSet<Accounts> accounts { get; set; }

        public DbSet<Exams> Exams { get; set; }

        public DbSet<Questions> Questions { get; set; }

        public DbSet<Choices> Choices { get; set; }

        public DbSet<ExamAttempts> ExamAttempts { get; set; }

        public DbSet<StudentAnswers> StudentAnswers { get; set; }
    }
}
