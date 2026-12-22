using Clinecal_Managment.Entities;
using System.Linq.Expressions;

namespace Clinecal_Managment.Repositry.Interface
{
    public interface IGenaricRepositry<TEntity> where TEntity : BaseEntity
    {
        public Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct);
        public Task<TEntity> FirstOrDeafultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct);
        public Task<bool> AddAsync(TEntity entity, CancellationToken ct);
        public Task<bool> UpdateAsync(TEntity entity, CancellationToken ct);
        public Task<bool> DeleteAsync(TEntity entity, CancellationToken ct);
        public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct);

    }
}
