using ExamSystem.Features.Quiz.DTOS.Quiz;
using MediatR;

namespace ExamSystem.Features.Quiz.CQRS.Commands
{
    public record EditQuizCommand(Guid Id,EditQuizDto editQuiz):IRequest<RetrunCreateQuizDto>;
    
}
