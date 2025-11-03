using Microsoft.EntityFrameworkCore;
using ExamSystem.Data.Context;
using ExamSystem.Features.Quiz.CQRS.Queries;
using ExamSystem.Features.Quiz.DTOS;
using ExamSystem.Features.Quiz.Model;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;

namespace ExamSystem.Features.Exam.Infrastructure.Handlers
{
    public class GetAnswerSummaryHandler : IRequestHandler<GetAnswerSummaryQuery, List<QuizAttemptSummaryDto>>
    {
        private readonly IGenericRepository<QuizAttempt> _repo;

        public GetAnswerSummaryHandler(IGenericRepository<QuizAttempt> repo)
        {
            _repo = repo;
        }

        public async Task<List<QuizAttemptSummaryDto>> Handle(GetAnswerSummaryQuery request, CancellationToken cancellationToken)
        {
            var query = _repo.GetAll()
                .Include(qa => qa.Quiz)
                    .ThenInclude(q => q.Diploma)
                .AsNoTracking()
                .Where(qa => qa.StudentId == request.StudentId && !qa.IsDeleted);

            if (request.QuizId != null)
                query = query.Where(qa => qa.QuizId == request.QuizId);



            var list = await query
                .OrderByDescending(qa => qa.CompletedAt)
                .Select(qa => new QuizAttemptSummaryDto
                {
                    Id = qa.QuizId,
                    ExamTitle = qa.Quiz.Title,
                    Icon = qa.Quiz.IconUrl,
                    Score = qa.Score,
                    TotalQuestions = qa.TotalQuestions,
                    DateOfAnswer = qa.CompletedAt,
                    Category = qa.Quiz.Diploma != null ? qa.Quiz.Diploma.Name : ""
                })
                .ToListAsync(cancellationToken);

            return list;
        }
    }
}
