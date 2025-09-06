using hotelWeb.Model.Enum;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace hotelWeb.Model.Data
{
    public class Room
    {
        [Key]
        public int Id { get; set; }
        public int RoomTypeId { get; set; }
        public string Img { get; set; }

        [JsonIgnore]
        public RoomType? RoomType { get; set; }
        public RoomStatus StatusId { get; set; }
    }
}
