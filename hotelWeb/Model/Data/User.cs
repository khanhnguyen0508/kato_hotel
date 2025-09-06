using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace hotelWeb.Model.Data
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime UpdateDate { get; set; }
        public DateOnly Birthday { get; set; }
        public int RoleId { get; set; }

        [JsonIgnore]
        public virtual Role? Role { get; set; }

    }
}
