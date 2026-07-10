# UBIT Library Management System

A web-based Library Management System built with ASP.NET Core MVC for the University of Business, Information & Technology (UBIT). It supports two distinct user roles — **Admin** and **Student** — each with their own dedicated dashboard and feature set.

---

## Overview

The system digitizes core library operations: cataloguing books, registering members, issuing and returning books, tracking overdue fines, and managing reservations. Students can self-serve through their own portal, while the Admin has full control over the catalogue, members, and circulation desk.

---

## Features

### Admin Panel
- **Dashboard** — at-a-glance stats: total books, total members, books issued, available copies, overdue books, and a recent activity feed.
- **Book Management** — full CRUD (add, edit, delete) for the book catalogue with Category, Genre, ISBN, and copy tracking.
- **Member Management** — register, edit, and remove members; seat/roll number enforced as unique.
- **Circulation Desk** — issue or return any book for any member; auto-fulfils a pending reservation when a book is issued.
- **Reservation Management** — view all pending reservations, mark them as fulfilled or cancel them.

### Student Portal
- **Dashboard** — personal summary: currently borrowed, total borrowed, total returned, outstanding fines, active issues, and recent activity.
- **Browse Catalogue** — search and sort the full book catalogue (read-only).
- **Book Detail** — view availability; borrow directly if copies are available, or place a reservation if not.
- **Borrow / Return** — students can borrow one book at a time (14-day loan period) and return it themselves; overdue fines are calculated automatically at 1 PKR per day.
- **Borrowing History** — full personal transaction history with search and sort.
- **Reservations** — view active reservations and cancel them.
- **Profile** — update name, email, phone number, and password.

---

## Technology Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 10) |
| ORM | Entity Framework Core 9 |
| Database | SQL Server (LocalDB for development) |
| Password Hashing | BCrypt.Net-Next |
| Authentication | Session-based (no external identity provider) |
| Architecture | Repository pattern + Service layer |

---

## Project Structure

```
LibraryManagementSystem/
├── Controllers/
│   ├── AccountController.cs      # Login, Logout, AccessDenied
│   ├── HomeController.cs         # Admin dashboard
│   ├── BooksController.cs        # Admin book CRUD
│   ├── MembersController.cs      # Admin member CRUD
│   ├── CirculationController.cs  # Admin issue/return desk
│   ├── ReservationController.cs  # Reservation management (admin + student)
│   ├── StudentController.cs      # Full student portal
│   └── IssuedBooksController.cs  # Issued books reporting
├── Data/
│   └── AppDbContext.cs           # EF Core context, relationships, seed data
├── Filters/
│   ├── AdminOnlyAttribute.cs     # Restricts routes to Admin role
│   └── StudentOnlyAttribute.cs   # Restricts routes to Student role
├── Models/
│   ├── Book.cs
│   ├── Member.cs
│   ├── Transaction.cs
│   ├── Reservation.cs
│   └── ViewModels/               # Typed view models for each view
├── Migrations/                   # EF Core migration history
└── appsettings.json
```

---

## Data Model

**Book** — title, author, category, genre, ISBN, total copies, issued copies, remaining copies (computed), last issued to.

**Member** — seat/roll number (unique), name, BCrypt-hashed password, role (`Admin` or `Student`), email, phone.

**Transaction** — links a book to a member with an `Issue` or `Return` action, records the due date, and stores the computed late fine.

**Reservation** — links a book to a member with a status of `Pending`, `Fulfilled`, or `Cancelled`.

---

## Roles & Authorization

Authorization is session-based. On login, the role is stored in the session (`MemberRole`).

- Users whose name is **Kazim Hussain** are assigned the `Admin` role automatically.
- All other registered users are assigned the `Student` role.
- `[AdminOnly]` and `[StudentOnly]` action filter attributes guard each controller and redirect unauthorized access appropriately.

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server or SQL Server LocalDB

### Setup

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd LibraryManagementSystem
   ```

2. **Configure the connection string** in `appsettings.json` (default uses LocalDB):
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LibraryManagementSystem;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```

3. **Apply migrations** to create and seed the database:
   ```bash
   dotnet ef database update
   ```

4. **Run the application**:
   ```bash
   dotnet run
   ```

5. Open your browser at `https://localhost:<port>` and log in.

### Default Admin Account
The admin account is determined by name. Register (or use the seeded) member named **Kazim Hussain** with its associated password to access the admin dashboard.

---

## Business Rules

- A student can only have **one active borrowed book** at a time.
- Books cannot be borrowed if no copies remain — only reserved.
- A reservation is automatically fulfilled when the admin issues that book to the reserving member.
- Late fines are calculated at **1 PKR per overdue day** and recorded on the transaction.
- The name **Kazim Hussain** is reserved for the administrator and cannot be used by students.
- Seat numbers must be **unique** across all members.

---

## Database Seed Data

The application ships with 45 pre-seeded books across 8 categories:

- Classic Literature, Fantasy & Adventure, Science Fiction
- Mystery & Thriller, Biography & History
- Psychology & Self-Help, Business & Economics, Technology & Programming
