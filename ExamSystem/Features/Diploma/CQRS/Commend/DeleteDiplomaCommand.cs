using MediatR;

namespace ExamSystem.Features.Diploma.CQRS.Commend
{
    public class DeleteDiplomaCommand : IRequest
    {
        public Guid Id { get; set; }
        public bool IsDeleted { get; set; }
        public DeleteDiplomaCommand(Guid id)
        {
            Id = id;
        }
    }
}
