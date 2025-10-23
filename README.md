# CarService - ASP.NET MVC Application

An educational project for a BMW service website, built with .NET Framework 4.5.1.

## Features:
- Submit and display comments
- Filter comments by name
- Image gallery
- File downloads (PDF)

## Technologies:
- ASP.NET MVC 5
- Entity Framework 6
- LocalDB / SQL Server Express

## Getting Started

### 1. Requirements:
- Visual Studio 2022 (or at least 2015+)
- .NET Framework 4.5.1 or higher
- LocalDB (installed with Visual Studio)
- SQL Server Object Explorer (to view the database)

### 2. Steps to Run the Project:

1. Clone the repository:

2. Open the solution (`.sln`) in Visual Studio

3. Run the project:
- Press `Ctrl + F5` to start without debugging

### 3. Database:

- The project uses LocalDB (SQL Server Express)
- Entity Framework automatically creates the database on first run
- Database name: `CarServiceDB`
- Table: `Comments`
- You can explore it using **SQL Server Object Explorer** in Visual Studio

---

### Notes:
- If the database doesn’t appear, make sure the `(LocalDB)\MSSQLLocalDB` instance is running
- Run the project once to trigger automatic database creation
