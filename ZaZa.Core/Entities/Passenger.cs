namespace ZaZa.Core.Entities
{
    public class Passenger
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? ProfilePicture { get; set; }
        public string PhoneNumber { get; set; } = null!;
        public ICollection<Ride> Rides { get; set; } =
            new List<Ride>();
    }
}
