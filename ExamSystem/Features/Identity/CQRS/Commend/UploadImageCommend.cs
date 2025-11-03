using MediatR;

namespace ExamSystem.Features.Identity.CQRS.Commend
{
    public record UploadImageCommend(Guid id, IFormFile File) : IRequest<string>;
    
    
}
