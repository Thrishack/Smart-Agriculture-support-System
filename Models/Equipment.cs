// Models/Equipment.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartAgri.Models
{
    public class Equipment
    {
        public int Id { get; set; }

        [Required]
        public string OwnerId { get; set; } = string.Empty;

        [ForeignKey("OwnerId")]
        public ApplicationUser? Owner { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public EquipmentCategory Category { get; set; }

        public string Condition { get; set; } = string.Empty;

        public DateTime AvailableFrom { get; set; }

        public DateTime AvailableTo { get; set; }

        public bool IsAvailable { get; set; } = true;

        public string? ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<EquipmentRequest> Requests { get; set; } = new List<EquipmentRequest>();
    }
}
