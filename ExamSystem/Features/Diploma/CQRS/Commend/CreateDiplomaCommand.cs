using ExamSystem.Features.Diploma.Dtos;
using MediatR;

namespace ExamSystem.Features.Diploma.CQRS.Commend
{
    public class CreateDiplomaCommand : IRequest<DiplomaReadDto>
    {
        public string Name { get; set; }
        public IFormFile IconFile { get; set; }

        public DiplomaCreateDto Diploma { get; set; }

        public CreateDiplomaCommand(DiplomaCreateDto diploma)
        {
            Diploma = diploma;
        }
        public CreateDiplomaCommand(string name, IFormFile iconfile)
        {
            Name = name;
            IconFile = iconfile;
        }

        public CreateDiplomaCommand() { }




    }
}
