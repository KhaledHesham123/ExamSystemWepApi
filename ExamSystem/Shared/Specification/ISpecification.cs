using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace ExamSystem.Shared.Specification
{
    public interface ISpecification<TEntitty> where TEntitty : BaseEntity
    {
        public Expression<Func<TEntitty, bool>> _Criteria { get; set; }

        public List<Expression<Func<TEntitty, object>>> _includes { get; set; }

        List<Func<IQueryable<TEntitty>, IIncludableQueryable<TEntitty, object>>> _Thenincludes { get; set; }

        Expression<Func<TEntitty, object>> _OrderBy { get; set; }
        Expression<Func<TEntitty, object>> _OrderByDesc { get; set; }

    }
}
