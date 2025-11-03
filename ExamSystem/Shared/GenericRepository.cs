using ExamSystem.Data.Context;
using ExamSystem.Shared.SharedInterfaces;
using ExamSystem.Shared.Specification;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ExamSystem.Shared
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        protected readonly ApplicationDbContext _dbcontext;

        public GenericRepository(ApplicationDbContext dbcontext)
        {
            this._dbcontext = dbcontext;
        }

        //public async Task<TEntity?> GetEntityByidWithSpecAsync(ISpecification<TEntity> spec)
        //{
        //    return await specificationEvaluator<TEntity>.GetQuey(_dbcontext.Set<TEntity>(), spec).FirstOrDefaultAsync();

        //}





        //public async Task<IEnumerable<TEntity>> GetAllWithSpecAsync(ISpecification<TEntity> spec)
        //{
        //    return await specificationEvaluator<TEntity>.GetQuey(_dbcontext.Set<TEntity>(), spec).ToListAsync();    
        //}


        public IQueryable<TEntity> GetAll()
        {
            return _dbcontext.Set<TEntity>().AsQueryable();
        }

        public async Task<TEntity?> GetByIdAsync(Guid id)
        {
            return await _dbcontext.Set<TEntity>().FindAsync(id);

        }

        public async Task<TEntity?> GetByIdWithIncludeAsync(Guid id, params Expression<Func<TEntity, object>>[] includes) //params لدالة تقدر تستقبل عدد غير محدود من القيم
        {
            IQueryable <TEntity> Query =_dbcontext.Set<TEntity>();

            foreach (var includeFunc in includes)
            {
                Query = Query.Include(includeFunc);
            }
            return await Query.FirstOrDefaultAsync(e => EF.Property<Guid>(e, "Id") == id);

        }


        public async Task AddAsync(TEntity entity)
        {
             await _dbcontext.Set<TEntity>().AddAsync(entity);
        }

        public  Task UpdateAsync(TEntity entity)
        {
            
             _dbcontext.Set<TEntity>().Update(entity);

            return Task.CompletedTask;
        }

        public Task DeleteAsync(TEntity entity)
        {
            _dbcontext.Set<TEntity>().Remove(entity);
            return Task.CompletedTask;
        }

        //public async Task<int> CountAsync(ISpecification<TEntity> spec)
        //{

        //    return  await specificationEvaluator<TEntity>.GetQuey(_dbcontext.Set<TEntity>(), spec).CountAsync();

        //}


        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return await _dbcontext.Set<TEntity>().AnyAsync(predicate);
        }


        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _dbcontext.SaveChangesAsync(cancellationToken);
        }
    }
}
