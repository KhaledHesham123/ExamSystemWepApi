using MediatR;
using Microsoft.EntityFrameworkCore;
using ExamSystem.Features.Diploma.CQRS.Commend;
using ExamSystem.Features.Diploma.Dtos;
using System;
using ExamSystem.Data.Context;
using ExamSystem.Features.Diploma.Infrastructure;
using ExamSystem.Features.Identity.CQRS.commend.LogoutCommands;
using ExamSystem.Features.Identity.Model;
using ExamSystem.Shared.SharedInterfaces;
using ExamSystem.Shared;

namespace ExamSystem.Features.Diploma.CQRS.Handlers
{
    public class UpdateDiplomaHandler : IRequestHandler<UpdateDiplomaCommand, DiplomaDto>
    {
        private readonly IGenericRepository<Diploma.Model.Diploma> _repo;
        private readonly IFileStorageService _fileStorage;

        public UpdateDiplomaHandler(IGenericRepository<Diploma.Model.Diploma> repo, IFileStorageService fileStorage)
        {
            _repo = repo;
            _fileStorage = fileStorage;
        }
        public async Task<DiplomaDto> Handle(UpdateDiplomaCommand request, CancellationToken cancellationToken)
        {
            await ValidateRequestAsync(request, cancellationToken);

            var diploma = await _repo.GetByIdAsync(request.Id);

            if (diploma == null)
                throw new NotFoundException("Diploma not found.");

            string? oldIcon = diploma.IconUrl;

            if (request.Icon != null)
            {
                string newIconUrl = await _fileStorage.SaveFileAsync(request.Icon, "uploads/categories", cancellationToken);

                diploma.IconUrl = newIconUrl;
            }

            diploma.Name = request.Title;

            await _repo.UpdateAsync(diploma);
            await _repo.SaveChangesAsync(cancellationToken);

            if (request.Icon != null && !string.IsNullOrWhiteSpace(oldIcon))
            {
                try
                {
                    await _fileStorage.DeleteFileAsync(oldIcon, cancellationToken);
                }
                catch
                {

                }
            }

            return new DiplomaDto
            {
                Id = diploma.Id,
                Title = diploma.Name,
                IconUrl = diploma.IconUrl,
                CreatedAt = diploma.CreatedAt
            };



        }

        private async Task ValidateRequestAsync (UpdateDiplomaCommand request, CancellationToken cancellationToken)
        {
            if(string.IsNullOrWhiteSpace(request.Title))
                throw new ValidationException("Title is required.");

            if (request.Title.Length < 3 || request.Title.Length > 20)
                throw new ValidationException("Title must be between 3 and 20 characters.");

            if (!System.Text.RegularExpressions.Regex.IsMatch(request.Title, @"^[a-zA-Z\s]+$"))
                throw new ValidationException("Title must contain only letters and spaces.");

            var exists = await _repo
                .GetAll()
                .AnyAsync(d => d.Id != request.Id && d.Name == request.Title, cancellationToken);
            if (exists)
            {
                throw new InvalidOperationException("Another diploma with the same title already exists.");
            }
        }
        

    }
}
