# Doctor System

A clinic management web application built with ASP.NET Core MVC and SQL Server using the Database First approach with Entity Framework Core.

## Features

- Professional login page with cookie authentication
- Passwords stored as hashes, never plain text
- Protected dashboard with doctors, patients and today's appointments counts
- Upcoming appointments list
- Patients management: list, search, add, edit and delete
- Doctors list
- Appointments list and booking

## Tech Stack

- ASP.NET Core MVC
- Entity Framework Core (Database First / Scaffold-DbContext)
- SQL Server
- Bootstrap

## How to Run

1. Create the database using `Database/DoctorSystemDb.sql` in SQL Server.
2. Update `DefaultConnection` in `DoctorSystem/appsettings.json` with your SQL Server name.
3. Run the project from Visual Studio.
4. Login with the seeded admin account:
   - Email: `admin@clinic.com`
   - Password: `Admin@123`

Sample doctors, patients and appointments are seeded automatically when the tables are empty.
