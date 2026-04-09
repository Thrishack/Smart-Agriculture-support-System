// Models/ApplicationUser.cs
using Microsoft.AspNetCore.Identity;

namespace SmartAgri.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public string? PhoneNumber { get; set; }
        public string Location { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
        public WorkerProfile? WorkerProfile { get; set; }
        public ICollection<EquipmentRequest> EquipmentRequestsAsFarmer { get; set; } = new List<EquipmentRequest>();
        public ICollection<WorkerRequest> WorkerRequestsAsFarmer { get; set; } = new List<WorkerRequest>();
    }
}
