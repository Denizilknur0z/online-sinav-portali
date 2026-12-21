using ExamPortal.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExamPortal.Data
{
    // Brings the Identity tables (user, role) ready-made; we add the exam tables
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseEnrollment> CourseEnrollments { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<ExamAssignment> ExamAssignments { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Attempt> Attempts { get; set; }
        public DbSet<Answer> Answers { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Cascade delete is off for these relations so history is never deleted by accident
            builder.Entity<Course>().HasOne(c => c.Teacher).WithMany().HasForeignKey(c => c.TeacherId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<CourseEnrollment>().HasOne(e => e.Student).WithMany().HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<ExamAssignment>().HasOne(a => a.Student).WithMany().HasForeignKey(a => a.StudentId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Exam>().HasOne(e => e.Course).WithMany(c => c.Exams).HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Attempt>().HasOne(a => a.Exam).WithMany().HasForeignKey(a => a.ExamId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Attempt>().HasOne(a => a.User).WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Answer>().HasOne(a => a.Question).WithMany().HasForeignKey(a => a.QuestionId).OnDelete(DeleteBehavior.NoAction);

            // Unique indexes: the same record cannot be created twice (double click, concurrent request)
            builder.Entity<Attempt>().HasIndex(a => new { a.ExamId, a.UserId }).IsUnique();
            builder.Entity<Answer>().HasIndex(a => new { a.AttemptId, a.QuestionId }).IsUnique();
            builder.Entity<CourseEnrollment>().HasIndex(e => new { e.CourseId, e.StudentId }).IsUnique();
            builder.Entity<ExamAssignment>().HasIndex(a => new { a.ExamId, a.StudentId }).IsUnique();
            builder.Entity<Course>().HasIndex(c => c.Code).IsUnique();
        }
    }
}
