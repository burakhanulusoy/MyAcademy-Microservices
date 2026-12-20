using Catalog.API.Context;

namespace Catalog.API.UOW
{
    public class UnitOfWork(AppDbContext context) : IUnitOfWork
    {
        public Task<bool> SaveChangesAsync()
        {
            throw new NotImplementedException();
        }
    }
}
