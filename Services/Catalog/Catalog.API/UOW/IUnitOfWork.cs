namespace Catalog.API.UOW
{
    public interface IUnitOfWork
    {
        Task<bool> SaveChangesAsync();
    }
}
