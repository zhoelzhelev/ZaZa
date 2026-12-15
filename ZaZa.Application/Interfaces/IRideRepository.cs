using System;
using System.Collections.Generic;
using System.Text;
using ZaZa.Core.Entities;

namespace ZaZa.Application.Interfaces
{
    public interface IRideRepository
    {
        Task<Ride?> GetRideByIdAsync(Guid rideId);
        Task<IEnumerable<Ride>> GetAllAsync();
        Task AddAsync(Ride ride);
        Task UpdateAsync(Ride ride);
        Task DeleteAsync(Guid rideId);
        Task<bool> IsRideAcceptedAsync(Guid rideId);
        Task<bool> IsPassengerInAnotherRideAsync(Guid passengerId, Guid rideId);
    }
}
