using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cargo.Models
{
    public class Notification
    {
        [Key]
        public int Notification_Id { get; set; }
        [Required]
        public string Notification_Message { get; set; } = string.Empty;

        public bool? Notification_Seen { get; set; } = false;

        // Foreign Key for User
        public int User_Id { get; set; }
        // Navigation property for User
        [ForeignKey("User_Id")]
        public User? User { get; set; }
    }
}
