// ViewModels/EquipmentViewModels.cs
using System.ComponentModel.DataAnnotations;
using SmartAgri.Models;

namespace SmartAgri.ViewModels
{
    public class EquipmentFormViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public EquipmentCategory Category { get; set; }

        [Required]
        public string Condition { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Available From")]
        public DateTime AvailableFrom { get; set; } = DateTime.Today;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Available To")]
        public DateTime AvailableTo { get; set; } = DateTime.Today.AddMonths(3);

        [Display(Name = "Currently Available")]
        public bool IsAvailable { get; set; } = true;

        [Display(Name = "Image URL (optional)")]
        public string? ImageUrl { get; set; }
    }

    public class EquipmentListViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public EquipmentCategory Category { get; set; }
        public string Condition { get; set; } = string.Empty;
        public DateTime AvailableFrom { get; set; }
        public DateTime AvailableTo { get; set; }
        public bool IsAvailable { get; set; }
        public string? ImageUrl { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public string OwnerLocation { get; set; } = string.Empty;
        public string OwnerId { get; set; } = string.Empty;
    }

    public class EquipmentRequestFormViewModel
    {
        public int EquipmentId { get; set; }
        public string EquipmentName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "From Date")]
        public DateTime RequestedFrom { get; set; } = DateTime.Today;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "To Date")]
        public DateTime RequestedTo { get; set; } = DateTime.Today.AddDays(7);

        [Required]
        public string Purpose { get; set; } = string.Empty;
    }

    public class EquipmentRequestListViewModel
    {
        public int Id { get; set; }
        public string EquipmentName { get; set; } = string.Empty;
        public string FarmerName { get; set; } = string.Empty;
        public string FarmerLocation { get; set; } = string.Empty;
        public DateTime RequestedFrom { get; set; }
        public DateTime RequestedTo { get; set; }
        public string Purpose { get; set; } = string.Empty;
        public RequestStatus Status { get; set; }
        public DateTime RequestedAt { get; set; }
        public DateTime? RespondedAt { get; set; }
        public int EquipmentId { get; set; }
    }
}
