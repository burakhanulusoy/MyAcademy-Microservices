using Catalog.API.Entities.Common;
using Catalog.API.Settings;
using MongoDB.Driver;

namespace Catalog.API.Repositories
{
    public class GenericRepository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
    {

        private readonly IMongoCollection<TEntity> _mongoCollection;
        public GenericRepository(IDatabaseSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);

            var database = client.GetDatabase(settings.DatabaseName);

            _mongoCollection = database.GetCollection<TEntity>(typeof(TEntity).Name.ToLowerInvariant());//dilden bağimzsiz.

        }

        public async Task CreateAsync(TEntity entity)
        {
            await _mongoCollection.InsertOneAsync(entity);
        }

        public async Task DeleteAsync(string Id)
        {
            await _mongoCollection.DeleteOneAsync(x => x.Id == Id);
        }

        public async Task<List<TEntity>> GetAllAsync()
        {
            return await _mongoCollection.Find(x => true).ToListAsync();
        }

        public async Task<TEntity> GetByIdAsync(string Id)
        {
            return await _mongoCollection.Find(x => x.Id == Id).FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(TEntity entity)
        {
            await _mongoCollection.FindOneAndReplaceAsync(x => x.Id == entity.Id, entity);
        }
    }
}
