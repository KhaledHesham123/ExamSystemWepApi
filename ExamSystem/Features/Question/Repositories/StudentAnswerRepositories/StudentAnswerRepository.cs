namespace ExamSystem.Features.Question.Repositories.StudentAnswerRepositories;

using ExamSystem.Data.Context;
using ExamSystem.Shared;
using StudentAnswerEntity = ExamSystem.Features.Quiz.Model.StudentAnswer; // ← alias صحيح للكلاس StudentAnswer


public class StudentAnswerRepository: GenericRepository<StudentAnswerEntity>, IStudentAnswerRepository
{
    public StudentAnswerRepository(ApplicationDbContext applicationDb) : base(applicationDb)
    {
    }

}
