using ZaZa.Core.Entities;

namespace ZaZa.Application.Interfaces
{
    public interface IRideOfferRepository
    {
        Task AddAsync(RideOffer rideOffer);
        Task<RideOffer?> GetByIdAsync(Guid rideOfferId);
        Task<RideOffer?> GetPendingOfferAsync(Guid rideId, 
            Guid driverId);
    }
}
