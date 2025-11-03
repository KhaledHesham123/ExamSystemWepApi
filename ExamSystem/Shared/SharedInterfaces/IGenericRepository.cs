using ExamSystem.Shared.Specification;
using System.Linq.Expressions;

namespace ExamSystem.Shared.SharedInterfaces
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        //Task<IEnumerable<TEntity>> GetAllWithSpecAsync(ISpecification<TEntity> spec);

        //Task<TEntity?> GetEntityByidWithSpecAsync(ISpecification<TEntity> spec);

        IQueryable<TEntity> GetAll();   // يرجع Queryable مش Task
        Task<TEntity?> GetByIdAsync(Guid id);
        Task AddAsync(TEntity entity);
        Task UpdateAsync(TEntity entity);
        Task DeleteAsync(TEntity entity);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        //Task<int> CountAsync(ISpecification<TEntity> spec);

        Task<TEntity?> GetByIdWithIncludeAsync(Guid id, params Expression<Func<TEntity, object>>[] includes);


        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate);
    }
}
