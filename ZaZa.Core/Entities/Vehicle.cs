namespace ZaZa.Core.Entities
{
    public class Vehicle
    {
        public Guid Id { get; set; }
        public Guid DriverId { get; set; }
        public Driver Driver { get; set; } = null!;
        public string Brand { get; set; } = null!;
        public string Model { get; set; } = null!;
        public int Year { get; set; }
        public string Color { get; set; } = null!;
        public string LicensePlate { get; set; } = null!;
        public bool IsActive { get; set; }
        public ICollection<Ride> Rides { get; set; } =
            new List<Ride>();
    }
}
