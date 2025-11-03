
using ExamSystem.Features.Quiz.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Features.Question.Configuration.QuestionConf
{
    public class StudentAnswerConfiguration : IEntityTypeConfiguration<StudentAnswer>
    {
        public void Configure(EntityTypeBuilder<StudentAnswer> builder)
        {
            builder.HasOne(sa => sa.Question)
              .WithMany(q => q.StudentAnswers)   
              .HasForeignKey(sa => sa.QuestionId)
              .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(sa => sa.QuizAttempt)
                   .WithMany(qa => qa.StudentAnswers)   
                   .HasForeignKey(sa => new { sa.QuizId, sa.StudentId })
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
