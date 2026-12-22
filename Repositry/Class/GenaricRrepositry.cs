using Clinecal_Managment.Entities;
using Clinecal_Managment.Repositry.Interface;
using Clinecal_Managment.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Clinecal_Managment.Repositry.Class
{
    public class GenaricRrepositry<TEntity> : IGenaricRepositry<TEntity> where TEntity : BaseEntity
    {
        private readonly ClinicDbContext _context;

        public GenaricRrepositry(ClinicDbContext context)
        {
            _context = context;
        }
        public async Task<bool> AddAsync(TEntity entity, CancellationToken ct)
        {
             _context.Set<TEntity>().Add(entity);
            return await SaveChangesAsync(ct) > 0;
            
        }

        public async Task<bool> DeleteAsync(TEntity entity, CancellationToken ct)
        {
            entity.IsDeleted = 1;
            entity.UpdatedAt = DateTime.Now;
            return await SaveChangesAsync(ct) > 0;


        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct)
        {
          return await _context.Set<TEntity>().AsNoTracking()
                .Where(m => m.IsDeleted == 0)
                .ToListAsync(ct);
        }

        public async Task<TEntity> FirstOrDeafultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct)
        {
           var entity = await  _context.Set<TEntity>()
                .Where(m=>m.IsDeleted == 0)
                .FirstOrDefaultAsync(predicate ,ct);
            return entity ?? null!;
            
        }

        public async Task<bool> UpdateAsync(TEntity entity, CancellationToken ct)
        {
            _context.Set<TEntity>().Update(entity);
           return await SaveChangesAsync(ct) > 0;
        }
        private async Task<int> SaveChangesAsync(CancellationToken ct) 
        {
            try
            {

              return await _context.SaveChangesAsync(ct);
            }
            catch (Exception)
            {
                return 0;
                

            }
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct)
        {
           return await _context.Set<TEntity>().Where(m=>m.IsDeleted == 0).AnyAsync(predicate, ct);

        }
    }
}
