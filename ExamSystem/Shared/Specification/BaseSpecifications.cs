using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace ExamSystem.Shared.Specification
{
    public class BaseSpecifications<TEntitty> :ISpecification<TEntitty> where TEntitty : BaseEntity
    {
        public Expression<Func<TEntitty, bool>> _Criteria { get; set; } = null;
        public List<Expression<Func<TEntitty, object>>> _includes { get; set; } = new List<Expression<Func<TEntitty, object>>>();
        public List<Func<IQueryable<TEntitty>, IIncludableQueryable<TEntitty, object>>> _Thenincludes { get; set; } = new List<Func<IQueryable<TEntitty>, IIncludableQueryable<TEntitty, object>>>();
        public Expression<Func<TEntitty, object>> _OrderBy { get; set; } = null;

        public Expression<Func<TEntitty, object>> _OrderByDesc { get; set; } = null;

        public BaseSpecifications()
        {

        }
        public BaseSpecifications(Expression<Func<TEntitty, bool>> Creiteria)
        {
            _Criteria = Creiteria;

        }
    }
}
