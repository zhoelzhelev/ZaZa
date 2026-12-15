using ZaZa.Application.Interfaces;
using ZaZa.Core.Entities;
using ZaZa.Core.Enums;

namespace ZaZa.Application.Services
{
    public class DriverService
    {
        private readonly IDriverRepository _driverRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DriverService(IDriverRepository driverRepository,
            IUnitOfWork unitOfWork)
        {
            _driverRepository = driverRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task GoOnlineAsync(Guid driverId)
        {
            Driver? driver = await _driverRepository.GetDriverByIdAsync(driverId);
            if (driver == null)
            {
                throw new InvalidOperationException("Driver not found.");
            }
            if (driver.Status != DriverStatus.Offline)
            {
                throw new InvalidOperationException("Driver is not offline.");
            }
            driver.Status = DriverStatus.Available;
            await _unitOfWork.SaveChangesAsync();

        }

        public async Task GoOfflineAsync(Guid driverId)
        {
            Driver? driver = await _driverRepository.GetDriverByIdAsync(driverId);

            if (driver == null)
            {
                throw new InvalidOperationException("Driver not found.");
            }
            if (driver.Status != DriverStatus.Available)
            {
                throw new InvalidOperationException("Driver is not available.");
            }
            driver.Status = DriverStatus.Offline;
            await _unitOfWork.SaveChangesAsync();

        }
    }    
}

       
