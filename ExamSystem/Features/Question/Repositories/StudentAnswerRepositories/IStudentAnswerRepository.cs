namespace ExamSystem.Features.Question.Repositories.StudentAnswerRepositories;

using ExamSystem.Shared.SharedInterfaces;
using StudentAnswerEntity = ExamSystem.Features.Quiz.Model.StudentAnswer; // ← alias صحيح للكلاس StudentAnswer



public interface IStudentAnswerRepository: IGenericRepository<StudentAnswerEntity>
{

}
