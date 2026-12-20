using Catalog.API.Entities.Common;

namespace Catalog.API.Repositories
{
    public interface IRepository<TEntity> where TEntity : BaseEntity
    {
        Task<List<TEntity>> GetAllAsync();
        Task<TEntity> GetByIdAsync(string Id);
        Task CreateAsync(TEntity entity);
        Task DeleteAsync(string Id);
        Task UpdateAsync(TEntity entity);


    }
}
