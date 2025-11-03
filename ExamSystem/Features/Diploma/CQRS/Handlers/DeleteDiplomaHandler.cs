using ExamSystem.Data.Context;
using ExamSystem.Features.Diploma.CQRS.Commend;
using ExamSystem.Features.Diploma.Infrastructure;
using ExamSystem.Features.Quiz.Model;
using ExamSystem.Shared;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Features.Diploma.CQRS.Handlers
{
    public class DeleteDiplomaHandler : IRequestHandler<DeleteDiplomaCommand>
    {
        private readonly IGenericRepository<Diploma.Model.Diploma> _repo;
        private readonly IFileStorageService _fileStorageService;

        public DeleteDiplomaHandler(IGenericRepository<Diploma.Model.Diploma> repo, IFileStorageService fileStorageService)
        {
            _repo = repo;
            _fileStorageService = fileStorageService;
        }

        public async Task<Unit> Handle(DeleteDiplomaCommand request, CancellationToken cancellationToken)
        {
            var diploma = await _repo
                .GetAll()
                .Include(d => d.Quizzes)
                    .ThenInclude(q => q.Questions)
                        .ThenInclude(ques => ques.AnswerOptions)
                .Include(d => d.Quizzes)
                    .ThenInclude(q => q.QuizAttempts)
                        .ThenInclude(a => a.StudentAnswers)
                .FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

            if (diploma == null)
            {
                throw new NotFoundException("Diploma Not Found !!");
            }

            diploma.IsDeleted = true;

            // soft delete quizzes
            foreach (var quiz in diploma.Quizzes)
            {
                quiz.IsDeleted = true;

                // soft delete questions + answer options
                foreach (var question in quiz.Questions)
                {
                    question.IsDeleted = true;

                    foreach (var option in question.AnswerOptions)
                        option.IsDeleted = true;
                }

                
                // soft delete attempts + student answers
                foreach (var attempt in quiz.QuizAttempts)
                {
                    attempt.IsDeleted = true;

                    foreach (var sa in attempt.StudentAnswers)
                        sa.IsDeleted = true;
                }
            }


            await _repo.DeleteAsync(diploma);
            await _repo.SaveChangesAsync(cancellationToken);

            if (!string.IsNullOrWhiteSpace(diploma.IconUrl))
            {
                try
                {
                    await _fileStorageService.DeleteFileAsync(diploma.IconUrl, cancellationToken);
                }
                catch
                {

                }
            }

            return Unit.Value;


        }

        Task IRequestHandler<DeleteDiplomaCommand>.Handle(DeleteDiplomaCommand request, CancellationToken cancellationToken)
        {
            return Handle(request, cancellationToken);
        }
    }
}
