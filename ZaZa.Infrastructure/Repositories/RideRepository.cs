using Microsoft.EntityFrameworkCore;
using ZaZa.Application.Interfaces;
using ZaZa.Core.Entities;
using ZaZa.Core.Enums;
using ZaZa.Infrastructure.Data;

namespace ZaZa.Infrastructure.Repositories
{
    public class RideRepository : IRideRepository
    {
        private readonly ZaZaDbContext _context;

        public RideRepository(ZaZaDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Ride ride)
        {
           await _context.Rides.AddAsync(ride);
        }

        public async Task DeleteAsync(Guid rideId)
        {
            Ride? ride = await _context.Rides.FindAsync(rideId);

            if(ride is not null)
            {
                _context.Rides.Remove(ride);
            }
        }

        public async Task<IEnumerable<Ride>> GetAllAsync()
        {
            return await _context.Rides
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Ride?> GetRideByIdAsync(Guid rideId)
        {
            Ride? ride = await _context.Rides.FindAsync(rideId);
            return ride;

        }

        public async Task<bool> IsPassengerInAnotherRideAsync(Guid passengerId, Guid rideId)
        {
            bool isInAnotherRide = await _context.Rides
                .AnyAsync(r => r.PassengerId == passengerId &&
                r.Id != rideId &&
                (r.Status == RideStatus.Requested || r.Status == RideStatus.Accepted
                || r.Status == RideStatus.DriverArriving || r.Status == RideStatus.InProgress));
            return isInAnotherRide;
        }

        public async Task<bool> IsRideAcceptedAsync(Guid rideId)
        {
            return await _context.Rides
                .AnyAsync(r => r.Id == rideId && 
                r.Status == RideStatus.Accepted);
        }

        public async Task UpdateAsync(Ride ride)
        {
            Ride? existingRide = await _context.Rides.FindAsync(ride.Id);
            if (existingRide is not null)
            {
                _context.Entry(existingRide).CurrentValues.SetValues(ride);
            }
        }
    }
}
