🌱 Smart Agriculture Support System

A role-based ASP.NET Core MVC web application designed to help farmers easily access agricultural equipment and labor through a structured request-and-approval system.

⚠️ Note: This system focuses on coordination and resource sharing. It does not include payment integration.

📌 Overview

The system connects three types of users:

Farmer
Requests equipment and labor
Equipment Owner
Lists equipment and manages rental requests
Worker
Offers labor services and responds to hire requests

All interactions are managed through a centralized approval workflow, ensuring transparency and simplicity.

🚀 Features
👨‍🌾 Farmer
Browse available equipment (search by name/category)
Browse workers (search by skills/location)
Send equipment rental requests
Send worker hiring requests
Track request status (Pending / Approved / Rejected)
🛠️ Equipment Owner
Add, edit, delete equipment listings
View incoming equipment requests
Approve or reject requests
Track equipment usage history
👷 Worker
Create and manage worker profile
Add skills, experience, and availability
View incoming hire requests
Approve or reject requests
View work history
🔐 Authentication & Roles
ASP.NET Core Identity (cookie-based authentication)
Secure login and logout system
Role-based access control:
Farmer
EquipmentOwner
Worker
Role is selected during user registration
🧰 Tech Stack
Backend: ASP.NET Core 8 MVC (C#)
Database: SQL Server
ORM: Entity Framework Core (Code-First)
Authentication: ASP.NET Core Identity
Frontend: Razor Views + Bootstrap 5
Architecture: MVC Pattern
📁 Project Structure
/Models
    ApplicationUser
    Equipment
    WorkerProfile
    EquipmentRequest
    WorkerRequest

/ViewModels

/Controllers
    AccountController
    FarmerController
    EquipmentOwnerController
    WorkerController

/Views

/Data
    ApplicationDbContext

/wwwroot

Program.cs
appsettings.json
🗄️ Database Design
ApplicationUser (extends IdentityUser)
FullName
Role
PhoneNumber
Location
CreatedAt
Equipment
Name
Description
Category
Availability Dates
Owner Reference
WorkerProfile
Skills
Experience
Availability
DailyRate (text only)
Requests
EquipmentRequest
WorkerRequest
Status: Pending / Approved / Rejected
⚙️ Setup & Installation
1. Clone Repository
git clone https://github.com/Thrishack/Smart-Agriculture-support-System.git
cd Smart-Agriculture-support-System
2. Configure Database

Edit appsettings.json:

"ConnectionStrings": {
  "DefaultConnection": "Your_SQL_Server_Connection_String"
}
3. Apply Migrations
dotnet ef migrations add Init
dotnet ef database update
4. Run Application
dotnet run
5. Access in Browser
https://localhost:5001
🔄 System Workflow
User registers and selects a role
User logs into the system
Farmer sends request (equipment or worker)
Equipment Owner / Worker receives request
Request is approved or rejected
Status is updated and visible to the farmer
📊 System Flow Diagram
+------------------+
|   User Register  |
| (Select Role)    |
+--------+---------+
         |
         v
+------------------+
|     Login        |
+--------+---------+
         |
         v
+------------------------------+
|         Dashboard            |
| (Role-based Access Control)  |
+--------+---------+-----------+
         |         |
         |         |
         v         v
+----------------+    +----------------+
|   Farmer       |    | EquipmentOwner |
| Send Requests  |    | Manage Equip   |
+--------+-------+    +--------+-------+
         |                     |
         |                     |
         v                     v
     +-------------------------------+
     |     Request Management        |
     | (Pending / Approve / Reject)  |
     +---------------+---------------+
                     |
                     v
           +------------------+
           |  Status Update   |
           | Visible to User  |
           +------------------+
🎨 UI Details
Responsive design using Bootstrap 5
Role-based navigation menus
Razor Tag Helpers for forms
TempData flash messages for user feedback
⚠️ Limitations
No payment integration
No admin dashboard
No notification system (Email/SMS)
No real-time updates
🔮 Future Enhancements
Payment gateway integration
Notification system (Email/SMS)
Admin dashboard
Rating & review system
Mobile application version
Real-time updates using SignalR
📜 License

This project is developed for educational and demonstration purposes only.

👨‍💻 Author

GitHub Repository:
https://github.com/Thrishack/Smart-Agriculture-support-System

If you want, I can also:
