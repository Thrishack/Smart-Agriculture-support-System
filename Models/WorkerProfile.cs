// Models/WorkerProfile.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartAgri.Models
{
    public class WorkerProfile
    {
        public int Id { get; set; }

        [Required]
        public string WorkerId { get; set; } = string.Empty;

        [ForeignKey("WorkerId")]
        public ApplicationUser? Worker { get; set; }

        public string Skills { get; set; } = string.Empty;

        public string Experience { get; set; } = string.Empty;

        public string DailyRate { get; set; } = string.Empty;

        public DateTime AvailableFrom { get; set; }

        public DateTime AvailableTo { get; set; }

        public bool IsAvailable { get; set; } = true;

        public ICollection<WorkerRequest> Requests { get; set; } = new List<WorkerRequest>();
    }
}
