# 🌱 Smart Agriculture Support System

> A role-based ASP.NET Core MVC web application for managing agricultural equipment and labor requests.

---

## 📌 Overview
This system connects three types of users:

- 👨‍🌾 **Farmer** – Requests equipment and workers  
- 🛠️ **Equipment Owner** – Manages equipment and approvals  
- 👷 **Worker** – Provides labor and accepts requests  

All actions are handled using a **request–approval workflow**.

---

## 🚀 Features

### 👨‍🌾 Farmer
- Search equipment by name/category  
- Search workers by skills/location  
- Send rental & hiring requests  
- Track request status *(Pending / Approved / Rejected)*  

### 🛠️ Equipment Owner
- Add / Edit / Delete equipment  
- View incoming requests  
- Approve or reject requests  
- View usage history  

### 👷 Worker
- Create profile (skills, experience)  
- Manage availability  
- Accept/reject hire requests  
- View work history  

---

## 🔐 Authentication & Roles
- ASP.NET Core Identity  
- Role-based login:
  - Farmer  
  - EquipmentOwner  
  - Worker  
- Secure login & logout  

---

## 🧰 Tech Stack
- **Backend:** ASP.NET Core 8 MVC  
- **Database:** SQL Server  
- **ORM:** Entity Framework Core  
- **Frontend:** Razor Views + Bootstrap 5  
- **Architecture:** MVC Pattern  

---

## 📁 Project Structure
/Models
/ViewModels
/Controllers
/Views
/Data
/wwwroot
Program.cs
appsettings.json

---

## 🗄️ Database Design
- **ApplicationUser:** FullName, Role, Phone, Location  
- **Equipment:** Name, Category, Availability  
- **WorkerProfile:** Skills, Experience  
- **Requests:** Status (Pending / Approved / Rejected)  

---

## ⚙️ Setup & Installation

### 1. Clone Repository
```bash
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

5. Open in Browser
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

🎨 UI Features
Bootstrap 5 responsive design
Role-based navigation
Razor forms with validation
Flash messages for feedback

⚠️ Limitations
No payment system
No admin dashboard
No notifications
No real-time updates
🔮 Future Enhancements
Payment gateway integration
Notification system (Email/SMS)
Admin dashboard
Rating & review system
Mobile application
Real-time updates using SignalR
📜 License

This project is for educational and demonstration purposes only.

👨‍💻 Author

GitHub: https://github.com/Thrishack/Smart-Agriculture-support-System


---

### ✅ Now it will:
- Look **clean on GitHub**
- Have proper **sections & spacing**
- Not appear like a paragraph/story

---

If you want next upgrade 🚀:
- :contentReference[oaicite:0]{index=0}
- :contentReference[oaicite:1]{index=1}
- Or :contentReference[oaicite:2]{index=2}
