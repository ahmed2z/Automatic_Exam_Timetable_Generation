# 📅 Automatic Exam Timetable Generation API

> An ASP.NET Core Web API that automates university exam scheduling using a **Genetic Algorithm**, eliminating manual conflicts by intelligently assigning exam dates and classrooms so no student sits two exams at the same time.

![.NET](https://img.shields.io/badge/.NET-7.0-512BD4?style=flat&logo=dotnet)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-blue?style=flat&logo=microsoft)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=flat&logo=microsoftsqlserver&logoColor=white)
![JWT](https://img.shields.io/badge/Auth-JWT-orange?style=flat&logo=jsonwebtokens)
![EF Core](https://img.shields.io/badge/EF_Core-ORM-purple?style=flat)

---

## 📋 Table of Contents

- [Overview](#-overview)
- [Key Features](#-key-features)
- [Technology Stack](#-technology-stack)
- [Project Structure](#-project-structure)
- [Database Schema](#-database-schema)
- [Getting Started](#-getting-started)
- [Configuration](#-configuration)
- [API Endpoints](#-api-endpoints)
- [Genetic Algorithm](#-genetic-algorithm--how-it-works)
- [Authentication](#-authentication--authorization)
- [Developer Notes](#-developer-notes)

---

## 🎯 Overview

The **Automatic Exam Timetable Generation** system is a RESTful Web API that solves the classic university timetabling problem automatically. Instead of manually building schedules, an admin simply provides a date range and triggers the algorithm — the system finds a conflict-free timetable where no student is double-booked.

The project includes:
- Role-based access for **Admin** and **Student** users
- A **Genetic Algorithm** engine for intelligent scheduling
- Automatic **classroom assignment** before scheduling
- Database seeding from a JSON file on first run

---

## ✨ Key Features

- 🧬 **Genetic Algorithm** scheduling with configurable population size, generations, and mutation rate
- 🔐 **JWT authentication** with role-based access control (Admin / Student)
- 🏫 **Automatic classroom assignment** to courses before scheduling
- 📆 **Date range management** with exam time slots: `09:00`, `12:00`, or both
- 🚫 **Friday exclusion** from exam scheduling automatically
- 🌱 **Database seeding** from `Data2.json` on first run (users, students, courses, enrollments)
- 📊 **Conflict-free scheduling** — no student gets two exams on the same date/time
- 🔑 **Password management** and session logout for both roles

---

## 🛠 Technology Stack

| Component | Technology |
|-----------|-----------|
| Framework | ASP.NET Core (.NET 7) |
| Language | C# 11 |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Authentication | ASP.NET Identity + JWT Bearer |
| Algorithm | Genetic Algorithm (custom implementation) |
| API Docs | Swagger / OpenAPI |
| Password Hashing | ASP.NET Identity PasswordHasher |

---

## 📁 Project Structure

```
Automatic_Exam_Timetable_Generation/
│
├── Program.cs                          # Entry point, DI setup, middleware, DB seeding
├── Data2.json                          # Seed data: users, students, courses, enrollments
├── appsettings.json                    # App configuration (JWT, connection string)
│
├── Data/
│   ├── AppDbContext.cs                 # EF Core DbContext, Identity config, admin seed
│   └── Entities/
│       ├── Student.cs                  # Student entity linked to IdentityUser
│       ├── Course.cs                   # Course entity with optional date & classroom
│       ├── Date.cs                     # Exam date/time slot entity
│       └── Enrollment.cs              # Many-to-many: Student ↔ Course
│
├── Algorithms/
│   └── GeneticAlgorithm.cs            # Core scheduling engine
│
├── Controllers/
│   ├── AccountController.cs           # Login → JWT token generation
│   ├── AdminController.cs             # Admin-only operations
│   ├── StudentController.cs           # Student-only operations
│   └── DatesController.cs             # Exam date management
│
├── Models/
│   ├── UserModel.cs                   # Login request model
│   ├── ChangePasswordModel.cs         # Password change model
│   └── DateRangeModel.cs              # Date range + time selection input
│
├── JsonAdapter/
│   ├── SeedModel.cs                   # Deserialization model for Data2.json
│   └── UserModel1.cs                  # User record inside seed JSON
│
└── TestPlaces/
    └── StudentClassroom.cs            # Assigns classroom labels to courses
```

---

## 🗄 Database Schema

The application uses four primary tables alongside the standard ASP.NET Identity tables.

```
AspNetUsers ──────────────────────── (Identity)
      │
      │ 1:1
      ▼
   Students ──────────────────────── StudentId, Name, GPA, Department, YearInCollege
      │
      │ M:N (via Enrollments)
      ▼
   Courses ───────────────────────── Id, Name, CreditHours, Classroom, DateId (FK)
      │
      │ M:1
      ▼
    Dates ─────────────────────────── Id, DateTimeValue
```

| Table | Primary Key | Notable Fields |
|-------|-------------|----------------|
| Students | StudentId | Name, GPA, Department, YearInCollege, UserId (FK) |
| Courses | Id | Name, CreditHours, Classroom, DateId (nullable FK) |
| Dates | Id | DateTimeValue |
| Enrollments | StudentId + CourseId | Composite PK, links Students ↔ Courses |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 7 SDK](https://dotnet.microsoft.com/download/dotnet/7.0) or later
- [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or full)
- Visual Studio 2022 / VS Code / Rider

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/ahmed2z/Automatic_Exam_Timetable_Generation.git
   cd Automatic_Exam_Timetable_Generation
   ```

2. **Update the connection string** in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "default": "Server=YOUR_SERVER;Database=YOUR_DB;Integrated Security=SSPI;TrustServerCertificate=True"
   }
   ```

3. **Apply database migrations**
   ```bash
   dotnet ef database update
   ```

4. **Ensure `Data2.json` is in the project root** — it seeds students, courses, and enrollments automatically on first startup.

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Open Swagger UI** at `https://localhost:{port}/swagger` to explore all endpoints.

> **On first run**, the app automatically seeds the database with students, courses, enrollments, and the default admin account from `Data2.json`.

---

## ⚙️ Configuration

### `appsettings.json`

```json
{
  "ConnectionStrings": {
    "default": "Server=YOUR_SERVER;Database=YOUR_DB;Integrated Security=SSPI;TrustServerCertificate=True"
  },
  "Jwt": {
    "Issuer": "https://your-domain.com",
    "Audience": "https://your-domain.com",
    "Key": "your-secret-key-minimum-32-characters"
  }
}
```

> ⚠️ **Security Warning:** Replace the JWT `Key` with a strong, randomly generated secret before deploying to production.

### Default Admin Credentials

| Field | Value |
|-------|-------|
| Email / Username | `admin@example.com` |
| Password | `AdminPassword123!` |
| User ID | `1000` |

> ⚠️ Change these credentials immediately after the first login.

---

## 📡 API Endpoints

### 🔓 Public

| Method | Route | Description |
|--------|-------|-------------|
| `POST` | `/api/Account/login` | Authenticate and receive a JWT token |

**Login Request Body:**
```json
{
  "email": "admin@example.com",
  "id": "1000",
  "password": "AdminPassword123!"
}
```

---

### 🔒 Admin Endpoints `[Requires Admin JWT]`

| Method | Route | Description |
|--------|-------|-------------|
| `GET` | `/api/Admin/AdminData` | Get authenticated admin's profile |
| `GET` | `/api/Admin/GetCourses` | List all courses with exam dates and classrooms |
| `POST` | `/api/Admin/RunGenetic` | Assign classrooms then run the Genetic Algorithm |
| `POST` | `/api/Admin/DeleteExamDates` | Clear all exam date and classroom assignments |
| `POST` | `/api/Admin/ChangePassword` | Change admin password |
| `POST` | `/api/Admin/Logout` | Sign out admin session |

---

### 🎓 Student Endpoints `[Requires Student JWT]`

| Method | Route | Description |
|--------|-------|-------------|
| `GET` | `/api/Student/StudentData` | Get authenticated student's profile (name, GPA, department, year) |
| `GET` | `/api/Student/MyCourses` | List enrolled courses with exam dates and classrooms |
| `POST` | `/api/Student/ChangePassword` | Change student password |
| `POST` | `/api/Student/Logout` | Sign out student session |

---

### 📆 Dates Endpoints `[Requires Admin JWT]`

| Method | Route | Description |
|--------|-------|-------------|
| `POST` | `/api/Dates/AddDates` | Add exam slots for a date range |
| `GET` | `/api/Dates/GetDates` | List all available exam date/time slots |
| `DELETE` | `/api/Dates/DeleteDate/{dateId}` | Delete a specific date by ID |
| `DELETE` | `/api/Dates/DeleteAllDates` | Delete all exam dates |

**AddDates Request Body:**
```json
{
  "startDate": "2025-06-01",
  "endDate": "2025-06-20",
  "timeSelection": "both"
}
```
> `timeSelection` accepts: `"9:00"`, `"12:00"`, or `"both"`. Fridays are automatically skipped.

---

## 🧬 Genetic Algorithm — How It Works

The scheduling engine (`GeneticAlgorithm.cs`) uses an evolutionary approach to find a conflict-free timetable.

```
┌─────────────────────────────────────────────────────┐
│              GENETIC ALGORITHM FLOW                 │
├─────────────────────────────────────────────────────┤
│  1. Generate Initial Population (N random solutions)│
│           ↓                                         │
│  2. Evaluate Fitness (conflict detection)           │
│           ↓                                         │
│  3. Is best fitness = 1.0? ──YES──► Save & Done ✅  │
│           ↓ NO                                      │
│  4. Select top 50% as parents                       │
│           ↓                                         │
│  5. Crossover → produce offspring                   │
│           ↓                                         │
│  6. Mutate offspring (random rate)                  │
│           ↓                                         │
│  7. Replace worst 50% with offspring                │
│           ↓                                         │
│  Back to step 2 (until max generations reached)    │
└─────────────────────────────────────────────────────┘
```

### Fitness Function

```
Fitness = 1.0 - (students with conflicting exams / total students)
```

A score of **1.0** means a perfect, fully conflict-free schedule.

### Default Parameters

| Parameter | Default | Description |
|-----------|---------|-------------|
| `populationSize` | `40` | Number of candidate solutions per generation |
| `generations` | `200` | Maximum number of evolutionary cycles |
| `mutationRate` | `0.1` (10%) | Probability that any single assignment is randomly changed |

---

## 🔐 Authentication & Authorization

The API uses **JWT Bearer** authentication.

### Usage

1. Call `POST /api/Account/login` with your credentials
2. Copy the `token` value from the response
3. Include it in the `Authorization` header of all subsequent requests:

```
Authorization: Bearer <your-token>
```

### In Swagger UI

Click **Authorize** (🔒) at the top of the Swagger page and enter:
```
Bearer <your-token>
```

> Tokens expire after **3 minutes** by default (configurable in `AccountController.cs`).

---

## 📝 Developer Notes

- **Admin ID is hardcoded** as `"1000"` in `AppDbContext.cs`. Use a GUID in production.
- **JWT Key** in the repo is for development only — replace it before deploying.
- **CORS** is set to `AllowAnyOrigin` — restrict to specific origins in production.
- **Token expiry** is 3 minutes — increase this or implement refresh tokens for production.
- **Classroom assignment** in `StudentClassroom.cs` is randomly assigned from a hardcoded list (`A1, A3, B1–B3, C1–C3`). Note that only the classroom label is random — the exam schedule itself is guaranteed conflict-free by the Genetic Algorithm. Full classroom logic will be handled in a future version.
- **Fitness evaluation** temporarily writes solutions to the database for conflict checking, then clears them — this is intentional for the current version. Full in-memory evaluation and optimized rollback logic will be handled in a future version.

---

## 📄 License

This project is licensed under the [MIT License](LICENSE) © 2026 Ahmed Kamel.
