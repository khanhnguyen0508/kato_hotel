using System.ComponentModel.DataAnnotations;

namespace hotelWeb.Model.Data
{
    public class Service
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
        public double Price { get; set; }

        public ICollection<BookingService> BookingServices { get; set; } = new List<BookingService>();
    }
}
