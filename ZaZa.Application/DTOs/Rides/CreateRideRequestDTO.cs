namespace ZaZa.Application.DTOs.Rides
{
    public class CreateRideRequestDTO
    {
        public string PickupAddress { get; set; } = null!;
        public decimal PickupLatitude { get; set; }
        public decimal PickupLongitude { get; set; }

        public string DestinationAddress { get; set; } = null!;
        public decimal DestinationLatitude { get; set; }
        public decimal DestinationLongitude { get; set; }
    }
}
