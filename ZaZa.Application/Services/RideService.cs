using ZaZa.Application.DTOs.Rides;
using ZaZa.Application.Interfaces;
using ZaZa.Core.Entities;
using ZaZa.Core.Enums;

namespace ZaZa.Application.Services
{
    public class RideService
    {
        private readonly IRideRepository _rideRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDriverRepository _driverRepository;

        public RideService(IRideRepository rideRepository, 
            IUnitOfWork unitOfWork, 
            IDriverRepository driverRepository)
        {
            _rideRepository = rideRepository;
            _unitOfWork = unitOfWork;
            _driverRepository = driverRepository;
        }
        public async Task AcceptRideAsync(Guid rideId, Guid driverId)
        {

            Ride? ride = await _rideRepository
                .GetRideByIdAsync(rideId);

            Driver? driver = await _driverRepository
                .GetDriverByIdAsync(driverId);

            if (ride == null || driver == null)
            {
                throw new InvalidOperationException("Ride or driver not found.");
            }

            if (driver.Status != DriverStatus.Available)
            {
                throw new InvalidOperationException(
                    "Driver is not available.");
            }

            if (ride.Status != RideStatus.Requested)
            {
                throw new InvalidOperationException(
                    "This ride is already accepted.");
            }

            ride.DriverId = driverId;
            ride.Status = RideStatus.Accepted;
            ride.AcceptedAt = DateTime.UtcNow;


            driver.Status = DriverStatus.Busy;

            await _unitOfWork.SaveChangesAsync();

        }

        public async Task<RideResponseDTO> RequestRideAsync(
                         CreateRideRequestDTO request,
                         Guid passengerId)
        {
            Guid rideId = Guid.NewGuid();


            bool isInAnotherRide = await _rideRepository
         .IsPassengerInAnotherRideAsync(passengerId, rideId);

            if (isInAnotherRide)
            {
                throw new InvalidOperationException(
                    "Passenger is already in another ride.");
            }

            decimal distanceKm = (decimal)CalculateDistanceKm(
                request.PickupLatitude,
                request.PickupLongitude,
                request.DestinationLatitude,
                request.DestinationLongitude);

            Ride ride = new Ride
            {
                Id = rideId,
                PassengerId = passengerId,

                PickupAddress = request.PickupAddress,
                PickupLatitude = request.PickupLatitude,
                PickupLongitude = request.PickupLongitude,

                DestinationAddress = request.DestinationAddress,
                DestinationLatitude = request.DestinationLatitude,
                DestinationLongitude = request.DestinationLongitude,


                EstimatedFare = CalculateEstimatedFare(distanceKm),
                Status = RideStatus.Requested,
                RequestedAt = DateTime.UtcNow
            };

            await _rideRepository.AddAsync(ride);
            await _unitOfWork.SaveChangesAsync();

            return new RideResponseDTO
            {
                Id = ride.Id,
                PickupAddress = ride.PickupAddress,
                DestinationAddress = ride.DestinationAddress,
                EstimatedFare = ride.EstimatedFare,
                FinalFare = ride.FinalFare,
                Status = ride.Status,
                RequestedAt = ride.RequestedAt
            };

        }

        public async Task CompleteRideAsync(Guid rideId, 
            Guid driverId,
            decimal finalFare)
        {
            Ride? ride = await _rideRepository
                .GetRideByIdAsync(rideId);
            Driver? driver = await _driverRepository
                .GetDriverByIdAsync(driverId);
            if (ride == null)
            {
                throw new InvalidOperationException("Ride not found.");
            }
            if (driver == null)
            {
                throw new InvalidOperationException("Driver not found.");
            }
            if (ride.DriverId != driverId)
            {
                throw new InvalidOperationException("You are not authorized to complete this ride.");
            }
            if (ride.Status != RideStatus.InProgress)
            {
                throw new InvalidOperationException(
                    "This ride is not in progress.");
            }
            if (finalFare < 0)
            {
                throw new ArgumentException("Invalid final fare.");
            }

            ride.FinalFare = finalFare;
            ride.Status = RideStatus.Completed;
            ride.CompletedAt = DateTime.UtcNow;


            driver.Status = DriverStatus.Available;

            await _unitOfWork.SaveChangesAsync();
        }


        public async Task CancelRideAsync(Guid rideId,
            Guid passengerId)
        {
            Ride? ride = await _rideRepository
                .GetRideByIdAsync(rideId);

            if (ride == null)
            {
                throw new InvalidOperationException(
                    "Ride not found.");
            }

            if (ride.PassengerId != passengerId)
            {
                throw new InvalidOperationException(
                    "You are not authorized to cancel this ride.");
            }

            if (ride.Status == RideStatus.Completed ||
                ride.Status == RideStatus.Cancelled ||
                ride.Status == RideStatus.InProgress)
            {
                throw new InvalidOperationException(
                    "This ride cannot be cancelled.");
            }

            if (ride.DriverId.HasValue)
            {
                Driver? driver = await _driverRepository
                    .GetDriverByIdAsync(ride.DriverId.Value);

                if (driver == null)
                {
                    throw new InvalidOperationException(
                        "Driver not found.");
                }

                if (driver.Status != DriverStatus.Busy)
                {
                    throw new InvalidOperationException(
                        "Driver is not currently busy.");
                }

                driver.Status = DriverStatus.Available;
            }

            ride.Status = RideStatus.Cancelled;
            ride.CancelledAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();
        }


        public async Task StartRideAsync(Guid rideId, Guid driverId)
        {
            Ride? ride = await _rideRepository
                .GetRideByIdAsync(rideId);
            if (ride == null)
            {
                throw new InvalidOperationException("Ride not found.");
            }
            if(ride.DriverId != driverId)
            {
                throw new InvalidOperationException("You are not authorized to start this ride.");
            }
            if (ride.Status != RideStatus.Accepted)
            {
                throw new InvalidOperationException(
                    "This ride is not accepted yet.");
            }
            ride.Status = RideStatus.InProgress;
            ride.StartedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync();
        }

        private decimal CalculateEstimatedFare(decimal distanceKm)
        {
            const decimal baseFare = 2.00m;
            const decimal pricePerKm = 1.20m;

            return Math.Round(
                baseFare + (distanceKm * pricePerKm), 2);
        }

        private double CalculateDistanceKm(
                        decimal pickupLatitude,
                        decimal pickupLongitude,
                        decimal destinationLatitude,
                    decimal destinationLongitude)
        {
            const double earthRadiusKm = 6371;

            double lat1 = (double)pickupLatitude * Math.PI / 180;
            double lat2 = (double)destinationLatitude * Math.PI / 180;

            double deltaLat = lat2 - lat1;
            double deltaLon =
                ((double)destinationLongitude - (double)pickupLongitude)
                * Math.PI / 180;

            double a =
                Math.Pow(Math.Sin(deltaLat / 2), 2) +
                Math.Cos(lat1) * Math.Cos(lat2) *
                Math.Pow(Math.Sin(deltaLon / 2), 2);

            double c = 2 * Math.Atan2(
                Math.Sqrt(a),
                Math.Sqrt(1 - a));

            return earthRadiusKm * c;
        }
    }
}
