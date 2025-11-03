using ExamSystem.Data.Context;
using ExamSystem.Features.Diploma.CQRS.Queries;
using ExamSystem.Features.Diploma.Dtos;
using ExamSystem.Shared;
using ExamSystem.Shared.SharedInterfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ExamSystem.Features.Diploma.CQRS.Handlers
{
    
    public class GetDiplomasHandler : BaseQueryHandler , IRequestHandler<GetDiplomasQuery, PaginatedListDto<DiplomaDto>>
    {
        private readonly IGenericRepository<Diploma.Model.Diploma> _repo;

        public GetDiplomasHandler(IGenericRepository<Diploma.Model.Diploma> repo)
        {
            _repo = repo;
        }



        public async Task<PaginatedListDto<DiplomaDto>> Handle(GetDiplomasQuery request, CancellationToken cancellationToken)
        {
            ValidatePagination(request.PageNumber, request.PageSize);

            var q = _repo.GetAll().AsNoTracking();

            q = ApplySearch(q, request.Search, d => d.Name);

            q = ApplySorting(
     q,
     request.SortBy ?? "createdAt",
     request.SortDir ?? "desc",
     d => d.CreatedAt,
     new Dictionary<string, Expression<Func<Diploma.Model.Diploma, object>>>
     {
        { "name", d => d.Name }
     }
 );

            var total = await q.CountAsync(cancellationToken);

            q = ApplyPagination(q, request.PageNumber, request.PageSize);

            var items = await q.Select(d => new DiplomaDto
            {
                Id = d.Id,
                Title = d.Name,
                IconUrl = d.IconUrl,
                CreatedAt = d.CreatedAt
            }).ToListAsync(cancellationToken);


            return new PaginatedListDto<DiplomaDto>
            {
                Items = items,
                TotalCount = total,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };


        }
    }
}
