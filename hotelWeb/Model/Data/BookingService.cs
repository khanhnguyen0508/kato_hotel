using System.Text.Json.Serialization;

namespace hotelWeb.Model.Data
{
    public class BookingService
    {
        public int BookingId { get; set; }
        public int ServiceId { get; set; }

        [JsonIgnore]
        public Booking? Booking { get; set; }
        [JsonIgnore]
        public Service? Service { get; set; }
    }
}
