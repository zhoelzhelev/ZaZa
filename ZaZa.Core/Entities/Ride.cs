using ZaZa.Core.Enums;

namespace ZaZa.Core.Entities
{
    public class Ride
    {
        public Guid Id { get; set; }
        public Guid PassengerId { get; set; }
        public Passenger Passenger { get; set; } = null!;
        public Guid? DriverId { get; set; }
        public Driver? Driver { get; set; }
        public Guid? VehicleId { get; set; }
        public Vehicle? Vehicle { get; set; }
        public string PickupAddress { get; set; } = null!;
        public decimal PickupLatitude { get; set; }
        public decimal PickupLongitude { get; set; }
        public string DestinationAddress { get; set; } = null!;
        public decimal DestinationLatitude { get; set; }
        public decimal DestinationLongitude { get; set; }
        public decimal EstimatedFare { get; set; }
        public decimal? FinalFare { get; set; }
        public RideStatus Status { get; set; }
        public DateTime RequestedAt { get; set; }
        public DateTime? AcceptedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public ICollection<RideOffer> RideOffers { get; set; } =
            new List<RideOffer>();
    }
}
