using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cargo.Models
{
    public class Shipment
    {
        [Key]
        public int Shipment_Id { get; set; }
        public string? Shipment_Traking { get; set; }
        [Required]
        public string Shipment_Name { get; set; } = string.Empty;
        [Required]
        public string Shipment_Email { get; set; } = string.Empty;
        [Required]
        public string Shipment_Phone { get; set; } = string.Empty;
        [Required]
        public string Shipment_Origin { get; set; } = string.Empty;
        [Required]
        public string Shipment_Destination { get; set; } = string.Empty;

        public string? Shipment_Description { get; set; } = string.Empty;
        
        public string? Shipment_Status { get; set; } = "Ordered";
        [Required]
        public DateTime Shipment_Pickup_Date { get; set; }

        public DateTime? Shipment_Delivery_Date { get; set; }
        [Required]
        public int Shipment_Payment { get; set; }

        [Required]
        public int Customer_Id { get; set; }



        // Foreign Key for Carrier
        public int Company_Id { get; set; }

        // Navigation property for Carrier
        [ForeignKey("Company_Id")]
        public Company? Company { get; set; }

    }
}
