using ExamSystem.Features.Quiz.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Features.Question.Configuration.QuestionConf
{
    public class QuestionConfiguration : IEntityTypeConfiguration<Quiz.Model.Question>
    {
        public void Configure(EntityTypeBuilder<Quiz.Model.Question> builder)
        {
            builder.HasOne(q => q.Quiz)
       .WithMany(qz => qz.Questions)   
       .HasForeignKey(q => q.QuizId);



        }
    }
}
