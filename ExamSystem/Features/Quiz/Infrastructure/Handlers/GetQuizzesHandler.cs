using ExamSystem.Data.Context;

using ExamSystem.Features.Quiz.CQRS.Queries;



//using ExamSystem.Features.Exam.Dtos.Quiz;
//using MediatR;
//using Microsoft.EntityFrameworkCore;

//namespace ExamSystem.Features.Exam.Infrastructure.Handlers
//{
//    public class GetQuizzesHandler : IRequestHandler<GetQuizzesQuery, List<QuizDto>>
//    {
//        private readonly ApplicationDbContext _context;

//        public GetQuizzesHandler(ApplicationDbContext context)
//        {
//            _context = context;
//        }
//        public async Task<List<QuizDto>> Handle(GetQuizzesQuery request, CancellationToken cancellationToken)
//        {
//            return await _context.Quizzes
//                .Where(q => q.DiplomaId == request.DiplomaId)
//                .Select(q => new QuizDto { Id = q.Id, Title = q.Title, DiplomaId = q.DiplomaId })
//                .ToListAsync();
//        }
//    }
//}
