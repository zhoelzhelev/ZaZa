using ZaZa.Core.Enums;

namespace ZaZa.Core.Entities
{
    public class Driver
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public decimal? CurrentLatitude { get; set; }
        public decimal? CurrentLongitude { get; set; }
        //Offline or Online
        public DriverStatus Status { get; set; }
        public ICollection<Ride> Rides { get; set; } =
            new List<Ride>();
        public ICollection<Vehicle> Vehicles { get; set; } =
            new List<Vehicle>();
        public ICollection<RideOffer> RideOffers { get; set; } =
            new List<RideOffer>();

    }
}
