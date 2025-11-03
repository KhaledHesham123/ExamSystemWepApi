using ExamSystem.Features.Identity.Dtos;
using MediatR;

namespace ExamSystem.Features.Identity.CQRS.Queries
{
    public record GetProfileQuery(Guid Id):IRequest<GetProfileDto>
    {
    }
}
