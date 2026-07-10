# UBIT Library Management System — Setup Guide

## Required Software

| Software | Minimum Version | Download |
|---|---|---|
| .NET SDK | **8.0** | https://dotnet.microsoft.com/download/dotnet/8 |
| SQL Server | Express 2019+ or LocalDB | https://www.microsoft.com/en-us/sql-server/sql-server-downloads |
| Visual Studio | 2022 (v17.8+) — optional | https://visualstudio.microsoft.com/ |
| VS Code | Any recent — optional | https://code.visualstudio.com/ |

> SQL Server LocalDB is installed automatically with Visual Studio 2022. If you are using the CLI only, install SQL Server Express or LocalDB separately.

---

## NuGet Packages Used

| Package | Version |
|---|---|
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.7 |
| Microsoft.EntityFrameworkCore.Tools | 8.0.7 |
| Microsoft.EntityFrameworkCore.Design | 8.0.7 |
| BCrypt.Net-Next | 4.0.3 |

---

## 1. Configure the Connection String

Open `appsettings.json` and verify (or edit) the connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LibraryManagementSystem;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

**Using SQL Server Express instead of LocalDB?** Replace the Server value:

```
Server=.\\SQLEXPRESS;Database=LibraryManagementSystem;Trusted_Connection=True;TrustServerCertificate=True
```

**Using a full SQL Server instance?**

```
Server=YOUR_SERVER_NAME;Database=LibraryManagementSystem;Trusted_Connection=True;TrustServerCertificate=True
```

---

## 2. Create the Database

The migration file is already included in the `Migrations/` folder. The application also calls `db.Database.Migrate()` automatically on startup, so the database and tables are created on the **first run**.

If you prefer to run the migration manually before starting the app:

```bash
# From the project folder: d:\UBIT_Library\LibraryManagementSystem
dotnet ef database update
```

To regenerate migrations from scratch (optional):

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## 3. Run from the Command Line

```bash
# Navigate to the project folder
cd d:\UBIT_Library\LibraryManagementSystem

# Restore NuGet packages (automatic on first build, but can be done explicitly)
dotnet restore

# Build
dotnet build

# Run
dotnet run
```

The app will start on:
- https://localhost:5001  
- http://localhost:5000

---

## 4. Run from Visual Studio 2022

1. Open Visual Studio 2022.
2. Select **File → Open → Project/Solution**.
3. Navigate to `d:\UBIT_Library\LibraryManagementSystem\` and open `LibraryManagementSystem.csproj`.
4. Wait for NuGet packages to restore automatically.
5. Press **F5** (Debug) or **Ctrl+F5** (without debugger) to run.

Visual Studio will open the browser automatically.

---

## 5. First Login

The database is seeded with 4 members. All use the same default password:

| Name | Seat Number | Password |
|---|---|---|
| Kazim Hussain | EB25210106039 | `password123` |
| Masab Suhaib | EB25210106047 | `password123` |
| Asad Aftab Ahmed | EB25210106019 | `password123` |
| Muhammad Usman Asad | EB25210106094 | `password123` |

> Log in with **Name** (e.g. `Kazim Hussain`) and password `password123`.

---

## 6. Project Structure

```
LibraryManagementSystem/
├── Controllers/
│   ├── AccountController.cs       Login / Logout
│   ├── HomeController.cs          Dashboard
│   ├── BooksController.cs         Books CRUD + QuickSort + Search
│   ├── MembersController.cs       Members CRUD + QuickSort + Search
│   ├── CirculationController.cs   Issue / Return
│   └── IssuedBooksController.cs   Issued Books Log
│
├── Data/
│   └── AppDbContext.cs            EF Core DbContext + seed data
│
├── Migrations/
│   ├── 20260101000000_InitialCreate.cs
│   └── AppDbContextModelSnapshot.cs
│
├── Models/
│   ├── Book.cs
│   ├── Member.cs
│   ├── Transaction.cs
│   └── ViewModels/               (LoginViewModel, DashboardViewModel, …)
│
├── Repositories/
│   ├── Interfaces/               (IBookRepository, IMemberRepository, …)
│   └── Implementations/          (BookRepository, MemberRepository, …)
│
├── Services/
│   ├── ISortService.cs
│   └── SortService.cs            Manual QuickSort (Lomuto partition)
│
├── Views/
│   ├── Account/Login.cshtml
│   ├── Books/Index.cshtml
│   ├── Circulation/Index.cshtml
│   ├── Home/Index.cshtml
│   ├── IssuedBooks/Index.cshtml
│   ├── Members/Index.cshtml
│   └── Shared/_Layout.cshtml
│
├── wwwroot/
│   ├── css/site.css
│   ├── js/site.js
│   └── images/logo.png
│
├── appsettings.json
├── Program.cs
└── LibraryManagementSystem.csproj
```

---

## 7. Changing Passwords

To change a member's password after first login, use the **Edit Member** button in the Members page. Leave the Password field blank to keep the existing password, or type a new one to update it (it will be BCrypt-hashed automatically).

---

## 8. Troubleshooting

| Problem | Solution |
|---|---|
| `Cannot open database` | Check the connection string in `appsettings.json`. Make sure SQL Server / LocalDB is running. |
| `No such host is known` | SQL Server instance name is wrong. Try `(localdb)\mssqllocaldb` or `.\SQLEXPRESS`. |
| Login fails with correct credentials | The seed data BCrypt hash may not match. Delete the DB, re-run migrations, and retry with `password123`. |
| Page shows 404 | Make sure you are navigating to `/` (redirects to Dashboard) or `/Account/Login`. |
| `dotnet: command not found` | .NET 8 SDK is not installed or not in PATH. Install from https://dotnet.microsoft.com/download/dotnet/8 |
