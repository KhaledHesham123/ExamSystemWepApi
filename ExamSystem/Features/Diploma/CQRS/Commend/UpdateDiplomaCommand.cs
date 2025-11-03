using MediatR;
using ExamSystem.Features.Diploma.Dtos;
using Microsoft.AspNetCore.Http;


namespace ExamSystem.Features.Diploma.CQRS.Commend
{
    public class UpdateDiplomaCommand : IRequest<DiplomaDto>
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public IFormFile? Icon { get; set; }
    }
}
