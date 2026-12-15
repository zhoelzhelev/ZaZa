using ZaZa.Infrastructure.Data;
using ZaZa.Application.Interfaces;
using ZaZa.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace ZaZa.Infrastructure.Repositories
{
    public class PassengerRepository : IPassengerRepository
    {
        private readonly ZaZaDbContext _context;

        public PassengerRepository(ZaZaDbContext context)
        {
            _context = context;
        }


        public async Task AddAsync(Passenger passenger)
        {
            await this._context.Passengers.AddAsync(passenger);
        }

        public async Task DeleteAsync(int passengerId)
        {
            Passenger? passenger = await this._context.Passengers.FindAsync(passengerId);
            if (passenger is not null)
            {
                this._context.Passengers.Remove(passenger);
            }
        }

        public async Task<IEnumerable<Passenger>> GetAllAsync()
        {
            return await this._context.Passengers
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Passenger?> GetPassengerByIdAsync(int passengerId)
        {
            return await this._context.Passengers.FindAsync(passengerId);
        }

        public async Task UpdateAsync(Passenger passenger)
        {
            Passenger? existingPassenger = await this._context.Passengers.FindAsync(passenger.Id);
            if (existingPassenger is not null)
            {
                this._context.Entry(existingPassenger).CurrentValues.SetValues(passenger);
            }
        }
        }
    }

