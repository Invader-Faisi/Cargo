using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cargo.Models
{
    public class Company
    {
        [Key]
        public int Company_Id { get; set; }

        [Required]
        public string Company_Name { get; set; } = string.Empty;

        [Required]
        public string Company_Location { get; set; } = string.Empty;

        public int? Company_Air_Price { get; set; } = 0;

        public int? Company_Train_Price { get; set; } = 0;

        public int? Company_Ship_Price { get; set; } = 0;

        public bool Company_Approved { get; set; } = false;

        // Foreign Key for User
        public int User_Id { get; set; }

        // Navigation property for User
        [ForeignKey("User_Id")]
        public User? User { get; set; }
    }

}
