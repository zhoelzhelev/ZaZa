using ZaZa.Core.Entities;

namespace ZaZa.Application.Interfaces
{
    public interface IPassengerRepository
    {
        Task<Passenger?> GetPassengerByIdAsync(int passengerId);
        Task<IEnumerable<Passenger>> GetAllAsync();
        Task AddAsync(Passenger passenger);
        Task UpdateAsync(Passenger passenger);
        Task DeleteAsync(int passengerId);
    }
}
