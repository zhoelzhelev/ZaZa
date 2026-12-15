using ZaZa.Application.Interfaces;

namespace ZaZa.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ZaZaDbContext _context;

        public UnitOfWork(ZaZaDbContext context)
        {
            _context = context;
        }
        public Task<int> SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}
