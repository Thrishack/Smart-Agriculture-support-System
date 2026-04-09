# ?? Smart Agriculture Support System

```bash
git clone https://github.com/Thrishack/Smart-Agriculture-support-System.git
cd Smart-Agriculture-support-System

A role-based ASP.NET Core MVC web application that helps farmers access equipment and labor through a simple request-and-approval system. No payment integration—focused on coordination and resource sharing.


---

?? Overview

This system connects three types of users:

Farmer – Requests equipment and workers

Equipment Owner – Lists equipment and manages requests

Worker – Offers labor and responds to hire requests


All interactions are handled through request approval workflows.


---

?? Features

????? Farmer

Browse available equipment (search by name/category)

Browse workers (search by skills/location)

Send equipment rental requests

Send worker hiring requests

Track request status (Pending / Approved / Rejected)


?? Equipment Owner

Add, edit, delete equipment listings

View incoming equipment requests

Approve or reject requests

View equipment usage history


?? Worker

Create/edit worker profile

Add skills, experience, availability

View incoming hire requests

Approve or reject requests

View work history



---

?? Authentication & Roles

ASP.NET Core Identity (cookie-based authentication)

Role-based access:

Farmer

EquipmentOwner

Worker


Role selected during registration

Secure login/logout system



---

??? Tech Stack

Backend: ASP.NET Core 8 MVC (C#)

Database: SQL Server

ORM: Entity Framework Core (Code-First)

Auth: ASP.NET Core Identity

Frontend: Razor Views + Bootstrap 5

Architecture: MVC Pattern



---

?? Project Structure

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


---

??? Database Design

ApplicationUser (extends IdentityUser)

FullName

Role

PhoneNumber

Location

CreatedAt


Equipment

Name, Description, Category

Availability dates

Owner reference


WorkerProfile

Skills, Experience

Availability

DailyRate (text only)


Requests

EquipmentRequest

WorkerRequest

Status: Pending / Approved / Rejected



---

?? Setup & Installation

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


---

?? Workflow

1. User registers with a role


2. Logs into dashboard


3. Farmer sends request (equipment/worker)


4. Owner/Worker receives request


5. Approves or rejects


6. Status updates visible to farmer




---

?? UI Details

Bootstrap 5 responsive layout

Role-based navigation bar

Razor Tag Helpers for forms

TempData flash messages for feedback



---

? Limitations

No payment system

No admin dashboard

No notifications (email/SMS)

No real-time updates



---

?? Future Enhancements

Payment gateway integration

Notification system

Admin panel

Rating and review system

Mobile app version

Real-time updates using SignalR



---

?? License

This project is for educational and demonstration purposes.


---

????? Author

GitHub: https://github.com/Thrishack/Smart-Agriculture-support-System.git