# 🏨 Cartel Hotel Management

A hotel management web application built with **ASP.NET Core MVC** and **SQL Server**. The system provides hotel room management, customer management, reservations, and a secure admin dashboard.

## ✨ Features

- **Admin Authentication:** Secure admin login and protected management pages.
- **Dashboard:** Overview of rooms, customers, and bookings.
- **Room Types Management:** Create, edit, view, and delete room types.
- **Rooms Management:** Manage hotel rooms and their availability.
- **Customer Management:** Manage customer information.
- **Booking Management:** Manage and track reservations.
- **Public Booking:** Guests can submit reservations without logging in.
- **Database Integration:** SQL Server with Entity Framework Core.

## 🛠️ Technologies Used

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server
- HTML5 & CSS3
- Bootstrap
- JavaScript

## 📸 Screenshots

### Home Page
![Home Page](screenshots/cartelhome.png)

### Rooms
![Rooms](screenshots/rooms.png)

### Booking
![Booking](screenshots/cartelbooking.png)

### Admin Dashboard
![Admin Dashboard](screenshots/cartel dashboard.png)
## ⚙️ Installation & Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/YOUR-USERNAME/CartelHotelManagement.git
   ```

2. Open the project folder.

3. Configure the SQL Server connection string in `appsettings.json`.

4. Configure admin credentials using User Secrets.

5. Apply database migrations:

   ```bash
   dotnet ef database update
   ```

6. Run the application:

   ```bash
   dotnet run
   ```

## 🔐 Admin Configuration

Admin credentials are configured using **User Secrets** and should not be committed to the repository.

## 📚 Project Purpose

This project was developed as a practical application of ASP.NET Core MVC, database management, authentication, and CRUD operations.

---

**Cartel Hotel Management**