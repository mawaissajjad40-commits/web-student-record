# Student Record Manager

A full-stack web app for managing student records — built as a Web Technologies assignment.

**Stack:** HTML · CSS · JavaScript · ASP.NET Core 8 · SQL Server · Entity Framework Core

---

## What it does

- View all students in a searchable table
- Add new students via a form
- Edit existing records (form pre-fills with current data)
- Delete with a confirmation dialog
- Shows stats: total students, departments, average CGPA
- Validates input on both frontend and backend
- Detects duplicate roll numbers

---

## Project Structure

```
StudentRecordManager/
├── frontend/
│   ├── index.html        # Student list page
│   └── form.html         # Add / Edit form
├── backend/
│   └── StudentAPI/
│       ├── Controllers/StudentsController.cs
│       ├── Models/Student.cs
│       ├── Data/AppDbContext.cs
│       ├── Program.cs
│       ├── appsettings.json
│       └── StudentAPI.csproj
└── database/
    └── setup.sql
```

---

## Setup

### Prerequisites
- .NET 8 SDK
- SQL Server (Express is fine)
- Any modern browser

---

### 1. Database

Open SSMS and run `database/setup.sql`, or use the command line:

```bash
sqlcmd -S localhost -i database/setup.sql
```

This creates the `StudentDB` database and `Students` table.

---

### 2. Connection String

Edit `backend/StudentAPI/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

> Using SQL Server Express? Change `Server=localhost` to `Server=localhost\SQLEXPRESS`

---

### 3. Run the Backend

```bash
cd backend/StudentAPI
dotnet restore
dotnet run
```

API runs at `http://localhost:5000` — test it by opening `http://localhost:5000/api/students` in browser.

---

### 4. Open the Frontend

Just open `frontend/index.html` in your browser. No build step needed.

Optional — serve with Live Server (VS Code) or Python:

```bash
cd frontend
python -m http.server 8080
```

---

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/students | Get all students |
| GET | /api/students/{id} | Get one student |
| POST | /api/students | Add student |
| PUT | /api/students/{id} | Update student |
| DELETE | /api/students/{id} | Delete student |

**Sample POST body:**
```json
{
  "name": "Muhammad Awais",
  "rollNumber": "2502099",
  "department": "Computer Science",
  "semester": 2,
  "email": "mwaissajja@gmail.com",
  "cgpa": 2.97
}
```

---

## Screenshots

**Main Page — Student Records Table**

![Student Records Table](screenshot1.png)

---

**Add Student Form**

![Add Student Form](screenshot2.png)

---

**Edit Student (Pre-filled Form)**

![Edit Student](screenshot3.png)

---

**Delete Confirmation Dialog**

![Delete Dialog](screenshot4.png)

---

## Author

**M. Awais Sajjad** — Web Technologies Assignment  
Deadline: May 25, 2026
