using System.ComponentModel.DataAnnotations;

namespace hotelWeb.Model.Data
{
    public class RoomType
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
        public double Price { get; set; }
    }
}
