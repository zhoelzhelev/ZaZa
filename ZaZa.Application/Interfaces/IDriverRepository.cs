using ZaZa.Core.Entities;

namespace ZaZa.Application.Interfaces
{
    public interface IDriverRepository
    {
        Task<Driver?> GetDriverByIdAsync(Guid driverId);
        Task<List<Driver>> GetAvailableDriversAsync();
        Task<List<Driver>> GetAvailableDriversWithoutPendingOffersAsync();
    }
}
