using ZaZa.Core.Enums;

namespace ZaZa.Application.DTOs.Rides
{
    public class RideResponseDTO
    {
        public Guid Id { get; set; }

        public string PickupAddress { get; set; } = null!;
        public string DestinationAddress { get; set; } = null!;

        public decimal EstimatedFare { get; set; }
        public decimal? FinalFare { get; set; }

        public RideStatus Status { get; set; }

        public DateTime RequestedAt { get; set; }
    }
}
