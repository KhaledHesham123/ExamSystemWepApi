
using ExamSystem.Features.Quiz.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Features.Exam.Configuration
{
    public class QuizAttemptConfiguration : IEntityTypeConfiguration<QuizAttempt>
    {
        public void Configure(EntityTypeBuilder<QuizAttempt> builder)
        {
            builder.HasKey(qa => new { qa.QuizId, qa.StudentId });

            builder.HasOne(qa => qa.Quiz)
                   .WithMany(q => q.QuizAttempts)   
                   .HasForeignKey(qa => qa.QuizId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(qa => qa.Student)
                   .WithMany(s => s.QuizAttempts)   
                   .HasForeignKey(qa => qa.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }



}
