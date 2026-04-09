🌱 Smart Agriculture Support System

A role-based ASP.NET Core MVC web application for managing agricultural equipment and labor requests.

📌 Overview

This system connects three types of users:

👨‍🌾 Farmer – Requests equipment and workers
🛠️ Equipment Owner – Manages equipment and approvals
👷 Worker – Provides labor and accepts requests

All actions are handled using a request–approval workflow.

🚀 Features
👨‍🌾 Farmer
Search equipment by name/category
Search workers by skills/location
Send rental & hiring requests
Track request status (Pending / Approved / Rejected)
🛠️ Equipment Owner
Add / Edit / Delete equipment
View incoming requests
Approve or reject requests
View usage history
👷 Worker
Create profile (skills, experience)
Manage availability
Accept/reject hire requests
View work history
🔐 Authentication & Roles
ASP.NET Core Identity
Role-based login:
Farmer
EquipmentOwner
Worker
Secure login & logout
🧰 Tech Stack
Backend: ASP.NET Core 8 MVC
Database: SQL Server
ORM: Entity Framework Core
Frontend: Razor Views + Bootstrap 5
Architecture: MVC
📁 Project Structure
/Models
/ViewModels
/Controllers
/Views
/Data
/wwwroot
Program.cs
appsettings.json
🗄️ Database Design
ApplicationUser: FullName, Role, Phone, Location
Equipment: Name, Category, Availability
WorkerProfile: Skills, Experience
Requests: Status (Pending / Approved / Rejected)
⚙️ Setup & Installation
1. Clone Repo
git clone https://github.com/Thrishack/Smart-Agriculture-support-System.git
cd Smart-Agriculture-support-System
2. Configure Database
"ConnectionStrings": {
  "DefaultConnection": "Your_SQL_Server_Connection_String"
}
3. Run Migrations
dotnet ef migrations add Init
dotnet ef database update
4. Run Project
dotnet run
5. Open Browser
https://localhost:5001
🔄 Workflow
User Register → Login → Dashboard
        ↓
Farmer Sends Request
        ↓
Owner/Worker Receives Request
        ↓
Approve / Reject
        ↓
Status Updated
📊 System Flow Diagram
[Register]
     ↓
[Login]
     ↓
[Dashboard]
     ↓
[Farmer Sends Request]
     ↓
[Owner/Worker Approves]
     ↓
[Status Update]
🎨 UI
Bootstrap 5 responsive design
Role-based navigation
Razor forms
Flash messages
⚠️ Limitations
No payment system
No admin panel
No notifications
No real-time updates
🔮 Future Enhancements
Payment integration
Notification system
Admin dashboard
Ratings & reviews
Mobile app
SignalR real-time updates
📜 License

Educational project only.

👨‍💻 Author

🔗 https://github.com/Thrishack/Smart-Agriculture-support-System
