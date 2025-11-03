using ExamSystem.Features.Quiz.Model;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Features.Quiz.CQRS.Commands
{
    public record AddStudentAnswersCommand(IEnumerable<StudentAnswer> Answers) : IRequest<bool>;

    public class AddStudentAnswersCommandHandler : IRequestHandler<AddStudentAnswersCommand, bool>
    {
        private readonly IGenericRepository<StudentAnswer> repository;

        public AddStudentAnswersCommandHandler(IGenericRepository<StudentAnswer> repository)    
        {
            this.repository = repository;
        }
        public async Task<bool> Handle(AddStudentAnswersCommand request, CancellationToken cancellationToken)
        {
            foreach (var item in request.Answers)
            {
                if (item == null) continue;
                await repository.AddAsync(item);
                
            }
            var result = await repository.SaveChangesAsync(cancellationToken);

            return result > 0;


        }
    }
}
