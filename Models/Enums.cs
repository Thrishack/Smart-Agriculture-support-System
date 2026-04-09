// Models/Enums.cs
namespace SmartAgri.Models
{
    public enum UserRole
    {
        Farmer,
        EquipmentOwner,
        Worker
    }

    public enum EquipmentCategory
    {
        Tractor,
        Tool,
        Vehicle,
        Other
    }

    public enum RequestStatus
    {
        Pending,
        Approved,
        Rejected
    }
}
