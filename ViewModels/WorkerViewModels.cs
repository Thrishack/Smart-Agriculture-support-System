// ViewModels/WorkerViewModels.cs
using System.ComponentModel.DataAnnotations;
using SmartAgri.Models;

namespace SmartAgri.ViewModels
{
    public class WorkerProfileFormViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Skills { get; set; } = string.Empty;

        [Required]
        public string Experience { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Daily Rate (e.g. ₹500/day)")]
        public string DailyRate { get; set; } = string.Empty;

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
    }

    public class WorkerListViewModel
    {
        public int ProfileId { get; set; }
        public string WorkerId { get; set; } = string.Empty;
        public string WorkerName { get; set; } = string.Empty;
        public string WorkerLocation { get; set; } = string.Empty;
        public string Skills { get; set; } = string.Empty;
        public string Experience { get; set; } = string.Empty;
        public string DailyRate { get; set; } = string.Empty;
        public DateTime AvailableFrom { get; set; }
        public DateTime AvailableTo { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class WorkerRequestFormViewModel
    {
        public int WorkerProfileId { get; set; }
        public string WorkerName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Work Start Date")]
        public DateTime WorkStartDate { get; set; } = DateTime.Today;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Work End Date")]
        public DateTime WorkEndDate { get; set; } = DateTime.Today.AddDays(7);

        [Required]
        [Display(Name = "Task Description")]
        public string TaskDescription { get; set; } = string.Empty;
    }

    public class WorkerRequestListViewModel
    {
        public int Id { get; set; }
        public string WorkerName { get; set; } = string.Empty;
        public string FarmerName { get; set; } = string.Empty;
        public string FarmerLocation { get; set; } = string.Empty;
        public DateTime WorkStartDate { get; set; }
        public DateTime WorkEndDate { get; set; }
        public string TaskDescription { get; set; } = string.Empty;
        public RequestStatus Status { get; set; }
        public DateTime RequestedAt { get; set; }
        public DateTime? RespondedAt { get; set; }
        public int WorkerProfileId { get; set; }
    }
}
