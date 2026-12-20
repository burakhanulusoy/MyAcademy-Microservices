using Catalog.API.Entities;
using Catalog.API.Settings;

namespace Catalog.API.Repositories.CategoryRepositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(IDatabaseSettings settings) : base(settings)
        {
        }
    }
}
