using ExamSystem.Features.Diploma.Dtos;
using ExamSystem.Shared;
using MediatR;

namespace ExamSystem.Features.Diploma.CQRS.Queries
{
    public class GetDiplomasQuery : IRequest<PaginatedListDto<DiplomaDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; } = null;
        public string? SortBy { get; set; } = "createdAt";
        public string? SortDir { get; set; } = "desc";
    }
}
