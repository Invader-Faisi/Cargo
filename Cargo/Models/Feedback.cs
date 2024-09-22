using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cargo.Models
{
    public class Feedback
    {
        [Key]
        public int Feedback_Id { get; set; }
        [Required]
        public string Feedback_Description { get; set; } = string.Empty;
        [Required]
        public int Customer_Id { get; set; }



        // Foreign Key for Shipment
        public int Shipment_Id { get; set; }

        // Navigation property for Shipment
        [ForeignKey("Shipment_Id")]
        public Shipment? Shipment { get; set; }

    }
}
