# 🎓 Student Record Manager

A full-stack web application for managing student records with complete CRUD operations.

**Built with:** HTML/CSS/JavaScript · ASP.NET Core 8 · SQL Server · REST API

---

## Features

- **View** all students in a searchable, paginated table
- **Add** new students via a validated form
- **Edit** existing records (pre-filled form)
- **Delete** students with a confirmation dialog
- Live CGPA progress bar, department badges, stats panel
- Client-side + server-side validation
- Duplicate roll number detection

---

## Tech Stack

| Layer    | Technology                        |
|----------|-----------------------------------|
| Frontend | HTML5, CSS3, Vanilla JavaScript   |
| Backend  | ASP.NET Core 8 Web API            |
| Database | SQL Server (via Entity Framework Core) |
| ORM      | Entity Framework Core 8           |

---

## Project Structure

```
StudentRecordManager/
├── frontend/
│   ├── index.html        # Main page — lists all students
│   └── form.html         # Add/Edit student form
├── backend/
│   └── StudentAPI/
│       ├── Controllers/
│       │   └── StudentsController.cs   # REST API (GET/POST/PUT/DELETE)
│       ├── Models/
│       │   └── Student.cs              # Entity model
│       ├── Data/
│       │   └── AppDbContext.cs         # EF Core DbContext
│       ├── Program.cs                  # App entry point + CORS
│       ├── appsettings.json            # DB connection string
│       └── StudentAPI.csproj
└── database/
    └── setup.sql         # SQL Server setup script
```

---

## Setup Instructions

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express edition is fine)
- [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms) *(optional)*
- Any modern browser

---

### Step 1 — Database Setup

Open SSMS (or use `sqlcmd`) and run:

```sql
-- Option A: SSMS
-- Open setup.sql and execute (F5)

-- Option B: Command line
sqlcmd -S localhost -i database/setup.sql
```

This creates the `StudentDB` database and `Students` table.

---

### Step 2 — Configure Connection String

Edit `backend/StudentAPI/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

> If SQL Server is on a named instance (e.g. `SQLEXPRESS`), change `Server=localhost` to `Server=localhost\SQLEXPRESS`.

---

### Step 3 — Run the Backend API

```bash
cd backend/StudentAPI
dotnet restore
dotnet run
```

API will start at: `http://localhost:5000`

Test it: open `http://localhost:5000/api/students` in your browser.

---

### Step 4 — Open the Frontend

Simply open `frontend/index.html` in your browser.

> No build step needed — it's plain HTML/JS.

For best results, serve via Live Server (VS Code extension) or any static file server:
```bash
# Python (optional)
cd frontend
python -m http.server 8080
# Then open http://localhost:8080
```

---

## API Endpoints

| Method | Endpoint             | Description          |
|--------|----------------------|----------------------|
| GET    | /api/students        | Get all students     |
| GET    | /api/students/{id}   | Get student by ID    |
| POST   | /api/students        | Add new student      |
| PUT    | /api/students/{id}   | Update student       |
| DELETE | /api/students/{id}   | Delete student       |

### Sample POST Body
```json
{
  "name": "Muhammad Awais",
  "rollNumber": "CS-2022-042",
  "department": "Computer Science",
  "semester": 5,
  "email": "awais@uni.edu.pk",
  "cgpa": 3.75
}
```
---
## Screenshots

> *(Add screenshots here after running the app)*
>
> Suggested: screenshot of the main records table + the add/edit form page.

---

## Author

**M. Awais Sajjad** — Web Technologies Assignment  
Deadline: May 25, 2026
