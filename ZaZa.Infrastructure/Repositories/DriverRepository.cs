using Microsoft.EntityFrameworkCore;
using ZaZa.Application.Interfaces;
using ZaZa.Core.Entities;
using ZaZa.Infrastructure.Data;
using ZaZa.Core.Enums;

namespace ZaZa.Infrastructure.Repositories
{
    public class DriverRepository : IDriverRepository
    {
        private readonly ZaZaDbContext _context;
        public DriverRepository(ZaZaDbContext context)
        {
            _context = context;
        }

        public async Task<List<Driver>> GetAvailableDriversAsync()
        {
            return await _context.Drivers
                .Where(d => d.Status == Core.Enums.DriverStatus.Available)
                .ToListAsync();
        }

        public async Task<List<Driver>> GetAvailableDriversWithoutPendingOffersAsync()
        {
                return await _context.Drivers
                    .Where(d => d.Status == Core.Enums.DriverStatus.Available &&
                                !d.RideOffers.Any(ro => ro.Status == RideOfferStatus.Pending))
                    .ToListAsync();
        }

        public async Task<Driver?> GetDriverByIdAsync(Guid driverId)
        {
            return await _context.Drivers.FindAsync(driverId);
        }
    }
}
