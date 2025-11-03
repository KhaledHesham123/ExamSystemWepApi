using ExamSystem.Features.Quiz.Dtos.Quiz;
using ExamSystem.Features.Quiz.DTOS.Quiz;
using MediatR;

namespace ExamSystem.Features.Quiz.CQRS.Commands
{
    public record CreateQuizCommand(CreateQuizDto quizDto):IRequest<RetrunCreateQuizDto>;
    
}
