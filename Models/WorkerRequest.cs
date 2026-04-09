// Models/WorkerRequest.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartAgri.Models
{
    public class WorkerRequest
    {
        public int Id { get; set; }

        [Required]
        public string FarmerId { get; set; } = string.Empty;

        [ForeignKey("FarmerId")]
        public ApplicationUser? Farmer { get; set; }

        public int WorkerProfileId { get; set; }

        [ForeignKey("WorkerProfileId")]
        public WorkerProfile? WorkerProfile { get; set; }

        public DateTime WorkStartDate { get; set; }

        public DateTime WorkEndDate { get; set; }

        public string TaskDescription { get; set; } = string.Empty;

        public RequestStatus Status { get; set; } = RequestStatus.Pending;

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        public DateTime? RespondedAt { get; set; }
    }
}
