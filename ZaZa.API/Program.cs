using ZaZa.Application.Interfaces;
using ZaZa.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using ZaZa.Infrastructure.Data;
using ZaZa.Application.Services;

namespace ZaZa.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add Dependency Injection

            builder.Services.AddScoped<IRideRepository, 
                RideRepository>();
            builder.Services.AddScoped<IUnitOfWork, 
                UnitOfWork>();
            builder.Services.AddScoped<RideService>();
            builder.Services.AddScoped<IPassengerRepository, 
                PassengerRepository>();
            builder.Services.AddScoped<PassengerService>();
            builder.Services.AddScoped<IDriverRepository, 
                DriverRepository>();
            builder.Services.AddScoped<IRideOfferRepository, 
                RideOfferRepository>();

            // Add DbContext

            builder.Services.AddDbContext<ZaZaDbContext>(options =>
                options.UseSqlServer(builder.Configuration
                .GetConnectionString("DefaultConnection")));

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

           

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
