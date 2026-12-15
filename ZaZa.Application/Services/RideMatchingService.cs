using ZaZa.Application.Interfaces;
using ZaZa.Core.Entities;

namespace ZaZa.Application.Services
{
    public class RideMatchingService
    {
        private readonly IRideOfferRepository _rideOfferRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDriverRepository _driverRepository;

        public RideMatchingService(
            IRideOfferRepository rideOfferRepository, 
            IUnitOfWork unitOfWork
            ,IDriverRepository driverRepository)
        {
            _rideOfferRepository = rideOfferRepository;
            _unitOfWork = unitOfWork;
            _driverRepository = driverRepository;
        }

        public async Task<Guid> OfferRideToNearestDriverAsync(RideOffer rideOffer)
        {
            Driver? driver = await 
                FindNearestAvailableDriverAsync(rideOffer.Ride);

            if(driver is null)
            {
                throw new InvalidOperationException("No available drivers found.");
            }

            rideOffer.DriverId = driver.Id;

            await _rideOfferRepository.AddAsync(rideOffer);
            await _unitOfWork.SaveChangesAsync();
            return rideOffer.Id;
        }

        private double CalculateDistanceKm(
                    decimal driverLatitude,
                    decimal driverLongitude,
                    decimal pickupLatitude,
                    decimal pickupLongitude)
        {
            const double earthRadiusKm = 6371;

            double lat1 = (double)driverLatitude * Math.PI / 180;
            double lat2 = (double)pickupLatitude * Math.PI / 180;

            double deltaLat = lat2 - lat1;
            double deltaLon = ((double)pickupLongitude - (double)driverLongitude) * Math.PI / 180;

            double a = Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
                       Math.Cos(lat1) * Math.Cos(lat2) *
                       Math.Sin(deltaLon / 2) * Math.Sin(deltaLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return earthRadiusKm * c;
        }

        public async Task<Driver?> FindNearestAvailableDriverAsync(Ride ride)
        {
            List<Driver> drivers = await _driverRepository
                .GetAvailableDriversWithoutPendingOffersAsync();

            return drivers
                .OrderBy(d => CalculateDistanceKm(
                    d.CurrentLatitude!.Value,
                    d.CurrentLongitude!.Value,
                    ride.PickupLatitude,
                    ride.PickupLongitude))
                .FirstOrDefault();
        }
    }
}
