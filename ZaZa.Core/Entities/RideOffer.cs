using ZaZa.Core.Enums;

namespace ZaZa.Core.Entities
{
    public class RideOffer
    {
        public Guid Id { get; set; }

        public Guid RideId { get; set; }
        public Ride Ride { get; set; } = null!;

        public Guid DriverId { get; set; }
        public Driver Driver { get; set; } = null!;

        public RideOfferStatus Status { get; set; }

        public DateTime OfferedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime? RespondedAt { get; set; }
    }
}
