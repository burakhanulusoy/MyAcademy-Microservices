using Catalog.API.Entities;
using Catalog.API.Settings;

namespace Catalog.API.Repositories.ProductRepositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(IDatabaseSettings settings) : base(settings)
        {
        }
    }
}
