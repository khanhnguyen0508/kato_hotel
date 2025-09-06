using hotelWeb.Model.Enum;
using System.Text.Json.Serialization;

namespace hotelWeb.Model.Data
{
    public class Booking
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int RoomId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public BookingStatus Status { get; set; }

        [JsonIgnore]
        public User? User { get; set; }
        [JsonIgnore]
        public Room? Room { get; set; }
        [JsonIgnore]
        public ICollection<BookingService> BookingServices { get; set; } = new List<BookingService>();
    }
}
