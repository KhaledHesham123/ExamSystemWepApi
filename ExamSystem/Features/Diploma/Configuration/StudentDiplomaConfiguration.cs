using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Features.Diploma.Configuration
{
    public class StudentDiplomaConfiguration : IEntityTypeConfiguration<Model.StudentDiploma>
    {
        public void Configure(EntityTypeBuilder<Model.StudentDiploma> builder)
        {
            builder.HasKey(sd => new { sd.DiplomaId, sd.StudentId });

            builder.HasOne(sd => sd.Diploma)
                   .WithMany(d => d.studentDiplomas)   
                   .HasForeignKey(sd => sd.DiplomaId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sd => sd.Student)
                   .WithMany(s => s.studentDiplomas)  
                   .HasForeignKey(sd => sd.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }

}

