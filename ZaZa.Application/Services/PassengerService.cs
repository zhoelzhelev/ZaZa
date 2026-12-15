using ZaZa.Application.Interfaces;
using ZaZa.Core.Entities;

namespace ZaZa.Application.Services
{
    public class PassengerService
    {
        private readonly IPassengerRepository _passengerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PassengerService(IPassengerRepository passengerRepository,
            IUnitOfWork unitOfWork)
        {
            _passengerRepository = passengerRepository;
            _unitOfWork = unitOfWork;
        }


        public async Task<Guid> AddPassengerAsync(Passenger passenger)
        {
            await _passengerRepository.AddAsync(passenger);
            await _unitOfWork.SaveChangesAsync();
            return passenger.Id;
        }
    }
}
