// Models/EquipmentRequest.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartAgri.Models
{
    public class EquipmentRequest
    {
        public int Id { get; set; }

        [Required]
        public string FarmerId { get; set; } = string.Empty;

        [ForeignKey("FarmerId")]
        public ApplicationUser? Farmer { get; set; }

        public int EquipmentId { get; set; }

        [ForeignKey("EquipmentId")]
        public Equipment? Equipment { get; set; }

        public DateTime RequestedFrom { get; set; }

        public DateTime RequestedTo { get; set; }

        public string Purpose { get; set; } = string.Empty;

        public RequestStatus Status { get; set; } = RequestStatus.Pending;

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        public DateTime? RespondedAt { get; set; }
    }
}
