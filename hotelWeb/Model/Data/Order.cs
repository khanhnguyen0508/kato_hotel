using System.Text.Json.Serialization;

namespace hotelWeb.Model.Data
{
    public class Order
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public double TotalPrice { get; set; }

        [JsonIgnore]
        public Booking? Booking { get; set; }
    }
}
