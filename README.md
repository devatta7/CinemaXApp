# 🎬 CinemaX

CinemaX is a Windows desktop cinema booking application built with C# Windows Forms and Microsoft SQL Server. It was created as a college project to demonstrate movie management, showtime selection, seat booking, and payment recording.

## ✨ Features

- 🔐 Customer account creation and login
- 🎞️ Browse movies with ratings and genres
- 🕒 Choose a cinema showtime
- 💺 View the seat map and select available seats
- 🎟️ Confirm bookings with card or cash payment methods
- 🛠️ Staff and admin movie management
- 🗄️ SQL Server schema and sample data scripts

## 🧰 Requirements

- Windows 10 or later
- Visual Studio 2022 with the **.NET desktop development** workload, or the .NET 8 SDK
- SQL Server LocalDB (included with Visual Studio) or a SQL Server instance

## 🚀 Setup

1. Clone this repository and open `CinemaX_App/CinemaX.slnx` in Visual Studio.
2. In SQL Server Management Studio, run `CinemaX_Schema.sql` to create the database.
3. Run `CinemaX_Data.sql` to add the sample movies, customers, showtimes, and related data.
4. Run `CinemaX_App/03_Fix_Seats_And_Tickets.sql` to add the remaining sample seats and tickets.
5. If needed, update the connection string in `CinemaX_App/Db.cs` for your SQL Server instance.
6. Build and run the `CinemaX` project.

The default connection string uses SQL Server LocalDB:

```text
Server=(localdb)\MSSQLLocalDB;Database=CinemaX;Trusted_Connection=True;TrustServerCertificate=True;
```

## 🗂️ Project structure

```text
CinemaXApp/
├── CinemaX_Schema.sql       # Database schema
├── CinemaX_Data.sql         # Sample database data
└── CinemaX_App/
    ├── CinemaX.slnx         # Visual Studio solution
    ├── CinemaX.csproj       # Windows Forms application
    └── *.cs                 # Application forms and database access
```

## 🛡️ Notes

This project is intended for learning and demonstration. The sample authentication flow stores the demo password value directly and is not suitable for production use.

## 📄 License

No license has been specified yet.
