using ExamSystem.Features.Quiz.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Features.Question.Configuration.QuestionConf
{
    public class AnswerConfiguration : IEntityTypeConfiguration<AnswerOption>
    {
        public void Configure(EntityTypeBuilder<AnswerOption> builder)
        {
            builder.HasOne(a => a.Question)
                   .WithMany(q => q.AnswerOptions)   
                   .HasForeignKey(a => a.QuestionId);
        }


    }
}
