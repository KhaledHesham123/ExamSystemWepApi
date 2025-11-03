using System.Text.RegularExpressions;
using ExamSystem.Data.Context;
using ExamSystem.Features;
using ExamSystem.Features.Diploma.CQRS.Commend;
using ExamSystem.Features.Diploma.Dtos;
using ExamSystem.Features.Diploma.Infrastructure;
using ExamSystem.Shared;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;

namespace ExamSystem.Features.Diploma.CQRS.Handlers
{
    public class CreateDiplomaHandler : IRequestHandler<CreateDiplomaCommand, DiplomaReadDto>
    {

        private readonly IGenericRepository<Diploma.Model.Diploma> _repo;
        private readonly IFileStorageService _filestorage;

        public CreateDiplomaHandler(IGenericRepository<Diploma.Model.Diploma> repo , IFileStorageService fileStorage)
        {
            _repo = repo;
            _filestorage = fileStorage;
        }


        public async Task<DiplomaReadDto> Handle(CreateDiplomaCommand request, CancellationToken cancellationToken)
        {

            ValidateRequest(request);

            string iconUrl = await _filestorage.SaveFileAsync(request.IconFile, "diplomas", cancellationToken);

            //var imagePath = SaveBase64Image(request.Diploma.IconFile);


            var diploma = new ExamSystem.Features.Diploma.Model.Diploma
            {
                Id = Guid.NewGuid() ,
                Name = request.Name,
                IconUrl = iconUrl ,
                CreatedAt = DateTime.UtcNow,
            };

            await _repo.AddAsync(diploma);
            await _repo.SaveChangesAsync(cancellationToken);

            return new DiplomaReadDto
            {
                Id = diploma.Id,
                Name = diploma.Name,
                IconUrl = diploma.IconUrl,
                CreatedAt = diploma.CreatedAt
            };


        }

        private void ValidateRequest(CreateDiplomaCommand request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ValidationException("Name is required.");

            if (request.Name.Length < 3 || request.Name.Length > 20)
                throw new ValidationException("Title must be between 3 and 20 characters.");

            if (!Regex.IsMatch(request.Name, @"^[a-zA-Z\s]+$"))
                throw new ValidationException("Title must contain only letters and spaces.");

            if (request.IconFile == null || request.IconFile.Length == 0)
                throw new ValidationException("Icon file is required.");
        }

        //private string SaveImageLocally(IFormFile file)
        //{
        //    if (file == null || file.Length == 0)
        //        return null;

        //    // إنشاء مسار الحفظ داخل wwwroot/images/diplomas
        //    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "diplomas");

        //    if (!Directory.Exists(folderPath))
        //        Directory.CreateDirectory(folderPath);

        //    // اسم الملف (مثلاً timestamp)
        //    var fileName = $"{Guid.NewGuid()}_{file.FileName}";
        //    var fullPath = Path.Combine(folderPath, fileName);

        //    using (var stream = new FileStream(fullPath, FileMode.Create))
        //    {
        //        file.CopyTo(stream);
        //    }

        //    // بنرجع المسار النسبي عشان نخزنه في الداتابيز
        //    return $"/images/diplomas/{fileName}";
        //}



        //private string SaveBase64Image(string base64)
        //{
        //    if (string.IsNullOrEmpty(base64))
        //        return null;

        //    var bytes = Convert.FromBase64String(base64);
        //    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "diplomas");
        //    if (!Directory.Exists(folderPath))
        //        Directory.CreateDirectory(folderPath);

        //    var fileName = $"{Guid.NewGuid()}.png";
        //    var filePath = Path.Combine(folderPath, fileName);
        //    File.WriteAllBytes(filePath, bytes);

        //    return $"/images/diplomas/{fileName}";
        //}



    }
}
