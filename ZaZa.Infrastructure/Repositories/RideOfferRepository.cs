using Microsoft.EntityFrameworkCore;
using ZaZa.Application.Interfaces;
using ZaZa.Core.Entities;
using ZaZa.Infrastructure.Data;
using ZaZa.Core.Enums;


namespace ZaZa.Infrastructure.Repositories
{
    public class RideOfferRepository : IRideOfferRepository
    {
        private readonly ZaZaDbContext _context;

        public RideOfferRepository(ZaZaDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(RideOffer rideOffer)
        {
            await _context.RideOffers.AddAsync(rideOffer);
        }

        public async Task<RideOffer?> GetByIdAsync(Guid rideOfferId)
        {
            return await _context.RideOffers
                .FindAsync(rideOfferId);
        }

        public async Task<RideOffer?> GetPendingOfferAsync(Guid rideId, Guid driverId)
        {
            return await _context.RideOffers
                .FirstOrDefaultAsync(ro => ro.RideId == rideId 
                && ro.DriverId == driverId 
                && ro.Status == RideOfferStatus.Pending);
        }
    }
}

        

  
