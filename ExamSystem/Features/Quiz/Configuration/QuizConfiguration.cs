

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Features.Quiz.Configuration
{
    public class QuizConfiguration : IEntityTypeConfiguration<Model.Quiz>
    {
        public void Configure(EntityTypeBuilder<Model.Quiz> builder)
        {
            builder.HasOne(q => q.Diploma)
                   .WithMany(d => d.Quizzes)  
                   .HasForeignKey(q => q.DiplomaId);
        }
    }

}

