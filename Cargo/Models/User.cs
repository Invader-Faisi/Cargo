using System.ComponentModel.DataAnnotations;

namespace Cargo.Models
{
    public class User
    {
        [Key]
        public int User_Id { get; set; }
        [Required]
        public string User_Name { get; set; } = string.Empty;
        [Required]
        public string User_Email { get; set; } = string.Empty;
        [Required]
        public string User_Password { get; set; } = string.Empty;
        [Required]
        public string User_Phone { get; set; } = string.Empty;
        [Required]
        public string User_Address { get; set; } = string.Empty;
        [Required]
        public string User_Type { get; set; } = "Customer";

    }
}
